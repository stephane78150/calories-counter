import { Given, Then, When } from '@cucumber/cucumber'
import assert from 'node:assert/strict'
import { BASE_URL, type CalorieWorld } from '../support/world.ts'

const passwordField = (world: CalorieWorld) => world.page.getByLabel('Mot de passe')

async function signInWith(world: CalorieWorld, password: string) {
  await world.page.goto(`${BASE_URL}/connexion`)
  await passwordField(world).fill(password)
  await world.page.getByRole('button', { name: 'Se connecter' }).click()
}

Given('I open the sign-in page', async function (this: CalorieWorld) {
  await this.page.goto(`${BASE_URL}/connexion`)
  await passwordField(this).waitFor({ state: 'visible' })
})

Given('I am signed in', async function (this: CalorieWorld) {
  await signInWith(this, 'local-test-only')
  await this.page.getByRole('link', { name: 'Journée' }).waitFor({ state: 'visible' })
})

Given('I am not signed in', async function (this: CalorieWorld) {
  await this.page.goto(`${BASE_URL}/connexion`)
  await passwordField(this).waitFor({ state: 'visible' })
})

When('I open the application', async function (this: CalorieWorld) {
  await this.page.goto(BASE_URL)
})

When('I enter the password {string}', async function (this: CalorieWorld, password: string) {
  await passwordField(this).fill(password)
})

When('I sign in', async function (this: CalorieWorld) {
  await this.page.getByRole('button', { name: 'Se connecter' }).click()
})

When('I sign out', async function (this: CalorieWorld) {
  await this.page.getByRole('button', { name: 'Se déconnecter' }).click()
})

When('I reload the page', async function (this: CalorieWorld) {
  await this.page.reload()
})

When('my session expires', async function (this: CalorieWorld) {
  // Signs out on the mock API only, as an expired cookie would: the app still shows the page.
  await this.page.evaluate(() => fetch('/api/session', { method: 'DELETE' }))
})

Then('I see the navigation links {string} and {string}', async function (this: CalorieWorld, first: string, second: string) {
  await this.page.getByRole('link', { name: first }).waitFor({ state: 'visible' })
  await this.page.getByRole('link', { name: second }).waitFor({ state: 'visible' })
})

Then('I see the error {string}', async function (this: CalorieWorld, message: string) {
  const alert = this.page.getByRole('alert')
  await alert.waitFor({ state: 'visible' })
  assert.equal(await alert.textContent(), message)
})

Then('I am on the sign-in page', async function (this: CalorieWorld) {
  await passwordField(this).waitFor({ state: 'visible' })
  assert.match(this.page.url(), /\/connexion$/)
})
