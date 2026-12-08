import { Then, When } from '@cucumber/cucumber'
import type { CalorieWorld } from '../support/world.ts'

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
  await this.page.getByRole('row').filter({ hasText: food }).getByRole('button', { name: 'Supprimer', exact: true }).click()
})

Then('le champ de quantité s\'appelle {string}', async function (this: CalorieWorld, label: string) {
  await this.page.getByLabel(label, { exact: true }).waitFor({ state: 'visible' })
})

Then("je ne vois plus l'aliment {string}", async function (this: CalorieWorld, food: string) {
  await this.page.getByRole('row').filter({ hasText: food }).waitFor({ state: 'detached' })
})
