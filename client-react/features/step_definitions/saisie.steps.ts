import { Then, When } from '@cucumber/cucumber'
import assert from 'node:assert/strict'
import { foodCard, type CalorieWorld } from '../support/world.ts'

When('je choisis le repas {string}', async function (this: CalorieWorld, meal: string) {
  await this.page.getByLabel('Repas').selectOption({ label: meal })
})

When("je choisis l'aliment {string}", async function (this: CalorieWorld, food: string) {
  await this.page.getByLabel('Aliment').selectOption({ label: food })
})

When('je saisis la quantité {string}', async function (this: CalorieWorld, quantity: string) {
  await this.page.getByLabel(/^Quantité/).fill(quantity)
})

When("j'ajoute la consommation", async function (this: CalorieWorld) {
  await this.page.getByRole('button', { name: 'Ajouter', exact: true }).click()
})

// Saving happens when the user leaves a field, so each entry ends by leaving it.
When('je saisis {string} dans le champ {string}', async function (this: CalorieWorld, value: string, field: string) {
  const input = this.page.getByLabel(field, { exact: true })
  await input.fill(value)
  await input.blur()
})

When('je saisis la note de faim {string}', async function (this: CalorieWorld, note: string) {
  const field = this.page.getByLabel('Note de faim', { exact: true })
  await field.fill(note)
  await field.blur()
})

When("je supprime l'aliment {string}", async function (this: CalorieWorld, food: string) {
  await foodCard(this, food).getByRole('button', { name: 'Supprimer', exact: true }).click()
})

// Tabs through the page as a keyboard user does, until the button has the focus.
When("j'atteins au clavier le bouton {string} de la fiche {string}", async function (this: CalorieWorld, name: string, food: string) {
  const button = foodCard(this, food).getByRole('button', { name, exact: true })
  await button.waitFor({ state: 'visible' })
  for (let presses = 0; presses < 50; presses++) {
    await this.page.keyboard.press('Tab')
    if ((await button.and(this.page.locator(':focus')).count()) === 1) return
  }
  assert.fail(`The button « ${name} » of « ${food} » cannot be reached with Tab`)
})

Then("ce bouton montre qu'il a le focus", async function (this: CalorieWorld) {
  // Something must be drawn around it: an outline or a shadow. Run in the page, which has the DOM these steps lack.
  const shown = await this.page.evaluate(`(() => {
    const element = document.activeElement
    const style = getComputedStyle(element)
    return element.matches(':focus-visible') && (style.outlineStyle !== 'none' || style.boxShadow !== 'none')
  })()`)
  assert.ok(shown, 'The focused button shows no focus')
})

When("j'appuie sur Entrée", async function (this: CalorieWorld) {
  await this.page.keyboard.press('Enter')
})

Then('le champ de quantité s\'appelle {string}', async function (this: CalorieWorld, label: string) {
  await this.page.getByLabel(label, { exact: true }).waitFor({ state: 'visible' })
})

Then('je ne vois pas de champ de quantité', async function (this: CalorieWorld) {
  assert.equal(await this.page.getByLabel(/^Quantité/).count(), 0)
})

Then('le champ {string} contient {string}', async function (this: CalorieWorld, label: string, value: string) {
  assert.equal(await this.page.getByLabel(label, { exact: true }).inputValue(), value)
})

Then("je ne vois plus l'aliment {string}", async function (this: CalorieWorld, food: string) {
  await foodCard(this, food).waitFor({ state: 'detached' })
})
