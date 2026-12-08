// Formatting of the values the API returns: the totals are computed by the API, the SPA only shows them.
// French wording and number format, as the pages have always shown them.

import type { IntakeView, MealName, NutritionalTotals } from './api'

export const MEAL_LABELS: Record<MealName, string> = {
  Breakfast: 'Petit-déjeuner',
  Lunch: 'Déjeuner',
  Dinner: 'Dîner',
  Snack: 'Collation',
}

const integer = new Intl.NumberFormat('fr-FR', { maximumFractionDigits: 0 })
const oneDecimal = new Intl.NumberFormat('fr-FR', { minimumFractionDigits: 1, maximumFractionDigits: 1 })
const quantityFormat = new Intl.NumberFormat('fr-FR', { maximumFractionDigits: 2 })

export const kcal = (value: number) => `${integer.format(value)} kcal`
export const number = (value: number) => integer.format(value)
export const grams = (value: number) => `${oneDecimal.format(value)} g`

export const quantityLabel = (intake: IntakeView) =>
  intake.unit === 'g'
    ? `${quantityFormat.format(intake.quantity)} g`
    : `${quantityFormat.format(intake.quantity)} pièce(s)`

/** A yyyy-mm-dd date written out in French, such as « mardi 8 décembre 2026 ». */
export function longDate(isoDate: string): string {
  const [year, month, day] = isoDate.split('-').map(Number)
  return new Date(Date.UTC(year, month - 1, day)).toLocaleDateString('fr-FR', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
    year: 'numeric',
    timeZone: 'UTC',
  })
}

/** A yyyy-mm-dd date as History shows it: « mar. 08/12/2026 ». */
export function shortDate(isoDate: string): string {
  const [year, month, day] = isoDate.split('-').map(Number)
  const weekday = new Date(Date.UTC(year, month - 1, day)).toLocaleDateString('fr-FR', { weekday: 'short', timeZone: 'UTC' })
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${weekday} ${pad(day)}/${pad(month)}/${year}`
}

/** Today's date on this computer, as yyyy-mm-dd. */
export function todayIso(): string {
  const now = new Date()
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`
}

export const totalsLabels: [keyof NutritionalTotals, string][] = [
  ['calories', 'Calories'],
  ['protein', 'Protéines'],
  ['carbs', 'Glucides'],
  ['fat', 'Lipides'],
  ['fiber', 'Fibres'],
]
