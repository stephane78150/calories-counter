namespace CaloriesCounter.Domain;

/// <summary>
/// Entry of the reference list: a dish or ingredient eaten regularly, with its nutritional values per 100 g
/// (Weighed food) or per piece (Counted food). The image, when there is one, is the file name of an SVG in the
/// images folder (ADR 0011).
/// </summary>
public class Food
{
    // Used by EF Core, which then sets each property.
    private Food() { }

    public Food(string name, Unit unit, NutritionalValues values, string? image = null)
    {
        Name = name;
        Unit = unit;
        Values = values;
        Image = image;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = "";
    public Unit Unit { get; private set; } = Unit.Counted;

    /// <summary>The nutritional values per 100 g or per piece.</summary>
    public NutritionalValues Values { get; private set; } = NutritionalValues.Zero;

    public string? Image { get; private set; }

    public bool HasImage => !string.IsNullOrEmpty(Image);
}
