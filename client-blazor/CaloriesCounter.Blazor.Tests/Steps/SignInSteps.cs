using CaloriesCounter.Blazor.Tests.Support;
using Microsoft.Playwright;
using Reqnroll;

namespace CaloriesCounter.Blazor.Tests.Steps;

/// <summary>
/// The steps of the French feature files, shared with the React app. A step is bound whatever its keyword is
/// (<c>StepDefinition</c>), as Cucumber.js does.
/// </summary>
[Binding]
public sealed class SignInSteps(Scenario scenario)
{
    private ILocator PasswordField => scenario.Page.GetByLabel("Mot de passe");

    private static readonly LocatorWaitForOptions Visible = new() { State = WaitForSelectorState.Visible };

    private async Task SignInWith(string password)
    {
        await scenario.Page.GotoAsync($"{scenario.BaseUrl}/sign-in");
        await PasswordField.FillAsync(password);
        await scenario.Page.GetByRole(AriaRole.Button, new() { Name = "Se connecter" }).ClickAsync();
    }

    [StepDefinition("j'ouvre la page de connexion")]
    public async Task OpenSignInPage()
    {
        await scenario.Page.GotoAsync($"{scenario.BaseUrl}/sign-in");
        await PasswordField.WaitForAsync(Visible);
    }

    [StepDefinition("je suis connecté")]
    public async Task SignedIn()
    {
        await SignInWith(FakeApi.Password);
        await scenario.Page.GetByRole(AriaRole.Link, new() { Name = "Journée" }).WaitForAsync(Visible);
    }

    [StepDefinition("je ne suis pas connecté")]
    public async Task NotSignedIn()
    {
        await scenario.Page.GotoAsync($"{scenario.BaseUrl}/sign-in");
        await PasswordField.WaitForAsync(Visible);
    }

    [StepDefinition("j'ouvre l'application")]
    public async Task OpenApplication() => await scenario.Page.GotoAsync(scenario.BaseUrl);

    [StepDefinition("je saisis le mot de passe {string}")]
    public async Task EnterPassword(string password) => await PasswordField.FillAsync(password);

    [StepDefinition("je me connecte")]
    public async Task SignIn() => await scenario.Page.GetByRole(AriaRole.Button, new() { Name = "Se connecter" }).ClickAsync();

    [StepDefinition("je me déconnecte")]
    public async Task SignOut() => await scenario.Page.GetByRole(AriaRole.Button, new() { Name = "Se déconnecter" }).ClickAsync();

    [StepDefinition("je recharge la page")]
    public async Task Reload() => await scenario.Page.ReloadAsync();

    [StepDefinition("ma session expire")]
    public void SessionExpires() =>
        // Ends the session on the fake API only, as an expired cookie would: the front still shows the page.
        scenario.Api.ExpireSessions();

    [StepDefinition("je vois les liens de navigation {string} et {string}")]
    public async Task SeeNavigationLinks(string first, string second)
    {
        await scenario.Page.GetByRole(AriaRole.Link, new() { Name = first }).WaitForAsync(Visible);
        await scenario.Page.GetByRole(AriaRole.Link, new() { Name = second }).WaitForAsync(Visible);
    }

    [StepDefinition("je vois l'erreur {string}")]
    public async Task SeeError(string message)
    {
        var alert = scenario.Page.Locator("main").GetByRole(AriaRole.Alert);
        await alert.WaitForAsync(Visible);
        (await alert.TextContentAsync()).Should().Be(message);
    }

    [StepDefinition("je suis sur la page de connexion")]
    public async Task OnSignInPage()
    {
        await PasswordField.WaitForAsync(Visible);
        scenario.Page.Url.Should().MatchRegex("/sign-in$");
    }
}
