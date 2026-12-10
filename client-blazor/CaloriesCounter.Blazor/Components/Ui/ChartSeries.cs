namespace CaloriesCounter.Blazor.Components.Ui;

/// <summary>
/// A line of the <see cref="LineChart"/>. The classes are Tailwind's: <c>stroke-…</c> for the line, <c>fill-…</c> for its
/// points and <c>bg-…</c> for its swatch in the legend.
/// </summary>
/// <param name="Values">One value per label.</param>
/// <param name="Format">How a value of this series is written, for the points and the text alternative.</param>
public sealed record ChartSeries(
    string Name,
    IReadOnlyList<decimal> Values,
    string LineClass,
    string PointClass,
    string SwatchClass,
    Func<decimal, string> Format,
    bool Dashed = false);
