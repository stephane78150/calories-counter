namespace CaloriesCounter.Domain;

/// <summary>
/// How a food is counted: Weighed food in grams, Volume food in milliliters, Counted food in whole units or fractions.
/// </summary>
public sealed record Unit
{
    public static readonly Unit Weighed = new("g");
    public static readonly Unit Counted = new("piece");
    public static readonly Unit Volume = new("ml");

    private Unit(string symbol)
    {
        Symbol = symbol;
    }

    /// <summary>The symbol stored in the reference files and the database: "g", "ml" or "piece".</summary>
    public string Symbol { get; }

    /// <summary>Whether the values of a food are per 100 g or per 100 ml, rather than per piece.</summary>
    public bool IsPer100 => this != Counted;

    /// <summary>How much of a food per 100 g, per 100 ml or per piece a quantity stands for.</summary>
    public decimal FactorFor(Quantity quantity) => IsPer100 ? quantity.Value / 100 : quantity.Value;

    public static Unit Parse(string symbol) => symbol switch
    {
        "g" => Weighed,
        "piece" => Counted,
        "ml" => Volume,
        _ => throw new InvalidValueException($"Unité inconnue : « {symbol} »."),
    };
}
