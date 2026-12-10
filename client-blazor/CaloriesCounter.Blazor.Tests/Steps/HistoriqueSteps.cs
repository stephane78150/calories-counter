using System.Text.RegularExpressions;
using CaloriesCounter.Blazor.Tests.Support;
using Microsoft.Playwright;
using Reqnroll;

namespace CaloriesCounter.Blazor.Tests.Steps;

[Binding]
public sealed class HistoriqueSteps(Scenario scenario)
{
    private IPage Page => scenario.Page;

    [StepDefinition("j'ouvre l'historique")]
    public async Task OpenHistory()
    {
        await Page.GotoAsync($"{scenario.BaseUrl}/history");
        await Page.GetByRole(AriaRole.Heading, new() { Level = 1, Name = "Historique", Exact = true }).WaitForAsync(Locate.Visible);
    }

    [StepDefinition("j'ouvre la journée {string}")]
    public async Task OpenDayFromHistory(string shortDate) =>
        await Page.GetByRole(AriaRole.Link, new() { Name = shortDate, Exact = true }).ClickAsync();

    [StepDefinition("je vois {string}")]
    public async Task See(string text) => await Page.GetByText(text, new() { Exact = true }).WaitForAsync(Locate.Visible);

    [StepDefinition("je vois les lignes de l'historique dans l'ordre {string} puis {string}")]
    public async Task SeeRowsInOrder(string first, string second)
    {
        var rows = Page.GetByRole(AriaRole.Row);
        await rows.Nth(2).WaitForAsync(Locate.Visible);
        var texts = await rows.AllInnerTextsAsync();
        texts[1].Should().Contain(first, "first row");
        texts[2].Should().Contain(second, "second row");
    }

    [StepDefinition("la journée {string} a {string} absorbées, {string} de dépense sportive et la note {string}")]
    public async Task DayHasValues(string shortDate, string calories, string expenditure, string note)
    {
        var row = Page.GetByRole(AriaRole.Row).Filter(new() { HasText = shortDate });
        await row.WaitForAsync(Locate.Visible);
        var text = await row.InnerTextAsync();
        text.Should().Contain(calories);
        text.Should().Contain(expenditure);
        text.Should().Contain(note);
    }

    // The page reads today from the browser clock: it is fixed, so the 7 days of the chart are known.
    [StepDefinition("nous sommes le {string}")]
    public async Task WeAreOn(string date) => await Page.Clock.SetFixedTimeAsync(DateTime.Parse($"{date}T12:00:00"));

    private ILocator Points(string series) => Page.GetByRole(AriaRole.Img, new() { NameRegex = new Regex($"^{Regex.Escape(series)}, ") });

    [StepDefinition("la courbe {string} a 7 points, du {string} au {string}")]
    public async Task ChartHasSevenPoints(string series, string first, string last)
    {
        var found = Points(series);
        await found.First.WaitForAsync(Locate.Visible);
        var names = await found.EvaluateAllAsync<string[]>("nodes => nodes.map(node => node.getAttribute('aria-label') ?? '')");
        names.Should().HaveCount(7);
        names[0].Should().StartWith($"{series}, {first} :");
        names[6].Should().StartWith($"{series}, {last} :");
    }

    [StepDefinition("la courbe {string} vaut {string} le {string}")]
    public async Task ChartPointValue(string series, string value, string date) =>
        await Page.GetByRole(AriaRole.Img, new() { Name = $"{series}, {date} : {value}", Exact = true }).WaitForAsync(Locate.Visible);

    [StepDefinition("la légende de la courbe nomme {string} et {string}")]
    public async Task LegendNames(string first, string second)
    {
        await Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = first }).WaitForAsync(Locate.Visible);
        await Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = second }).WaitForAsync(Locate.Visible);
    }
}
