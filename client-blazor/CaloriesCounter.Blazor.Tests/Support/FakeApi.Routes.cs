using System.Globalization;
using System.Text;
using System.Text.Json;
using WireMock;
using WireMock.Types;
using WireMock.Util;

namespace CaloriesCounter.Blazor.Tests.Support;

// The addresses of the API that need a session, answered as the real API does (the controllers and the services of
// api-dotnet/). Only a few foods are known: the ones the feature files quote, with the values of the seeded Foods.
public sealed partial class FakeApi
{
    private static readonly string[] Meals = ["Breakfast", "Lunch", "Dinner", "Snack"];

    // Stands in for the drawings of the images/ folder (ADR 0011).
    private const string Image = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 96 96\"><circle cx=\"48\" cy=\"48\" r=\"32\" fill=\"#efc95a\"/></svg>";

    // The rates of exercise_rates.yaml: the expenditure of 60 minutes of swimming, and of 10,000 steps.
    private const decimal SwimmingKcalPer60Minutes = 500;
    private const decimal StepsKcalPer10000 = 400;

    private static readonly CompareInfo FrenchOrder = CultureInfo.GetCultureInfo("fr-FR").CompareInfo;

    private List<Food> foods = SeedFoods();
    private readonly Dictionary<string, StoredDay> days = [];

    private sealed record Values(decimal Calories, decimal Protein, decimal Carbs, decimal Fat, decimal Fiber)
    {
        public static readonly Values Zero = new(0, 0, 0, 0, 0);

        public Values Scale(decimal factor) => new(Calories * factor, Protein * factor, Carbs * factor, Fat * factor, Fiber * factor);

        public static Values Sum(IEnumerable<Values> all) =>
            all.Aggregate(Zero, (total, v) => new Values(total.Calories + v.Calories, total.Protein + v.Protein, total.Carbs + v.Carbs, total.Fat + v.Fat, total.Fiber + v.Fiber));
    }

    private sealed record Food(string Name, string Unit, decimal DefaultQuantity, bool HasImage, Values Values);

    /// <summary>An intake as the API keeps it: a referenced one has no values of its own, they follow its Food (ADR 0019).</summary>
    private sealed record Intake(int Id, string Meal, string Food, decimal Quantity, string Unit, Values? OwnValues);

    private sealed record StoredDay(List<Intake> Intakes, int SwimmingMinutes, int Steps, decimal ExerciseExpenditure, string HungerNote)
    {
        public static StoredDay Empty() => new([], 0, 0, 0, "");
    }

    // The foods the database starts with. « Riz complet (sec) » has no illustration here, unlike in the database, so the
    // tests also see a food without one.
    private static List<Food> SeedFoods() =>
    [
        new("Lait demi-écrémé (mug)", "ml", 250, true, new(48.4m, 3.48m, 5, 1.6m, 0)),
        new("Œuf dur", "piece", 1, true, new(67, 6.8m, 0.3m, 4.3m, 0)),
        new("Riz complet (sec)", "g", 100, false, new(350, 7, 71.4m, 2.8m, 5)),
    ];

    /// <summary>Records a day as the scenarios quote it: 2 « Œuf dur » at breakfast, 150 g of « Riz complet (sec) » at lunch, 60 minutes of swimming, 10,000 steps and a note.</summary>
    public void RecordDay(string date)
    {
        lock (gate)
        {
            days[date] = new StoredDay(
                [new(1, "Breakfast", "Œuf dur", 2, "piece", null), new(2, "Lunch", "Riz complet (sec)", 150, "g", null)],
                60, 10000, 900, "Fringale à 17h");
        }
    }

    /// <summary>Records a day with one off-list intake (a label and values of its own, ADR 0019).</summary>
    public void RecordOffListIntake(string label, string date)
    {
        lock (gate)
        {
            days[date] = new StoredDay([new(1, "Snack", label, 1, "piece", new(250, 3, 30, 12, 1))], 0, 0, 0, "");
        }
    }

    private void ResetData()
    {
        foods = SeedFoods();
        days.Clear();
    }

    /// <summary>The addresses that need a session. Answers null for an address the API does not have.</summary>
    private ResponseMessage? Route(string method, string[] path, IRequestMessage request)
    {
        var segments = path.Select(Uri.UnescapeDataString).ToArray();
        return (method, segments) switch
        {
            ("GET", ["api", "foods"]) => Respond(200, foods.OrderBy(f => f.Name, Comparer<string>.Create(CompareFrench)).Select(FoodView)),
            ("POST", ["api", "foods"]) => Guarded(() => AddFood(Body(request))),
            ("PUT", ["api", "foods", var name]) => Guarded(() => ReviseFood(name, Body(request))),
            ("DELETE", ["api", "foods", var name]) => DeleteFood(name),
            ("GET", ["api", "foods", var name, "image"]) => foods.FirstOrDefault(f => f.Name == name) is { HasImage: true }
                ? new ResponseMessage
                {
                    StatusCode = 200,
                    BodyData = new BodyData { DetectedBodyType = BodyType.Bytes, BodyAsBytes = Encoding.UTF8.GetBytes(Image) },
                    Headers = new Dictionary<string, WireMock.Types.WireMockList<string>> { ["Content-Type"] = new("image/svg+xml") },
                }
                : Empty(404),
            ("GET", ["api", "history"]) => Respond(200, HistoryRows()),
            ("GET", ["api", "days", var date]) => WithDate(date, () => Respond(200, DayView(date, StoredDayOf(date)))),
            ("POST", ["api", "days", var date, "intakes"]) => WithDate(date, () => Guarded(() => AddIntake(date, Body(request)))),
            ("DELETE", ["api", "days", var date, "intakes", var id]) => WithDate(date, () => DeleteIntake(date, id)),
            ("PUT", ["api", "days", var date, "activity"]) => WithDate(date, () => Guarded(() => RecordActivity(date, Body(request)))),
            ("PUT", ["api", "days", var date, "hunger-note"]) => WithDate(date, () => Guarded(() => RecordHungerNote(date, Body(request)))),
            _ => null,
        };
    }

    private static int CompareFrench(string a, string b) => FrenchOrder.Compare(a, b, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);

    /// <summary>A rejected request: the status and the French message the API sends.</summary>
    private sealed class Rejection(int status, string message) : Exception(message)
    {
        public int Status { get; } = status;
    }

    private static ResponseMessage Guarded(Func<ResponseMessage> action)
    {
        try
        {
            return action();
        }
        catch (Rejection rejection)
        {
            return Refusal(rejection.Status, rejection.Message);
        }
    }

    private static JsonElement Body(IRequestMessage request) => JsonDocument.Parse(request.BodyData?.BodyAsString ?? "{}").RootElement;

    private static decimal? Number(JsonElement body, string name) =>
        body.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetDecimal() : null;

    private static string? Text(JsonElement body, string name) =>
        body.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    // ---- Days

    private static bool IsIsoDate(string date) => DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    private static ResponseMessage WithDate(string date, Func<ResponseMessage> action) =>
        IsIsoDate(date) ? action() : Refusal(400, "La date doit être au format aaaa-mm-jj.");

    private StoredDay StoredDayOf(string date) => days.TryGetValue(date, out var day) ? day : StoredDay.Empty();

    private static decimal FactorOf(string unit, decimal quantity) => unit == "piece" ? quantity : quantity / 100;

    /// <summary>The values of an intake: its Food's current values scaled by the quantity, or its own values when off-list.</summary>
    private Values ValuesOf(Intake intake) =>
        foods.FirstOrDefault(f => f.Name == intake.Food) is { } food ? food.Values.Scale(FactorOf(food.Unit, intake.Quantity)) : intake.OwnValues ?? Values.Zero;

    /// <summary>The intakes still known: those of a deleted Food are gone with it (cascade).</summary>
    private IEnumerable<Intake> LiveIntakes(StoredDay day) =>
        day.Intakes.Where(intake => intake.OwnValues is not null || foods.Any(f => f.Name == intake.Food));

    private object DayView(string date, StoredDay day)
    {
        var intakes = LiveIntakes(day).Select(intake => (Intake: intake, Values: ValuesOf(intake))).ToList();
        return new
        {
            date,
            meals = Meals.Select(meal =>
            {
                var ofMeal = intakes.Where(i => i.Intake.Meal == meal).ToList();
                return new
                {
                    meal,
                    total = Values.Sum(ofMeal.Select(i => i.Values)),
                    intakes = ofMeal.Select(i => new { id = i.Intake.Id, food = i.Intake.Food, quantity = i.Intake.Quantity, unit = i.Intake.Unit, values = i.Values }),
                };
            }),
            total = Values.Sum(intakes.Select(i => i.Values)),
            activity = new { swimmingMinutes = day.SwimmingMinutes, steps = day.Steps },
            exerciseExpenditure = day.ExerciseExpenditure,
            hungerNote = day.HungerNote,
        };
    }

    private IEnumerable<object> HistoryRows() =>
        days.Where(entry => LiveIntakes(entry.Value).Any() || entry.Value.SwimmingMinutes > 0 || entry.Value.Steps > 0 || entry.Value.HungerNote != "")
            .OrderByDescending(entry => entry.Key, StringComparer.Ordinal)
            .Select(entry => new
            {
                date = entry.Key,
                calories = Values.Sum(LiveIntakes(entry.Value).Select(ValuesOf)).Calories,
                expenditure = entry.Value.ExerciseExpenditure,
                note = entry.Value.HungerNote,
            });

    private ResponseMessage AddIntake(string date, JsonElement body)
    {
        var meal = Text(body, "meal");
        var food = Text(body, "food");
        var quantity = Number(body, "quantity");
        if (meal is null || food is null || quantity is null)
        {
            throw new Rejection(400, "Renseignez le repas, l'aliment et la quantité.");
        }

        if (!Meals.Contains(meal))
        {
            throw new Rejection(400, "Choisissez un repas dans la liste.");
        }

        var reference = foods.FirstOrDefault(f => f.Name == food) ?? throw new Rejection(400, "Choisissez un aliment dans la liste.");
        if (!(quantity > 0 && quantity <= 10000))
        {
            throw new Rejection(400, "La quantité doit être supérieure à 0 et au plus égale à 10000.");
        }

        var day = StoredDayOf(date);
        var id = day.Intakes.Select(i => i.Id).DefaultIfEmpty(0).Max() + 1;
        days[date] = day with { Intakes = [.. day.Intakes, new Intake(id, meal, reference.Name, quantity.Value, reference.Unit, null)] };
        return Respond(200, DayView(date, days[date]));
    }

    private ResponseMessage DeleteIntake(string date, string id)
    {
        var day = StoredDayOf(date);
        days[date] = day with { Intakes = day.Intakes.Where(i => i.Id.ToString(CultureInfo.InvariantCulture) != id).ToList() };
        return Respond(200, DayView(date, days[date]));
    }

    private ResponseMessage RecordActivity(string date, JsonElement body)
    {
        var minutes = Number(body, "swimmingMinutes");
        var steps = Number(body, "steps");
        if (minutes is null || steps is null)
        {
            throw new Rejection(400, "Renseignez les minutes de natation et le nombre de pas.");
        }

        if (!(minutes >= 0 && minutes <= 1440))
        {
            throw new Rejection(400, "Les minutes de natation doivent être comprises entre 0 et 1440.");
        }

        if (!(steps >= 0 && steps <= 200000))
        {
            throw new Rejection(400, "Le nombre de pas doit être compris entre 0 et 200000.");
        }

        days[date] = StoredDayOf(date) with
        {
            SwimmingMinutes = (int)minutes.Value,
            Steps = (int)steps.Value,
            ExerciseExpenditure = SwimmingKcalPer60Minutes * minutes.Value / 60 + StepsKcalPer10000 * steps.Value / 10000,
        };
        return Respond(200, DayView(date, days[date]));
    }

    /// <summary>Records the hunger note only: the activity of the day is left as it is.</summary>
    private ResponseMessage RecordHungerNote(string date, JsonElement body)
    {
        var note = Text(body, "note") ?? throw new Rejection(400, "Renseignez la note de faim.");
        if (note.Length > 1000)
        {
            throw new Rejection(400, "La note de faim ne peut pas dépasser 1000 caractères.");
        }

        days[date] = StoredDayOf(date) with { HungerNote = note };
        return Empty(204);
    }

    // ---- Foods

    private static object FoodView(Food food) => new
    {
        name = food.Name,
        unit = food.Unit,
        defaultQuantity = food.DefaultQuantity,
        calories = food.Values.Calories,
        protein = food.Values.Protein,
        carbs = food.Values.Carbs,
        fat = food.Values.Fat,
        fiber = food.Values.Fiber,
        hasImage = food.HasImage,
    };

    /// <summary>Checks the values of a food the way the domain's Food does. Returns the food they make.</summary>
    private static Food FoodFrom(JsonElement body, bool hasImage)
    {
        var name = Text(body, "name");
        var unit = Text(body, "unit");
        var defaultQuantity = Number(body, "defaultQuantity");
        var nutrients = new[] { "calories", "protein", "carbs", "fat", "fiber" }.Select(key => Number(body, key)).ToArray();
        if (name is null || unit is null || defaultQuantity is null || nutrients.Any(value => value is null))
        {
            throw new Rejection(400, "Renseignez le nom, l'unité, la quantité par défaut et les valeurs nutritionnelles.");
        }

        var trimmed = name.Trim();
        if (trimmed == "")
        {
            throw new Rejection(400, "Le nom de l'aliment est obligatoire.");
        }

        if (trimmed.Length > 100)
        {
            throw new Rejection(400, "Le nom de l'aliment ne peut pas dépasser 100 caractères.");
        }

        if (unit is not ("g" or "ml" or "piece"))
        {
            throw new Rejection(400, $"Unité inconnue : « {unit} ».");
        }

        if (!(defaultQuantity > 0 && defaultQuantity <= 10000))
        {
            throw new Rejection(400, "La quantité doit être supérieure à 0 et au plus égale à 10000.");
        }

        if (nutrients.Any(value => !(value >= 0 && value <= 10000)))
        {
            throw new Rejection(400, "Les valeurs nutritionnelles doivent être comprises entre 0 et 10000.");
        }

        return new Food(trimmed, unit, defaultQuantity.Value, hasImage,
            new Values(nutrients[0]!.Value, nutrients[1]!.Value, nutrients[2]!.Value, nutrients[3]!.Value, nutrients[4]!.Value));
    }

    private ResponseMessage AddFood(JsonElement body)
    {
        var added = FoodFrom(body, hasImage: false);
        if (foods.Any(f => string.Equals(f.Name, added.Name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new Rejection(400, "Un aliment porte déjà ce nom.");
        }

        foods = [.. foods, added];
        return Respond(200, FoodView(added));
    }

    private ResponseMessage ReviseFood(string name, JsonElement body)
    {
        var existing = foods.FirstOrDefault(f => f.Name == name) ?? throw new Rejection(404, "Aliment introuvable.");
        if (Number(body, "defaultQuantity") is null || new[] { "calories", "protein", "carbs", "fat", "fiber" }.Any(key => Number(body, key) is null))
        {
            throw new Rejection(400, "Renseignez la quantité par défaut et les valeurs nutritionnelles.");
        }

        // Its name and unit stay: the values are checked as for a new Food.
        var asNew = JsonSerializer.SerializeToElement(new Dictionary<string, object?>
        {
            ["name"] = existing.Name,
            ["unit"] = existing.Unit,
            ["defaultQuantity"] = Number(body, "defaultQuantity"),
            ["calories"] = Number(body, "calories"),
            ["protein"] = Number(body, "protein"),
            ["carbs"] = Number(body, "carbs"),
            ["fat"] = Number(body, "fat"),
            ["fiber"] = Number(body, "fiber"),
        });
        var revised = FoodFrom(asNew, existing.HasImage);
        foods = foods.Select(f => f == existing ? revised : f).ToList();
        return Respond(200, FoodView(revised));
    }

    private ResponseMessage DeleteFood(string name)
    {
        if (foods.All(f => f.Name != name))
        {
            return Empty(404);
        }

        foods = foods.Where(f => f.Name != name).ToList();
        return Empty(204);
    }
}
