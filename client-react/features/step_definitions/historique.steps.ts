import { Then, When } from '@cucumber/cucumber'
import assert from 'node:assert/strict'
import { BASE_URL, type CalorieWorld } from '../support/world.ts'

When("j'ouvre l'historique", async function (this: CalorieWorld) {
  await this.page.goto(`${BASE_URL}/history`)
  await this.page.getByRole('heading', { level: 1, name: 'Historique', exact: true }).waitFor({ state: 'visible' })
})

When("j'ouvre la journée {string}", async function (this: CalorieWorld, shortDate: string) {
  await this.page.getByRole('link', { name: shortDate, exact: true }).click()
})

Then('je vois {string}', async function (this: CalorieWorld, text: string) {
  await this.page.getByText(text, { exact: true }).waitFor({ state: 'visible' })
})

Then("je vois les lignes de l'historique dans l'ordre {string} puis {string}", async function (this: CalorieWorld, first: string, second: string) {
  const rows = this.page.getByRole('row')
  await rows.nth(2).waitFor({ state: 'visible' })
  const texts = await rows.allInnerTexts()
  assert.ok(texts[1].includes(first), `première ligne : ${texts[1]}`)
  assert.ok(texts[2].includes(second), `deuxième ligne : ${texts[2]}`)
})

Then(
  'la journée {string} a {string} absorbées, {string} de dépense sportive et la note {string}',
  async function (this: CalorieWorld, shortDate: string, calories: string, expenditure: string, note: string) {
    const row = this.page.getByRole('row').filter({ hasText: shortDate })
    await row.waitFor({ state: 'visible' })
    const text = await row.innerText()
    assert.ok(text.includes(calories), `« ${calories} » absent de la ligne : ${text}`)
    assert.ok(text.includes(expenditure), `« ${expenditure} » absent de la ligne : ${text}`)
    assert.ok(text.includes(note), `« ${note} » absent de la ligne : ${text}`)
  },
)
