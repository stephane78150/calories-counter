import { Given, Then, When } from '@cucumber/cucumber'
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

// The page reads today from the browser clock: it is fixed, so the 7 days of the chart are known.
Given('nous sommes le {string}', async function (this: CalorieWorld, date: string) {
  await this.page.clock.setFixedTime(new Date(`${date}T12:00:00`))
})

const points = (world: CalorieWorld, series: string) =>
  world.page.getByRole('img', { name: new RegExp(`^${series}, `) })

Then('la courbe {string} a 7 points, du {string} au {string}', async function (this: CalorieWorld, series: string, first: string, last: string) {
  const found = points(this, series)
  await found.first().waitFor({ state: 'visible' })
  const names = await found.evaluateAll((nodes) => nodes.map((node) => node.getAttribute('aria-label') ?? ''))
  assert.equal(names.length, 7)
  assert.ok(names[0].startsWith(`${series}, ${first} :`), names[0])
  assert.ok(names[6].startsWith(`${series}, ${last} :`), names[6])
})

Then('la courbe {string} vaut {string} le {string}', async function (this: CalorieWorld, series: string, value: string, date: string) {
  await this.page.getByRole('img', { name: `${series}, ${date} : ${value}`, exact: true }).waitFor({ state: 'visible' })
})

Then('la légende de la courbe nomme {string} et {string}', async function (this: CalorieWorld, first: string, second: string) {
  const legend = this.page.getByRole('listitem').filter({ hasText: first })
  await legend.waitFor({ state: 'visible' })
  await this.page.getByRole('listitem').filter({ hasText: second }).waitFor({ state: 'visible' })
})
