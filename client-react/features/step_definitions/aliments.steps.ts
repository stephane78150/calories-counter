import { Then, When } from '@cucumber/cucumber'
import assert from 'node:assert/strict'
import { BASE_URL, type CalorieWorld } from '../support/world.ts'

// A number input takes a dot: the feature writes decimals with a comma, as the screen does.
const asInputNumber = (text: string) => text.replace(',', '.')

/** The row of a Food on the Foods page, found by the name in its header cell. */
export const foodRow = (world: CalorieWorld, food: string) =>
  world.page.getByRole('row').filter({ has: world.page.getByRole('rowheader', { name: food, exact: true }) })

When("j'ouvre la page des aliments", async function (this: CalorieWorld) {
  await this.page.goto(`${BASE_URL}/foods`)
  await this.page.getByRole('heading', { level: 1, name: 'Aliments', exact: true }).waitFor({ state: 'visible' })
})

When('je clique sur le lien {string} de la navigation', async function (this: CalorieWorld, name: string) {
  await this.page.getByRole('navigation').getByRole('link', { name, exact: true }).click()
})

When(
  "j'ajoute l'aliment {string} en {string} avec la quantité par défaut {string} et les valeurs {string}, {string}, {string}, {string} et {string}",
  async function (
    this: CalorieWorld,
    name: string,
    unit: string,
    quantity: string,
    calories: string,
    protein: string,
    carbs: string,
    fat: string,
    fiber: string,
  ) {
    const page = this.page
    await page.getByLabel('Nom', { exact: true }).fill(name)
    await page.getByLabel('Unité').selectOption(unit)
    await page.getByLabel('Quantité par défaut', { exact: true }).fill(asInputNumber(quantity))
    await page.getByLabel('Calories (kcal)', { exact: true }).fill(asInputNumber(calories))
    await page.getByLabel('Protéines (g)', { exact: true }).fill(asInputNumber(protein))
    await page.getByLabel('Glucides (g)', { exact: true }).fill(asInputNumber(carbs))
    await page.getByLabel('Lipides (g)', { exact: true }).fill(asInputNumber(fat))
    await page.getByLabel('Fibres (g)', { exact: true }).fill(asInputNumber(fiber))
    await page.getByRole('button', { name: "Ajouter l'aliment", exact: true }).click()
  },
)

Then(
  "la ligne de l'aliment {string} contient {string}, {string}, {string}, {string}, {string} et {string}",
  async function (this: CalorieWorld, food: string, unit: string, calories: string, protein: string, carbs: string, fat: string, fiber: string) {
    await rowContains(this, food, [unit, calories, protein, carbs, fat, fiber])
  },
)

Then("la ligne de l'aliment {string} contient {string}, {string} et {string}", async function (this: CalorieWorld, food: string, first: string, second: string, third: string) {
  await rowContains(this, food, [first, second, third])
})

When("je modifie l'aliment {string}", async function (this: CalorieWorld, food: string) {
  await this.page.getByRole('button', { name: `Modifier ${food}`, exact: true }).click()
})

Then('le champ {string} du formulaire contient {string}', async function (this: CalorieWorld, label: string, value: string) {
  assert.equal(await this.page.getByLabel(label, { exact: true }).inputValue(), value)
})

When("j'enregistre {string} dans le champ {string} du formulaire", async function (this: CalorieWorld, value: string, label: string) {
  await this.page.getByLabel(label, { exact: true }).fill(asInputNumber(value))
})

When("j'enregistre la modification", async function (this: CalorieWorld) {
  await this.page.getByRole('button', { name: 'Enregistrer', exact: true }).click()
})

When("je supprime l'aliment {string} de la liste en {word} la confirmation", async function (this: CalorieWorld, food: string, choice: string) {
  this.page.once('dialog', (dialog) => {
    this.confirmation = dialog.message()
    void (choice === 'acceptant' ? dialog.accept() : dialog.dismiss())
  })
  await this.page.getByRole('button', { name: `Supprimer ${food}`, exact: true }).click()
})

Then('la confirmation demandée est {string}', function (this: CalorieWorld, message: string) {
  assert.equal(this.confirmation, message)
})

Then("il n'y a pas de ligne pour l'aliment {string}", async function (this: CalorieWorld, food: string) {
  await this.page.getByRole('heading', { level: 1, name: 'Aliments', exact: true }).waitFor({ state: 'visible' })
  await foodRow(this, food).waitFor({ state: 'detached' })
})

// Each expected text must be the whole text of one cell of the row.
async function rowContains(world: CalorieWorld, food: string, expected: string[]) {
  const row = foodRow(world, food)
  await row.waitFor({ state: 'visible' })
  const cells = (await row.getByRole('cell').allInnerTexts()).map((text) => text.replace(/\s+/g, ' ').trim())
  for (const text of expected) {
    assert.ok(cells.includes(text), `« ${text} » n'est pas une cellule de la ligne de « ${food} » : ${cells.join(' | ')}`)
  }
}
