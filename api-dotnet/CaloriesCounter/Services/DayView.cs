using CaloriesCounter.Domain;

namespace CaloriesCounter.Services;

/// <summary>Calories, protein, carbs, fat and fiber, as the API returns them.</summary>
public record NutritionalTotals(decimal Calories, decimal Protein, decimal Carbs, decimal Fat, decimal Fiber)
{
    public static NutritionalTotals From(NutritionalValues values) =>
        new(values.Calories, values.Protein, values.Carbs, values.Fat, values.Fiber);
}

/// <summary>An intake of a day: the food, its quantity and unit ("g", "ml" or "piece"), and its values.</summary>
public record IntakeView(int Id, string Food, decimal Quantity, string Unit, NutritionalTotals Values);

/// <summary>One meal of a day, with its intakes and their total.</summary>
public record MealView(string Meal, NutritionalTotals Total, IReadOnlyList<IntakeView> Intakes);

public record ActivityView(int SwimmingMinutes, int Steps);

/// <summary>
/// A Day as the SPA shows it. Every meal is listed, in order, even with nothing recorded.
/// All the totals come from the Day aggregate, so the SPA only formats them.
/// </summary>
public record DayView(
    DateOnly Date,
    IReadOnlyList<MealView> Meals,
    NutritionalTotals Total,
    ActivityView Activity,
    decimal ExerciseExpenditure,
    string HungerNote)
{
    public static DayView From(Day day) => new(
        day.Date,
        Enum.GetValues<Meal>()
            .Select(meal => new MealView(
                meal.ToString(),
                NutritionalTotals.From(day.TotalFor(meal)),
                day.Intakes
                    .Where(i => i.Meal == meal)
                    .Select(i => new IntakeView(i.Id, i.Name, i.Quantity.Value, i.Unit.Symbol, NutritionalTotals.From(i.Values)))
                    .ToList()))
            .ToList(),
        NutritionalTotals.From(day.Total),
        new ActivityView(day.Activity.SwimmingMinutes, day.Activity.Steps),
        day.ExerciseExpenditure,
        day.HungerNote);
}
