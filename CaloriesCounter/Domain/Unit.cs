namespace CaloriesCounter.Domain;

/// <summary>How a food is counted: Weighed food in grams, Counted food in whole units or fractions.</summary>
public sealed record Unit
{
    public static readonly Unit Weighed = new("g");
    public static readonly Unit Counted = new("piece");

    private Unit(string symbol)
    {
        Symbol = symbol;
    }

    /// <summary>The symbol stored in the reference files and the database: "g" or "piece".</summary>
    public string Symbol { get; }

    public bool IsWeighed => this == Weighed;

    /// <summary>How much of a food per 100 g, or per piece, a quantity stands for.</summary>
    public decimal FactorFor(Quantity quantity) => IsWeighed ? quantity.Value / 100 : quantity.Value;

    public static Unit Parse(string symbol) => symbol switch
    {
        "g" => Weighed,
        "piece" => Counted,
        _ => throw new InvalidValueException($"Unité inconnue : « {symbol} »."),
    };
}
