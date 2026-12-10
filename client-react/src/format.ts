// Formatting of the values the API returns: the totals are computed by the API, the SPA only shows them.
// French wording and number format, as the pages have always shown them.

import type { IntakeView, MealName, NutritionalTotals, Unit } from './api'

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
/** The unit of a Food as the Foods page names it. */
export const unitLabel = (unit: Unit) => (unit === 'piece' ? 'pièce' : unit)

/** What the nutritional values of a Food are counted for: « 100 g », « 100 ml » or « 1 pièce ». */
export const valuesPer = (unit: Unit) => (unit === 'piece' ? '1 pièce' : `100 ${unit}`)

/** A number with at most two decimals, in French: « 6,8 ». */
export const decimal = (value: number) => quantityFormat.format(value)

export const grams = (value: number) => `${oneDecimal.format(value)} g`

/** « 40 g », « 250 ml », « 2 pièces ». In French, a quantity is plural from 2. */
export const quantityLabel = (intake: IntakeView) => {
  const unit = intake.unit !== 'piece' ? intake.unit : intake.quantity >= 2 ? 'pièces' : 'pièce'
  return `${quantityFormat.format(intake.quantity)} ${unit}`
}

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

/** The `count` dates (yyyy-mm-dd) ending at `last`, oldest first. */
export function lastDays(last: string, count: number): string[] {
  const [year, month, day] = last.split('-').map(Number)
  return Array.from({ length: count }, (_, index) => {
    const date = new Date(Date.UTC(year, month - 1, day - (count - 1 - index)))
    return date.toISOString().slice(0, 10)
  })
}

/** A yyyy-mm-dd date as the axis of the chart shows it: « 08/12 ». */
export function dayAndMonth(isoDate: string): string {
  const [, month, day] = isoDate.split('-')
  return `${day}/${month}`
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

/** What a day asks of each nutrient, in grams: the bar of a value shows its share of it. */
const REFERENCE_GRAMS: Record<Exclude<keyof NutritionalTotals, 'calories'>, number> = { protein: 50, carbs: 260, fat: 70, fiber: 25 }

/**
 * Every value but the calories, each with its label and its share of the daily reference (0 to 1), for a bar:
 * [["Protéines", "13,6 g", 0.27], ["Glucides", "0,6 g", 0.002], …].
 */
export const nutrientColumns = (values: NutritionalTotals): [label: string, value: string, share: number][] =>
  totalsLabels
    .filter((entry): entry is [Exclude<keyof NutritionalTotals, 'calories'>, string] => entry[0] !== 'calories')
    .map(([key, label]) => [label, grams(values[key]), Math.max(0, Math.min(1, values[key] / REFERENCE_GRAMS[key])) || 0])
