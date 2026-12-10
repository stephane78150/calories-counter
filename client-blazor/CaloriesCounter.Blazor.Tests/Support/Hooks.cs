using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Reqnroll;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace CaloriesCounter.Blazor.Tests.Support;

/// <summary>
/// Starts what every scenario shares: the fake API, the Blazor front pointed at it, and a browser. The scenarios run one
/// after the other, each with a fresh browser context and a reset API.
/// </summary>
[Binding]
public sealed class Hooks(Scenario scenario)
{
    private static FakeApi api = default!;
    private static BlazorApp app = default!;
    private static string baseUrl = "";
    private static IPlaywright playwright = default!;
    private static IBrowser browser = default!;

    [BeforeTestRun]
    public static async Task StartEverything()
    {
        api = new FakeApi();
        app = new BlazorApp(api.Url);
        app.UseKestrel(0);
        app.StartServer();
        baseUrl = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        playwright = await Playwright.CreateAsync();
        browser = await playwright.Chromium.LaunchAsync();
    }

    [AfterTestRun]
    public static async Task StopEverything()
    {
        await browser.CloseAsync();
        playwright.Dispose();
        await app.DisposeAsync();
        api.Dispose();
    }

    [BeforeScenario]
    public async Task OpenBrowser()
    {
        api.Reset();
        scenario.Api = api;
        scenario.BaseUrl = baseUrl;
        scenario.Context = await browser.NewContextAsync();
        scenario.Page = await scenario.Context.NewPageAsync();
    }

    [AfterScenario]
    public async Task CloseBrowser() => await scenario.Context.CloseAsync();
}
