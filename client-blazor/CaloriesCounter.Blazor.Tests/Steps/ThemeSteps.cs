using System.Text.RegularExpressions;
using CaloriesCounter.Blazor.Tests.Support;
using Microsoft.Playwright;
using Reqnroll;

namespace CaloriesCounter.Blazor.Tests.Steps;

[Binding]
public sealed class ThemeSteps(Scenario scenario)
{
    private IPage Page => scenario.Page;

    private ILocator ThemeButton => Page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("^Activer le mode ") });

    [StepDefinition("mon système préfère le mode sombre")]
    public async Task SystemPrefersDark() => await Page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Dark });

    [StepDefinition("j'active le mode sombre")]
    public async Task ActivateDark() => await Page.GetByRole(AriaRole.Button, new() { Name = "Activer le mode sombre" }).ClickAsync();

    [StepDefinition("j'active le mode clair")]
    public async Task ActivateLight() => await Page.GetByRole(AriaRole.Button, new() { Name = "Activer le mode clair" }).ClickAsync();

    // The theme is the `data-theme` attribute of the page: the colors of the page change with it.
    private async Task AssertTheme(string theme) =>
        await Page.Locator($"html[data-theme=\"{theme}\"]").WaitForAsync(new() { State = WaitForSelectorState.Attached, Timeout = 3000 });

    [StepDefinition("la page est en mode sombre")]
    public async Task PageIsDark() => await AssertTheme("dark");

    [StepDefinition("la page est en mode clair")]
    public async Task PageIsLight() => await AssertTheme("light");

    [StepDefinition("le bouton de thème propose {string}")]
    public async Task ThemeButtonOffers(string name) => await Assertions.Expect(ThemeButton).ToHaveAttributeAsync("title", name);
}
