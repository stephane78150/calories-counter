namespace CaloriesCounter.Domain;

/// <summary>
/// Quantity of a food taken at a meal. The nutritional values are computed and copied when it is recorded,
/// so later changes to the reference data do not change it.
/// </summary>
public class Intake
{
    // Used by EF Core, which then sets each property.
    private Intake()
    {
        Unit = Unit.Counted;
        Quantity = new Quantity(1);
    }

    public Intake(Meal meal, string food, Unit unit, Quantity quantity, NutritionalValues valuesPerUnit)
    {
        Meal = meal;
        Food = food;
        Unit = unit;
        Quantity = quantity;
        Values = valuesPerUnit.Scale(unit.FactorFor(quantity));
    }

    public int Id { get; private set; }
    public Meal Meal { get; private set; }
    public string Food { get; private set; } = "";
    public Unit Unit { get; private set; }
    public Quantity Quantity { get; private set; }
    public NutritionalValues Values { get; private set; } = NutritionalValues.Zero;
}
