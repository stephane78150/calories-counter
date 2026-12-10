using Microsoft.Playwright;

namespace CaloriesCounter.Blazor.Tests.Support;

/// <summary>The parts of a page that several steps look for.</summary>
public static class Locate
{
    public static readonly LocatorWaitForOptions Visible = new() { State = WaitForSelectorState.Visible };

    /// <summary>The card of an intake on « Journée », found by the name of its food.</summary>
    public static ILocator FoodCard(IPage page, string food) => page.GetByRole(AriaRole.Article, new() { Name = food, Exact = true });

    /// <summary>The row of a Food on the Foods page, found by the name in its header cell.</summary>
    public static ILocator FoodRow(IPage page, string food) =>
        page.GetByRole(AriaRole.Row).Filter(new() { Has = page.GetByRole(AriaRole.Rowheader, new() { Name = food, Exact = true }) });

    /// <summary>Today's date on this computer, as yyyy-mm-dd: the browser's, since the tests run on the same computer.</summary>
    public static string Today() => DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
}
