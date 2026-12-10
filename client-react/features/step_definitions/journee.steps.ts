import { Given, Then, When, type DataTable } from '@cucumber/cucumber'
import assert from 'node:assert/strict'
import { BASE_URL, foodCard, type CalorieWorld } from '../support/world.ts'

// A recorded day, as the mock stores it (what the API keeps: the intakes, the activity and the note).
// The values are worked out by hand from the seeded foods, so the page is checked against figures that
// do not come from the code under test: 2 Œuf dur (67 kcal each) at breakfast, and 150 g of
// Riz complet (sec) (350 kcal per 100 g) at lunch. The totals are computed by the mock, as the API does.
function recordedDay() {
  return {
    intakes: [
      {
        id: 1,
        meal: 'Breakfast',
        food: 'Œuf dur',
        quantity: 2,
        unit: 'piece',
        values: { calories: 134, protein: 13.6, carbs: 0.6, fat: 8.6, fiber: 0 },
      },
      {
        id: 2,
        meal: 'Lunch',
        food: 'Riz complet (sec)',
        quantity: 150,
        unit: 'g',
        values: { calories: 525, protein: 10.5, carbs: 107.1, fat: 4.2, fiber: 7.5 },
      },
    ],
    activity: { swimmingMinutes: 60, steps: 10000 },
    exerciseExpenditure: 900,
    hungerNote: 'Fringale à 17h',
  }
}

// Stands in for the database: kept in localStorage, and only seeded once so later changes survive a reload.
async function seedDay(world: CalorieWorld, date: string, day: object) {
  await world.page.addInitScript(
    ({ date, day }) => {
      const key = 'mock-days'
      const days = JSON.parse(localStorage.getItem(key) ?? '{}')
      if (!(date in days)) {
        days[date] = day
        localStorage.setItem(key, JSON.stringify(days))
      }
    },
    { date, day },
  )
}

function todayIso(): string {
  const now = new Date()
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`
}

Given('la journée du {string} est enregistrée', async function (this: CalorieWorld, date: string) {
  await seedDay(this, date, recordedDay())
})

Given('une consommation hors liste {string} est enregistrée le {string}', async function (this: CalorieWorld, label: string, date: string) {
  const values = { calories: 250, protein: 3, carbs: 30, fat: 12, fiber: 1 }
  const intake = { id: 1, meal: 'Snack', food: label, quantity: 1, unit: 'piece', values }
  await seedDay(this, date, { intakes: [intake], activity: { swimmingMinutes: 0, steps: 0 }, exerciseExpenditure: 0, hungerNote: '' })
})

When("j'ouvre la journée du {string}", async function (this: CalorieWorld, date: string) {
  await this.page.goto(`${BASE_URL}/day/${date}`)
  await this.page.getByRole('heading', { level: 1 }).waitFor({ state: 'visible' })
})

When("j'ouvre la page Journée", async function (this: CalorieWorld) {
  await this.page.goto(`${BASE_URL}/day`)
  await this.page.getByRole('heading', { level: 1 }).waitFor({ state: 'visible' })
})

When('je choisis la date {string}', async function (this: CalorieWorld, date: string) {
  await this.page.getByLabel('Date').fill(date)
})

Then('je vois le titre {string}', async function (this: CalorieWorld, title: string) {
  await this.page.getByRole('heading', { level: 1, name: title, exact: true }).waitFor({ state: 'visible' })
})

Then('je vois le repas {string}', async function (this: CalorieWorld, heading: string) {
  await this.page.getByRole('heading', { level: 2, name: heading, exact: true }).waitFor({ state: 'visible' })
})

Then("je vois l'aliment {string} en {string} pour {string}", async function (this: CalorieWorld, food: string, quantity: string, kcal: string) {
  const card = foodCard(this, food)
  await card.waitFor({ state: 'visible' })
  const text = await card.innerText()
  assert.ok(text.includes(quantity), `« ${quantity} » missing from the card : ${text}`)
  assert.ok(text.includes(kcal), `« ${kcal} » missing from the card : ${text}`)
})

Then('je vois le total du jour {string}', async function (this: CalorieWorld, value: string) {
  await this.page.getByRole('region', { name: 'Total du jour' }).getByText(value, { exact: true }).waitFor({ state: 'visible' })
})

Then('je vois la dépense sportive {string}', async function (this: CalorieWorld, value: string) {
  await this.page.getByText(`Dépense sportive : ${value}`, { exact: true }).waitFor({ state: 'visible' })
})

Then('je vois la note de faim {string}', async function (this: CalorieWorld, note: string) {
  // The note is an editable field, so its value is what the page shows.
  const field = this.page.getByLabel('Note de faim', { exact: true })
  await field.waitFor({ state: 'visible' })
  assert.equal(await field.inputValue(), note)
})

Then('la date affichée est aujourd\'hui', async function (this: CalorieWorld) {
  const dateField = this.page.getByLabel('Date')
  await dateField.waitFor({ state: 'visible' })
  assert.equal(await dateField.inputValue(), todayIso())
})

Then('la fiche {string} montre son illustration', async function (this: CalorieWorld, food: string) {
  const image = foodCard(this, food).getByRole('img', { name: `Illustration : ${food}`, exact: true })
  await image.waitFor({ state: 'visible' })
  // The picture is really served, not only asked for.
  await this.page.waitForFunction((element) => (element as unknown as { naturalWidth: number }).naturalWidth > 0, await image.elementHandle())
})

Then('la fiche {string} montre un emplacement sans illustration', async function (this: CalorieWorld, food: string) {
  await foodCard(this, food).getByRole('img', { name: "Pas d'illustration", exact: true }).waitFor({ state: 'visible' })
})

Then('le tableau de la fiche {string} contient :', async function (this: CalorieWorld, food: string, expected: DataTable) {
  const table = foodCard(this, food).getByRole('table')
  await table.waitFor({ state: 'visible' })
  // The text as written, not as styled: the headers may be shown in capitals.
  const headers = await table.getByRole('columnheader').allTextContents()
  const values = await table.getByRole('cell').allTextContents()
  assert.deepEqual([headers, values].map((row) => row.map((text) => text.trim())), expected.raw())
})
