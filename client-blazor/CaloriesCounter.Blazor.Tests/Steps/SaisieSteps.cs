using System.Text.RegularExpressions;
using CaloriesCounter.Blazor.Tests.Support;
using Microsoft.Playwright;
using Reqnroll;

namespace CaloriesCounter.Blazor.Tests.Steps;

[Binding]
public sealed class SaisieSteps(Scenario scenario)
{
    private IPage Page => scenario.Page;

    [StepDefinition("je choisis le repas {string}")]
    public async Task ChooseMeal(string meal) => await Page.GetByLabel("Repas").SelectOptionAsync(new SelectOptionValue { Label = meal });

    [StepDefinition("je choisis l'aliment {string}")]
    public async Task ChooseFood(string food) => await Page.GetByLabel("Aliment").SelectOptionAsync(new SelectOptionValue { Label = food });

    [StepDefinition("je saisis la quantité {string}")]
    public async Task EnterQuantity(string quantity) => await Page.GetByLabel(new Regex("^Quantité")).FillAsync(quantity);

    [StepDefinition("j'ajoute la consommation")]
    public async Task AddIntake() => await Page.GetByRole(AriaRole.Button, new() { Name = "Ajouter", Exact = true }).ClickAsync();

    // Saving happens when the user leaves a field, so each entry ends by leaving it.
    [StepDefinition("je saisis {string} dans le champ {string}")]
    public async Task EnterInField(string value, string field)
    {
        var input = Page.GetByLabel(field, new() { Exact = true });
        await input.FillAsync(value);
        await input.BlurAsync();
    }

    [StepDefinition("je saisis la note de faim {string}")]
    public async Task EnterHungerNote(string note)
    {
        var field = Page.GetByLabel("Note de faim", new() { Exact = true });
        await field.FillAsync(note);
        await field.BlurAsync();
    }

    [StepDefinition("je supprime l'aliment {string}")]
    public async Task DeleteFood(string food) =>
        await Locate.FoodCard(Page, food).GetByRole(AriaRole.Button, new() { Name = "Supprimer", Exact = true }).ClickAsync();

    // Tabs through the page as a keyboard user does, until the button has the focus.
    [StepDefinition("j'atteins au clavier le bouton {string} de la fiche {string}")]
    public async Task ReachButtonWithKeyboard(string name, string food)
    {
        var button = Locate.FoodCard(Page, food).GetByRole(AriaRole.Button, new() { Name = name, Exact = true });
        await button.WaitForAsync(Locate.Visible);
        for (var presses = 0; presses < 50; presses++)
        {
            await Page.Keyboard.PressAsync("Tab");
            if (await button.And(Page.Locator(":focus")).CountAsync() == 1)
            {
                return;
            }
        }

        Assert.Fail($"The button « {name} » of « {food} » cannot be reached with Tab");
    }

    [StepDefinition("ce bouton montre qu'il a le focus")]
    public async Task ButtonShowsFocus()
    {
        // Something must be drawn around it: an outline or a shadow. Run in the page, which has the DOM these steps lack.
        var shown = await Page.EvaluateAsync<bool>("""
            (() => {
              const element = document.activeElement
              const style = getComputedStyle(element)
              return element.matches(':focus-visible') && (style.outlineStyle !== 'none' || style.boxShadow !== 'none')
            })()
            """);
        shown.Should().BeTrue("the focused button must show its focus");
    }

    [StepDefinition("j'appuie sur Entrée")]
    public async Task PressEnter() => await Page.Keyboard.PressAsync("Enter");

    [StepDefinition("le champ de quantité s'appelle {string}")]
    public async Task QuantityFieldIsCalled(string label) =>
        await Page.GetByLabel(label, new() { Exact = true }).WaitForAsync(Locate.Visible);

    [StepDefinition("je ne vois pas de champ de quantité")]
    public async Task NoQuantityField() => (await Page.GetByLabel(new Regex("^Quantité")).CountAsync()).Should().Be(0);

    [StepDefinition("le champ {string} contient {string}")]
    public async Task FieldContains(string label, string value) =>
        // The field is filled after a round trip to the server: the assertion waits for it.
        await Assertions.Expect(Page.GetByLabel(label, new() { Exact = true })).ToHaveValueAsync(value);

    [StepDefinition("je ne vois plus l'aliment {string}")]
    public async Task NoMoreFood(string food) =>
        await Locate.FoodCard(Page, food).WaitForAsync(new() { State = WaitForSelectorState.Detached });
}
