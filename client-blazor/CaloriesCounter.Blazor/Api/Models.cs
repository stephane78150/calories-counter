namespace CaloriesCounter.Blazor.Api;

// The shapes the API returns (the views of its controllers and services). The totals are computed by the API: the front only shows them.

/// <summary>Calories, protein, carbs, fat and fiber.</summary>
public sealed record NutritionalTotals(decimal Calories, decimal Protein, decimal Carbs, decimal Fat, decimal Fiber);

/// <summary>An intake of a day. <c>Unit</c> is "g", "ml" or "piece".</summary>
public sealed record IntakeView(int Id, string Food, decimal Quantity, string Unit, NutritionalTotals Values);

/// <summary>One meal of a day. <c>Meal</c> is "Breakfast", "Lunch", "Dinner" or "Snack".</summary>
public sealed record MealView(string Meal, NutritionalTotals Total, IReadOnlyList<IntakeView> Intakes);

public sealed record ActivityView(int SwimmingMinutes, int Steps);

/// <summary>A Day with its meals, totals, activity, exercise expenditure and hunger note.</summary>
public sealed record DayView(
    string Date,
    IReadOnlyList<MealView> Meals,
    NutritionalTotals Total,
    ActivityView Activity,
    decimal ExerciseExpenditure,
    string HungerNote);

/// <summary>A reference Food, with its values per 100 g, per 100 ml or per piece.</summary>
public sealed record FoodView(
    string Name, string Unit, decimal DefaultQuantity, decimal Calories, decimal Protein, decimal Carbs, decimal Fat, decimal Fiber, bool HasImage);

/// <summary>One row of History: a recorded day with its totals.</summary>
public sealed record HistoryRow(string Date, decimal Calories, decimal Expenditure, string Note);

/// <summary>The fields of a Food as the form sends them: null for a field left empty, which the API then refuses.</summary>
public sealed record FoodInput(
    string Name, string Unit, decimal? DefaultQuantity, decimal? Calories, decimal? Protein, decimal? Carbs, decimal? Fat, decimal? Fiber);
