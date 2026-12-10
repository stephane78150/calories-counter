namespace CaloriesCounter.Blazor.Components.Ui;

/// <summary>
/// The Tailwind classes shared by several components of the design system (ADR 0010, ADR 0021): the same classes as
/// the React app's `src/ui/`, so the two fronts look alike.
/// </summary>
public static class Styles
{
    /// <summary>The shape of every card surface: corners, border and shadow.</summary>
    public const string SurfaceShape = "rounded-3xl border border-stone-200 shadow-sm shadow-stone-900/5";

    /// <summary>The look of a card surface: its shape on the light surface.</summary>
    public const string Surface = SurfaceShape + " bg-stone-50";

    /// <summary>The classes of every text-like control (input, select, textarea): one border, one focus ring.</summary>
    public const string Control =
        "w-full rounded-2xl border border-stone-300 bg-stone-100 px-4 py-2.5 text-sm shadow-xs text-stone-900 placeholder:text-stone-600 transition-colors duration-150 hover:border-lime-500 focus:border-lime-500 focus:ring-[3px] focus:ring-lime-500/40 disabled:opacity-60";

    /// <summary>The classes of the tables of the app: one row rule, one cell padding, numbers aligned right.</summary>
    public const string Table = "w-full border-separate border-spacing-0 text-sm";

    public const string HeadCell =
        "border-b border-stone-300 bg-stone-100 px-3 py-3 text-left text-xs font-bold uppercase tracking-widest text-stone-600";

    public const string Cell = "border-b border-stone-200 px-3 py-3 align-middle";

    public const string Numeric = "text-right tabular-nums";
}
