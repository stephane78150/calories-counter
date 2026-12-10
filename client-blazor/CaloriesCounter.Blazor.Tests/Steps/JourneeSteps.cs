using CaloriesCounter.Blazor.Tests.Support;
using Microsoft.Playwright;
using Reqnroll;

namespace CaloriesCounter.Blazor.Tests.Steps;

[Binding]
public sealed class JourneeSteps(Scenario scenario)
{
    private IPage Page => scenario.Page;

    // The figures the page is checked against are the feature files': the fake API keeps the days they quote.
    [StepDefinition("la journée du {string} est enregistrée")]
    public void DayIsRecorded(string date) => scenario.Api.RecordDay(date);

    [StepDefinition("une consommation hors liste {string} est enregistrée le {string}")]
    public void OffListIntakeIsRecorded(string label, string date) => scenario.Api.RecordOffListIntake(label, date);

    [StepDefinition("j'ouvre la journée du {string}")]
    public async Task OpenDay(string date)
    {
        await Page.GotoAsync($"{scenario.BaseUrl}/day/{date}");
        await Page.GetByRole(AriaRole.Heading, new() { Level = 1 }).WaitForAsync(Locate.Visible);
    }

    [StepDefinition("j'ouvre la page Journée")]
    public async Task OpenDayPage()
    {
        await Page.GotoAsync($"{scenario.BaseUrl}/day");
        await Page.GetByRole(AriaRole.Heading, new() { Level = 1 }).WaitForAsync(Locate.Visible);
    }

    [StepDefinition("je choisis la date {string}")]
    public async Task ChooseDate(string date) => await Page.GetByLabel("Date").FillAsync(date);

    [StepDefinition("je vois le titre {string}")]
    public async Task SeeTitle(string title) =>
        await Page.GetByRole(AriaRole.Heading, new() { Level = 1, Name = title, Exact = true }).WaitForAsync(Locate.Visible);

    [StepDefinition("je vois le repas {string}")]
    public async Task SeeMeal(string heading) =>
        await Page.GetByRole(AriaRole.Heading, new() { Level = 2, Name = heading, Exact = true }).WaitForAsync(Locate.Visible);

    [StepDefinition("je vois l'aliment {string} en {string} pour {string}")]
    public async Task SeeFood(string food, string quantity, string kcal)
    {
        var card = Locate.FoodCard(Page, food);
        await card.WaitForAsync(Locate.Visible);
        var text = await card.InnerTextAsync();
        text.Should().Contain(quantity, $"« {quantity} » must be on the card: {text}");
        text.Should().Contain(kcal, $"« {kcal} » must be on the card: {text}");
    }

    [StepDefinition("je vois le total du jour {string}")]
    public async Task SeeDayTotal(string value) =>
        await Page.GetByRole(AriaRole.Region, new() { Name = "Total du jour" }).GetByText(value, new() { Exact = true }).WaitForAsync(Locate.Visible);

    [StepDefinition("je vois la dépense sportive {string}")]
    public async Task SeeExpenditure(string value) =>
        await Page.GetByText($"Dépense sportive : {value}", new() { Exact = true }).WaitForAsync(Locate.Visible);

    [StepDefinition("je vois la note de faim {string}")]
    public async Task SeeHungerNote(string note)
    {
        // The note is an editable field, so its value is what the page shows.
        var field = Page.GetByLabel("Note de faim", new() { Exact = true });
        await field.WaitForAsync(Locate.Visible);
        await Assertions.Expect(field).ToHaveValueAsync(note);
    }

    [StepDefinition("la date affichée est aujourd'hui")]
    public async Task DateIsToday()
    {
        var dateField = Page.GetByLabel("Date");
        await dateField.WaitForAsync(Locate.Visible);
        await Assertions.Expect(dateField).ToHaveValueAsync(Locate.Today());
    }

    [StepDefinition("la fiche {string} montre son illustration")]
    public async Task CardShowsIllustration(string food)
    {
        var image = Locate.FoodCard(Page, food).GetByRole(AriaRole.Img, new() { Name = $"Illustration : {food}", Exact = true });
        await image.WaitForAsync(Locate.Visible);
        // The picture is really served, not only asked for.
        await Page.WaitForFunctionAsync("element => element.naturalWidth > 0", await image.ElementHandleAsync());
    }

    [StepDefinition("la fiche {string} montre un emplacement sans illustration")]
    public async Task CardShowsPlaceholder(string food) =>
        await Locate.FoodCard(Page, food).GetByRole(AriaRole.Img, new() { Name = "Pas d'illustration", Exact = true }).WaitForAsync(Locate.Visible);

    [StepDefinition("le tableau de la fiche {string} contient :")]
    public async Task CardTableContains(string food, DataTable expected)
    {
        var table = Locate.FoodCard(Page, food).GetByRole(AriaRole.Table);
        await table.WaitForAsync(Locate.Visible);
        // The text as written, not as styled: the headers may be shown in capitals.
        var headers = (await table.GetByRole(AriaRole.Columnheader).AllTextContentsAsync()).Select(text => text.Trim());
        var values = (await table.GetByRole(AriaRole.Cell).AllTextContentsAsync()).Select(text => text.Trim());
        headers.Should().Equal(expected.Header);
        values.Should().Equal(expected.Rows[0].Select(cell => cell.Value));
    }
}
