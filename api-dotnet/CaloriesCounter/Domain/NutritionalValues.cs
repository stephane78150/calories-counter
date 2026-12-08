namespace CaloriesCounter.Domain;

/// <summary>Calories, protein, carbs, fat and fiber. A value object: it scales and adds up.</summary>
public sealed record NutritionalValues(decimal Calories, decimal Protein, decimal Carbs, decimal Fat, decimal Fiber)
{
    public static readonly NutritionalValues Zero = new(0, 0, 0, 0, 0);

    /// <summary>Used by EF Core, which then sets each value.</summary>
    private NutritionalValues() : this(0, 0, 0, 0, 0) { }

    public NutritionalValues Scale(decimal factor) =>
        new(Calories * factor, Protein * factor, Carbs * factor, Fat * factor, Fiber * factor);

    public NutritionalValues Add(NutritionalValues other) =>
        new(Calories + other.Calories, Protein + other.Protein, Carbs + other.Carbs, Fat + other.Fat, Fiber + other.Fiber);
}
