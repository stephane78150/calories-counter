namespace CaloriesCounter.Domain;

/// <summary>
/// Entry of the reference list: a dish or ingredient eaten regularly, with its nutritional values per 100 g
/// (Weighed food), per 100 ml (Volume food) or per piece (Counted food). The image, when there is one, is the file
/// name of an SVG in the images folder (ADR 0011). Rejects invalid values when built or revised.
/// </summary>
public class Food
{
    public const int MaxNameLength = 100;
    public const decimal MaxValue = 10000;

    // Used by EF Core, which then sets each property.
    private Food() { }

    public Food(string name, Unit unit, Quantity defaultQuantity, NutritionalValues values, string? image = null)
    {
        name = name.Trim();
        if (name == "")
            throw new InvalidValueException("Le nom de l'aliment est obligatoire.");
        if (name.Length > MaxNameLength)
            throw new InvalidValueException($"Le nom de l'aliment ne peut pas dépasser {MaxNameLength} caractères.");
        CheckValues(values);

        Name = name;
        Unit = unit;
        DefaultQuantity = defaultQuantity;
        Values = values;
        Image = image;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = "";
    public Unit Unit { get; private set; } = Unit.Counted;

    /// <summary>The quantity the entry of an Intake starts from: 100 g, 250 ml, 1 piece...</summary>
    public Quantity DefaultQuantity { get; private set; } = new(1);

    /// <summary>The nutritional values per 100 g, per 100 ml or per piece.</summary>
    public NutritionalValues Values { get; private set; } = NutritionalValues.Zero;

    public string? Image { get; private set; }

    public bool HasImage => !string.IsNullOrEmpty(Image);

    /// <summary>Changes the default quantity and the nutritional values. The name and the unit stay.</summary>
    public void Revise(Quantity defaultQuantity, NutritionalValues values)
    {
        CheckValues(values);

        DefaultQuantity = defaultQuantity;
        Values = values;
    }

    private static void CheckValues(NutritionalValues values)
    {
        decimal[] all = [values.Calories, values.Protein, values.Carbs, values.Fat, values.Fiber];
        if (all.Any(value => value is < 0 or > MaxValue))
            throw new InvalidValueException($"Les valeurs nutritionnelles doivent être comprises entre 0 et {MaxValue}.");
    }
}
