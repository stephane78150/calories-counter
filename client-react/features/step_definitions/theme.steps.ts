import { Given, Then, When } from '@cucumber/cucumber'
import assert from 'node:assert/strict'
import type { CalorieWorld } from '../support/world.ts'

const themeButton = (world: CalorieWorld) => world.page.getByRole('button', { name: /^Activer le mode / })

Given('mon système préfère le mode sombre', async function (this: CalorieWorld) {
  await this.page.emulateMedia({ colorScheme: 'dark' })
})

When("j'active le mode sombre", async function (this: CalorieWorld) {
  await this.page.getByRole('button', { name: 'Activer le mode sombre' }).click()
})

When("j'active le mode clair", async function (this: CalorieWorld) {
  await this.page.getByRole('button', { name: 'Activer le mode clair' }).click()
})

// The theme is the `data-theme` attribute of the page: the colors of the page change with it.
async function assertTheme(world: CalorieWorld, theme: 'light' | 'dark') {
  await world.page.locator(`html[data-theme="${theme}"]`).waitFor({ state: 'attached', timeout: 3000 })
}

Then('la page est en mode sombre', async function (this: CalorieWorld) {
  await assertTheme(this, 'dark')
})

Then('la page est en mode clair', async function (this: CalorieWorld) {
  await assertTheme(this, 'light')
})

Then('le bouton de thème propose {string}', async function (this: CalorieWorld, name: string) {
  assert.equal(await themeButton(this).getAttribute('title'), name)
})
