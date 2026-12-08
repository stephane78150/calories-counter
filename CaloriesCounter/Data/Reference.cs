using System.Text.Json;

namespace CaloriesCounter.Data;

/// <summary>Entry of foods.json. Values per 100 g (unit "g") or per piece (unit "piece").</summary>
public record Food(string Name, string Unit, decimal Calories, decimal Protein, decimal Carbs, decimal Fat, decimal Fiber)
{
    public bool IsWeighed => Unit == "g";

    public Intake Consume(DateOnly date, Meal meal, decimal quantity)
    {
        var factor = IsWeighed ? quantity / 100 : quantity;
        return new Intake
        {
            Date = date,
            Meal = meal,
            Food = Name,
            Unit = Unit,
            Quantity = quantity,
            Calories = Calories * factor,
            Protein = Protein * factor,
            Carbs = Carbs * factor,
            Fat = Fat * factor,
            Fiber = Fiber * factor,
        };
    }
}

/// <summary>Content of exercise_rates.json.</summary>
public record ExerciseRates(decimal CaloriesPer60MinutesSwimming, decimal CaloriesPer10000Steps)
{
    public decimal Expenditure(int swimmingMinutes, int steps) =>
        CaloriesPer60MinutesSwimming * swimmingMinutes / 60 + CaloriesPer10000Steps * steps / 10000;
}

/// <summary>Reads the JSON files on each call: a change is picked up by reloading the page.</summary>
public class Reference(IWebHostEnvironment environment)
{
    public List<Food> Foods()
    {
        var foods = Read<List<Food>>("foods.json");
        var invalid = foods.FirstOrDefault(f => string.IsNullOrWhiteSpace(f.Name) || f.Unit is not ("g" or "piece"));
        if (invalid is not null)
            throw new InvalidDataException($"foods.json : « {invalid.Name} » doit avoir un champ \"name\" renseigné et un champ \"unit\" valant \"g\" ou \"piece\".");
        return foods.OrderBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public ExerciseRates Rates() => Read<ExerciseRates>("exercise_rates.json");

    private T Read<T>(string file)
    {
        var path = Path.Combine(environment.ContentRootPath, file);
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonSerializerOptions.Web)
                ?? throw new InvalidDataException($"{file} est vide.");
        }
        catch (JsonException e)
        {
            throw new InvalidDataException($"{file} est mal formé (ligne {e.LineNumber + 1}).", e);
        }
    }
}
