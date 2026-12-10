namespace CaloriesCounter.Blazor.Components.Ui;

public enum ButtonVariant
{
    Primary,
    Secondary,
    Ghost,
    Danger,
}

/// <summary>The classes of <see cref="Button"/> and of the icon button.</summary>
public static class ButtonStyles
{
    public const string Base =
        "inline-flex items-center justify-center rounded-full transition duration-150 motion-safe:active:scale-95 focus-visible:ring-[3px] focus-visible:ring-lime-500/50 disabled:cursor-not-allowed disabled:opacity-50";

    public static string Of(ButtonVariant variant) => variant switch
    {
        ButtonVariant.Primary => "bg-lime-400 text-black shadow-sm shadow-lime-950/20 hover:shadow-md hover:brightness-95",
        ButtonVariant.Secondary => "border border-stone-300 bg-stone-50 text-stone-900 hover:border-lime-500 hover:bg-lime-50",
        ButtonVariant.Ghost => "text-stone-700 hover:bg-lime-100 hover:text-lime-900",
        ButtonVariant.Danger => "text-red-600 hover:bg-red-50",
        _ => throw new ArgumentOutOfRangeException(nameof(variant)),
    };
}
