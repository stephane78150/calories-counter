using System.Globalization;
using CaloriesCounter.Blazor.Api;

namespace CaloriesCounter.Blazor;

/// <summary>
/// Formatting of the values the API returns, as the React app shows them (`client-react/src/format.ts`): French wording
/// and number format. The totals are computed by the API, the front only shows them.
/// </summary>
public static class Format
{
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    public static string MealLabel(string meal) => meal switch
    {
        "Breakfast" => "Petit-déjeuner",
        "Lunch" => "Déjeuner",
        "Dinner" => "Dîner",
        "Snack" => "Collation",
        _ => meal,
    };

    public static string Kcal(decimal value) => $"{Integer(value)} kcal";

    public static string Integer(decimal value) => value.ToString("#,0", French);

    /// <summary>A number with at most two decimals, in French: « 6,8 ».</summary>
    public static string Decimal(decimal value) => value.ToString("#,0.##", French);

    /// <summary>A number as a form field holds it: no thousands separator, a dot for decimals, no trailing zeros (« 67 », « 48.4 »).</summary>
    public static string Plain(decimal value) => value.ToString("0.############", CultureInfo.InvariantCulture);

    /// <summary>The order of the Foods: French alphabetical order, ignoring case and accents.</summary>
    public static readonly IComparer<string> FoodOrder = Comparer<string>.Create((a, b) =>
        French.CompareInfo.Compare(a, b, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace));

    public static string Grams(decimal value) => $"{value.ToString("#,0.0", French)} g";

    /// <summary>The unit of a Food as the Foods page names it.</summary>
    public static string UnitLabel(string unit) => unit == "piece" ? "pièce" : unit;

    /// <summary>What the nutritional values of a Food are counted for: « 100 g », « 100 ml » or « 1 pièce ».</summary>
    public static string ValuesPer(string unit) => unit == "piece" ? "1 pièce" : $"100 {unit}";

    /// <summary>« 40 g », « 250 ml », « 2 pièces ». In French, a quantity is plural from 2.</summary>
    public static string QuantityLabel(IntakeView intake)
    {
        var unit = intake.Unit != "piece" ? intake.Unit : intake.Quantity >= 2 ? "pièces" : "pièce";
        return $"{Decimal(intake.Quantity)} {unit}";
    }

    /// <summary>A yyyy-mm-dd date written out in French, such as « mardi 8 décembre 2026 ».</summary>
    public static string LongDate(string isoDate) => Parse(isoDate).ToString("dddd d MMMM yyyy", French);

    /// <summary>A yyyy-mm-dd date as History shows it: « mar. 08/12/2026 ».</summary>
    public static string ShortDate(string isoDate) => Parse(isoDate).ToString("ddd dd/MM/yyyy", French);

    /// <summary>A yyyy-mm-dd date as the axis of the chart shows it: « 08/12 ».</summary>
    public static string DayAndMonth(string isoDate) => Parse(isoDate).ToString("dd/MM", French);

    /// <summary>The <paramref name="count"/> dates (yyyy-mm-dd) ending at <paramref name="last"/>, oldest first.</summary>
    public static IReadOnlyList<string> LastDays(string last, int count)
    {
        var end = Parse(last);
        return Enumerable.Range(0, count).Select(index => end.AddDays(index - (count - 1)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).ToList();
    }

    /// <summary>Whether the text is a yyyy-mm-dd date.</summary>
    public static bool IsIsoDate(string? text) =>
        text is not null && DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    private static DateOnly Parse(string isoDate) => DateOnly.ParseExact(isoDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static readonly IReadOnlyList<(string Label, Func<NutritionalTotals, decimal> Value)> TotalsLabels =
    [
        ("Calories", totals => totals.Calories),
        ("Protéines", totals => totals.Protein),
        ("Glucides", totals => totals.Carbs),
        ("Lipides", totals => totals.Fat),
        ("Fibres", totals => totals.Fiber),
    ];

    // What a day asks of each nutrient, in grams: the bar of a value shows its share of it.
    private static readonly (string Label, Func<NutritionalTotals, decimal> Value, decimal Reference)[] Nutrients =
    [
        ("Protéines", totals => totals.Protein, 50),
        ("Glucides", totals => totals.Carbs, 260),
        ("Lipides", totals => totals.Fat, 70),
        ("Fibres", totals => totals.Fiber, 25),
    ];

    /// <summary>
    /// Every value but the calories, each with its label and its share of the daily reference (0 to 1), for a bar:
    /// « Protéines », « 13,6 g », 0.27…
    /// </summary>
    public static IReadOnlyList<NutrientColumn> NutrientColumns(NutritionalTotals values) =>
        Nutrients.Select(nutrient => new NutrientColumn(
            nutrient.Label,
            Grams(nutrient.Value(values)),
            (double)Math.Max(0, Math.Min(1, nutrient.Value(values) / nutrient.Reference)))).ToList();
}

/// <summary>A column of the table of a food card: its header, its value and the share (0 to 1) its bar fills.</summary>
public sealed record NutrientColumn(string Label, string Value, double Share);
