// Stands in for the API's day logic in the mock (ADR 0006): it answers as the API does, with the same messages.
// Only a few foods are known here, with the values of the seeded Foods (per 100 g for "g", per 100 ml for "ml", per piece for "piece").

export type Unit = 'g' | 'ml' | 'piece'
export type MealName = 'Breakfast' | 'Lunch' | 'Dinner' | 'Snack'
export interface Values {
  calories: number
  protein: number
  carbs: number
  fat: number
  fiber: number
}

export interface StoredIntake {
  id: number
  meal: MealName
  food: string
  quantity: number
  unit: Unit
  values: Values
}

export interface StoredDay {
  intakes: StoredIntake[]
  activity: { swimmingMinutes: number; steps: number }
  exerciseExpenditure: number
  hungerNote: string
}

export const MEALS: MealName[] = ['Breakfast', 'Lunch', 'Dinner', 'Snack']

// « Riz complet (sec) » has no illustration here, unlike in the database, so the tests also see a food without one.
export const FOODS: { name: string; unit: Unit; defaultQuantity: number; hasImage: boolean; values: Values }[] = [
  { name: 'Lait demi-écrémé (mug)', unit: 'ml', defaultQuantity: 250, hasImage: true, values: { calories: 48.4, protein: 3.48, carbs: 5, fat: 1.6, fiber: 0 } },
  { name: 'Œuf dur', unit: 'piece', defaultQuantity: 1, hasImage: true, values: { calories: 67, protein: 6.8, carbs: 0.3, fat: 4.3, fiber: 0 } },
  { name: 'Riz complet (sec)', unit: 'g', defaultQuantity: 100, hasImage: false, values: { calories: 350, protein: 7, carbs: 71.4, fat: 2.8, fiber: 5 } },
]

export const EMPTY_DAY: StoredDay = {
  intakes: [],
  activity: { swimmingMinutes: 0, steps: 0 },
  exerciseExpenditure: 0,
  hungerNote: '',
}

const ZERO: Values = { calories: 0, protein: 0, carbs: 0, fat: 0, fiber: 0 }

const sum = (values: Values[]): Values =>
  values.reduce(
    (total, v) => ({
      calories: total.calories + v.calories,
      protein: total.protein + v.protein,
      carbs: total.carbs + v.carbs,
      fat: total.fat + v.fat,
      fiber: total.fiber + v.fiber,
    }),
    ZERO,
  )

/** A rejected request: the status and the French message the API would send. */
export class MockRejection extends Error {
  readonly status: number

  constructor(status: number, message: string) {
    super(message)
    this.status = status
  }
}

export const isIsoDate = (date: string) => /^\d{4}-\d{2}-\d{2}$/.test(date) && !Number.isNaN(Date.parse(date))

/** The Day as the API returns it: every meal, with its intakes and totals. */
export function dayView(date: string, stored: StoredDay) {
  return {
    date,
    meals: MEALS.map((meal) => {
      const intakes = stored.intakes.filter((intake) => intake.meal === meal)
      return {
        meal,
        total: sum(intakes.map((intake) => intake.values)),
        intakes: intakes.map(({ id, food, quantity, unit, values }) => ({ id, food, quantity, unit, values })),
      }
    }),
    total: sum(stored.intakes.map((intake) => intake.values)),
    activity: stored.activity,
    exerciseExpenditure: stored.exerciseExpenditure,
    hungerNote: stored.hungerNote,
  }
}

/** The History rows, newest first: the recorded days only, with their totals (HistoryService). */
export function historyRows(days: Record<string, StoredDay>) {
  const isRecorded = (day: StoredDay) =>
    day.intakes.length > 0 || day.activity.swimmingMinutes > 0 || day.activity.steps > 0 || day.hungerNote !== ''
  return Object.entries(days)
    .filter(([, day]) => isRecorded(day))
    .sort(([a], [b]) => (a < b ? 1 : a > b ? -1 : 0))
    .map(([date, day]) => ({
      date,
      calories: dayView(date, day).total.calories,
      expenditure: day.exerciseExpenditure,
      note: day.hungerNote,
    }))
}

/** Adds an intake the way DayService does: the food first, then the quantity, then the values are copied. */
export function addIntake(stored: StoredDay, meal: unknown, food: unknown, quantity: unknown): StoredDay {
  if (meal == null || food == null || quantity == null) {
    throw new MockRejection(400, "Renseignez le repas, l'aliment et la quantité.")
  }
  if (!MEALS.includes(meal as MealName)) throw new MockRejection(400, 'Choisissez un repas dans la liste.')
  const reference = FOODS.find((f) => f.name === food)
  if (!reference) throw new MockRejection(400, 'Choisissez un aliment dans la liste.')
  const amount = Number(quantity)
  if (!(amount > 0 && amount <= 10000)) {
    throw new MockRejection(400, 'La quantité doit être supérieure à 0 et au plus égale à 10000.')
  }

  const factor = reference.unit === 'piece' ? amount : amount / 100
  const values = Object.fromEntries(Object.entries(reference.values).map(([k, v]) => [k, v * factor])) as unknown as Values
  const id = Math.max(0, ...stored.intakes.map((intake) => intake.id)) + 1
  return {
    ...stored,
    intakes: [...stored.intakes, { id, meal: meal as MealName, food: reference.name, quantity: amount, unit: reference.unit, values }],
  }
}

export const removeIntake = (stored: StoredDay, id: number): StoredDay => ({
  ...stored,
  intakes: stored.intakes.filter((intake) => intake.id !== id),
})

// The rates of exercise_rates.yaml: the expenditure of 60 minutes of swimming, and of 10,000 steps.
const SWIMMING_KCAL_PER_60_MIN = 500
const STEPS_KCAL_PER_10000 = 400

/** Records the activity: the values are checked first, then the expenditure is computed from the rates. */
export function recordActivity(stored: StoredDay, swimmingMinutes: number | null | undefined, steps: number | null | undefined): StoredDay {
  if (swimmingMinutes == null || steps == null) {
    throw new MockRejection(400, 'Renseignez les minutes de natation et le nombre de pas.')
  }
  if (!(swimmingMinutes >= 0 && swimmingMinutes <= 1440)) {
    throw new MockRejection(400, 'Les minutes de natation doivent être comprises entre 0 et 1440.')
  }
  if (!(steps >= 0 && steps <= 200000)) {
    throw new MockRejection(400, 'Le nombre de pas doit être compris entre 0 et 200000.')
  }
  return {
    ...stored,
    activity: { swimmingMinutes, steps },
    exerciseExpenditure:
      (SWIMMING_KCAL_PER_60_MIN * swimmingMinutes) / 60 + (STEPS_KCAL_PER_10000 * steps) / 10000,
  }
}

/** Records the hunger note only: the activity of the day is left as it is. */
export function recordHungerNote(stored: StoredDay, note: string | null | undefined): StoredDay {
  if (note == null) throw new MockRejection(400, 'Renseignez la note de faim.')
  if (note.length > 1000) throw new MockRejection(400, 'La note de faim ne peut pas dépasser 1000 caractères.')
  return { ...stored, hungerNote: note }
}
