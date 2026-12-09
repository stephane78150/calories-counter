import { Given, Then, When } from '@cucumber/cucumber'
import assert from 'node:assert/strict'
import { BASE_URL, type CalorieWorld } from '../support/world.ts'

const passwordField = (world: CalorieWorld) => world.page.getByLabel('Mot de passe')

async function signInWith(world: CalorieWorld, password: string) {
  await world.page.goto(`${BASE_URL}/sign-in`)
  await passwordField(world).fill(password)
  await world.page.getByRole('button', { name: 'Se connecter' }).click()
}

Given("j'ouvre la page de connexion", async function (this: CalorieWorld) {
  await this.page.goto(`${BASE_URL}/sign-in`)
  await passwordField(this).waitFor({ state: 'visible' })
})

Given('je suis connecté', async function (this: CalorieWorld) {
  await signInWith(this, 'local-test-only')
  await this.page.getByRole('link', { name: 'Journée' }).waitFor({ state: 'visible' })
})

Given('je ne suis pas connecté', async function (this: CalorieWorld) {
  await this.page.goto(`${BASE_URL}/sign-in`)
  await passwordField(this).waitFor({ state: 'visible' })
})

When("j'ouvre l'application", async function (this: CalorieWorld) {
  await this.page.goto(BASE_URL)
})

When('je saisis le mot de passe {string}', async function (this: CalorieWorld, password: string) {
  await passwordField(this).fill(password)
})

When('je me connecte', async function (this: CalorieWorld) {
  await this.page.getByRole('button', { name: 'Se connecter' }).click()
})

When('je me déconnecte', async function (this: CalorieWorld) {
  await this.page.getByRole('button', { name: 'Se déconnecter' }).click()
})

When('je recharge la page', async function (this: CalorieWorld) {
  await this.page.reload()
})

When('ma session expire', async function (this: CalorieWorld) {
  // Signs out on the mock API only, as an expired cookie would: the app still shows the page.
  await this.page.evaluate(() => fetch('/api/session', { method: 'DELETE' }))
})

Then('je vois les liens de navigation {string} et {string}', async function (this: CalorieWorld, first: string, second: string) {
  await this.page.getByRole('link', { name: first }).waitFor({ state: 'visible' })
  await this.page.getByRole('link', { name: second }).waitFor({ state: 'visible' })
})

Then("je vois l'erreur {string}", async function (this: CalorieWorld, message: string) {
  const alert = this.page.getByRole('alert')
  await alert.waitFor({ state: 'visible' })
  assert.equal(await alert.textContent(), message)
})

Then('je suis sur la page de connexion', async function (this: CalorieWorld) {
  await passwordField(this).waitFor({ state: 'visible' })
  assert.match(this.page.url(), /\/sign-in$/)
})
