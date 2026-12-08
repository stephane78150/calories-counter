import { Given, Then, When } from '@cucumber/cucumber'
import assert from 'node:assert/strict'
import { BASE_URL, type CalorieWorld } from '../support/world.ts'

// A recorded day, as the API returns it. The values are worked out by hand from foods.yaml,
// so the page is checked against figures that do not come from the code under test:
// 2 Œuf dur (67 kcal each) at breakfast; 150 g of Riz complet (sec) (350 kcal per 100 g) at lunch.
const zero = { calories: 0, protein: 0, carbs: 0, fat: 0, fiber: 0 }

function recordedDay(date: string) {
  return {
    date,
    meals: [
      {
        meal: 'Breakfast',
        total: { calories: 134, protein: 13.6, carbs: 0.6, fat: 8.6, fiber: 0 },
        intakes: [{ id: 1, food: 'Œuf dur', quantity: 2, unit: 'piece', values: { calories: 134, protein: 13.6, carbs: 0.6, fat: 8.6, fiber: 0 } }],
      },
      {
        meal: 'Lunch',
        total: { calories: 525, protein: 10.5, carbs: 107.1, fat: 4.2, fiber: 7.5 },
        intakes: [{ id: 2, food: 'Riz complet (sec)', quantity: 150, unit: 'g', values: { calories: 525, protein: 10.5, carbs: 107.1, fat: 4.2, fiber: 7.5 } }],
      },
      { meal: 'Dinner', total: zero, intakes: [] },
      { meal: 'Snack', total: zero, intakes: [] },
    ],
    total: { calories: 659, protein: 24.1, carbs: 107.7, fat: 12.8, fiber: 7.5 },
    activity: { swimmingMinutes: 60, steps: 10000 },
    exerciseExpenditure: 900,
    hungerNote: 'Fringale à 17h',
  }
}

function todayIso(): string {
  const now = new Date()
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`
}

Given('la journée du {string} est enregistrée', async function (this: CalorieWorld, date: string) {
  // Stands in for the database: kept in localStorage, and only seeded once so later changes survive a reload.
  await this.page.addInitScript(
    ({ date, day }) => {
      const key = 'mock-days'
      const days = JSON.parse(localStorage.getItem(key) ?? '{}')
      if (!(date in days)) {
        days[date] = day
        localStorage.setItem(key, JSON.stringify(days))
      }
    },
    { date, day: recordedDay(date) },
  )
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
  const row = this.page.getByRole('row').filter({ hasText: food })
  await row.waitFor({ state: 'visible' })
  const text = await row.innerText()
  assert.ok(text.includes(quantity), `« ${quantity} » absent de la ligne : ${text}`)
  assert.ok(text.includes(kcal), `« ${kcal} » absent de la ligne : ${text}`)
})

Then('je vois le total du jour {string}', async function (this: CalorieWorld, value: string) {
  await this.page.getByRole('region', { name: 'Total du jour' }).getByText(value, { exact: true }).waitFor({ state: 'visible' })
})

Then('je vois la dépense sportive {string}', async function (this: CalorieWorld, value: string) {
  await this.page.getByText(`Dépense sportive : ${value}`, { exact: true }).waitFor({ state: 'visible' })
})

Then('je vois la note de faim {string}', async function (this: CalorieWorld, note: string) {
  await this.page.getByText(note, { exact: true }).waitFor({ state: 'visible' })
})

Then('la date affichée est aujourd\'hui', async function (this: CalorieWorld) {
  const dateField = this.page.getByLabel('Date')
  await dateField.waitFor({ state: 'visible' })
  assert.equal(await dateField.inputValue(), todayIso())
})
