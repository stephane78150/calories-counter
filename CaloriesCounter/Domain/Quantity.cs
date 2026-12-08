namespace CaloriesCounter.Domain;

/// <summary>Quantity of a food taken: above 0, up to 10000 (grams or pieces). Rejects other values when built.</summary>
public sealed record Quantity
{
    public const decimal Max = 10000;

    public Quantity(decimal value)
    {
        if (value is not (> 0 and <= Max))
            throw new InvalidValueException($"La quantité doit être supérieure à 0 et au plus égale à {Max}.");

        Value = value;
    }

    // Used by EF Core, which then sets the value.
    private Quantity() { }

    public decimal Value { get; private set; }
}
