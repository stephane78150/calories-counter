namespace CaloriesCounter.Domain;

/// <summary>
/// Quantity of a food taken at a meal. An Intake of a reference Food points to it, and its nutritional values are
/// computed from the Food's current values, so a change to the Food changes it (ADR 0019). An off-list Intake has
/// no Food: it keeps its own estimated values.
/// </summary>
public class Intake
{
    // Used by EF Core, which then sets each property.
    private Intake()
    {
        Unit = Unit.Counted;
        Quantity = new Quantity(1);
    }

    /// <summary>An Intake of a reference Food. It must come with its Food loaded, for its values.</summary>
    public Intake(Meal meal, Food food, Quantity quantity)
    {
        Meal = meal;
        Food = food;
        Unit = food.Unit;
        Quantity = quantity;
    }

    /// <summary>An off-list Intake: a label, and estimated values per 100 g, per 100 ml or per piece.</summary>
    public Intake(Meal meal, string label, Unit unit, Quantity quantity, NutritionalValues valuesPerUnit)
    {
        Meal = meal;
        Label = label;
        Unit = unit;
        Quantity = quantity;
        OwnValues = valuesPerUnit.Scale(unit.FactorFor(quantity));
    }

    public int Id { get; private set; }
    public Meal Meal { get; private set; }

    /// <summary>The reference Food, or null for an off-list Intake.</summary>
    public Food? Food { get; private set; }

    public int? FoodId { get; private set; }

    /// <summary>The label of an off-list Intake.</summary>
    public string? Label { get; private set; }

    public Unit Unit { get; private set; }
    public Quantity Quantity { get; private set; }

    /// <summary>The estimated values of an off-list Intake, for its quantity. Null when it has a Food.</summary>
    public NutritionalValues? OwnValues { get; private set; }

    /// <summary>The name of the Food, or the label of an off-list Intake.</summary>
    public string Name => Food?.Name ?? Label ?? "";

    /// <summary>The nutritional values for the quantity: the Food's current values scaled, or the estimated ones.</summary>
    public NutritionalValues Values =>
        Food is null ? OwnValues ?? NutritionalValues.Zero : Food.Values.Scale(Unit.FactorFor(Quantity));
}
