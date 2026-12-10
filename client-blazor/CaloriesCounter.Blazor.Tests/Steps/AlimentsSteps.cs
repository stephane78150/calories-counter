using CaloriesCounter.Blazor.Tests.Support;
using Microsoft.Playwright;
using Reqnroll;

namespace CaloriesCounter.Blazor.Tests.Steps;

[Binding]
public sealed class AlimentsSteps(Scenario scenario)
{
    private IPage Page => scenario.Page;

    // A number input takes a dot: the feature writes decimals with a comma, as the screen does.
    private static string AsInputNumber(string text) => text.Replace(',', '.');

    [StepDefinition("j'ouvre la page des aliments")]
    public async Task OpenFoodsPage()
    {
        await Page.GotoAsync($"{scenario.BaseUrl}/foods");
        await Page.GetByRole(AriaRole.Heading, new() { Level = 1, Name = "Aliments", Exact = true }).WaitForAsync(Locate.Visible);
    }

    [StepDefinition("je clique sur le lien {string} de la navigation")]
    public async Task ClickNavigationLink(string name) =>
        await Page.GetByRole(AriaRole.Navigation).GetByRole(AriaRole.Link, new() { Name = name, Exact = true }).ClickAsync();

    [StepDefinition("j'ajoute l'aliment {string} en {string} avec la quantité par défaut {string} et les valeurs {string}, {string}, {string}, {string} et {string}")]
    public async Task AddFood(string name, string unit, string quantity, string calories, string protein, string carbs, string fat, string fiber)
    {
        await Page.GetByLabel("Nom", new() { Exact = true }).FillAsync(name);
        await Page.GetByLabel("Unité").SelectOptionAsync(unit);
        await Page.GetByLabel("Quantité par défaut", new() { Exact = true }).FillAsync(AsInputNumber(quantity));
        await Page.GetByLabel("Calories (kcal)", new() { Exact = true }).FillAsync(AsInputNumber(calories));
        await Page.GetByLabel("Protéines (g)", new() { Exact = true }).FillAsync(AsInputNumber(protein));
        await Page.GetByLabel("Glucides (g)", new() { Exact = true }).FillAsync(AsInputNumber(carbs));
        await Page.GetByLabel("Lipides (g)", new() { Exact = true }).FillAsync(AsInputNumber(fat));
        await Page.GetByLabel("Fibres (g)", new() { Exact = true }).FillAsync(AsInputNumber(fiber));
        await Page.GetByRole(AriaRole.Button, new() { Name = "Ajouter l'aliment", Exact = true }).ClickAsync();
    }

    [StepDefinition("la ligne de l'aliment {string} contient {string}, {string}, {string}, {string}, {string} et {string}")]
    public async Task RowContainsSix(string food, string unit, string calories, string protein, string carbs, string fat, string fiber) =>
        await RowContains(food, [unit, calories, protein, carbs, fat, fiber]);

    [StepDefinition("la ligne de l'aliment {string} contient {string}, {string} et {string}")]
    public async Task RowContainsThree(string food, string first, string second, string third) =>
        await RowContains(food, [first, second, third]);

    [StepDefinition("je modifie l'aliment {string}")]
    public async Task EditFood(string food) =>
        await Page.GetByRole(AriaRole.Button, new() { Name = $"Modifier {food}", Exact = true }).ClickAsync();

    [StepDefinition("le champ {string} du formulaire contient {string}")]
    public async Task FormFieldContains(string label, string value) =>
        // The form is filled after a round trip to the server: the assertion waits for it.
        await Assertions.Expect(Page.GetByLabel(label, new() { Exact = true })).ToHaveValueAsync(value);

    [StepDefinition("j'enregistre {string} dans le champ {string} du formulaire")]
    public async Task EnterInFormField(string value, string label) =>
        await Page.GetByLabel(label, new() { Exact = true }).FillAsync(AsInputNumber(value));

    [StepDefinition("j'enregistre la modification")]
    public async Task SaveEdit() => await Page.GetByRole(AriaRole.Button, new() { Name = "Enregistrer", Exact = true }).ClickAsync();

    [StepDefinition("je supprime l'aliment {string} de la liste en {word} la confirmation")]
    public async Task DeleteFoodFromList(string food, string choice)
    {
        var answered = new TaskCompletionSource();

        async void OnDialog(object? sender, IDialog dialog)
        {
            scenario.Confirmation = dialog.Message;
            await (choice == "acceptant" ? dialog.AcceptAsync() : dialog.DismissAsync());
            answered.TrySetResult();
        }

        Page.Dialog += OnDialog;
        await Page.GetByRole(AriaRole.Button, new() { Name = $"Supprimer {food}", Exact = true }).ClickAsync();
        await answered.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Page.Dialog -= OnDialog;
    }

    [StepDefinition("la confirmation demandée est {string}")]
    public void ConfirmationIs(string message) => scenario.Confirmation.Should().Be(message);

    [StepDefinition("il n'y a pas de ligne pour l'aliment {string}")]
    public async Task NoRowFor(string food)
    {
        await Page.GetByRole(AriaRole.Heading, new() { Level = 1, Name = "Aliments", Exact = true }).WaitForAsync(Locate.Visible);
        await Locate.FoodRow(Page, food).WaitForAsync(new() { State = WaitForSelectorState.Detached });
    }

    // Each expected text must be the whole text of one cell of the row.
    private async Task RowContains(string food, string[] expected)
    {
        var row = Locate.FoodRow(Page, food);
        await row.WaitForAsync(Locate.Visible);
        var cells = (await row.GetByRole(AriaRole.Cell).AllInnerTextsAsync())
            .Select(text => System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim())
            .ToList();
        foreach (var text in expected)
        {
            cells.Should().Contain(text, $"« {text} » must be a cell of the row of « {food} »: {string.Join(" | ", cells)}");
        }
    }
}
