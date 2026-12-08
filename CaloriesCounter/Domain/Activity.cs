namespace CaloriesCounter.Domain;

/// <summary>Swimming minutes and step count of a day. Rejects values out of range when built.</summary>
public sealed record Activity
{
    public const int MaxSwimmingMinutes = 1440;
    public const int MaxSteps = 200_000;

    public static readonly Activity None = new(0, 0);

    public Activity(int swimmingMinutes, int steps)
    {
        if (swimmingMinutes is < 0 or > MaxSwimmingMinutes)
            throw new InvalidValueException($"Les minutes de natation doivent être comprises entre 0 et {MaxSwimmingMinutes}.");
        if (steps is < 0 or > MaxSteps)
            throw new InvalidValueException($"Le nombre de pas doit être compris entre 0 et {MaxSteps}.");

        SwimmingMinutes = swimmingMinutes;
        Steps = steps;
    }

    // Used by EF Core, which then sets each property.
    private Activity() { }

    public int SwimmingMinutes { get; private set; }
    public int Steps { get; private set; }
}
