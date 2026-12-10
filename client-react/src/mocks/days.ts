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

/** An Intake as the mock stores it. A referenced Intake has no `values`: they follow its Food (ADR 0019). */
export interface StoredIntake {
  id: number
  meal: MealName
  food: string
  quantity: number
  unit: Unit
  /** Only an off-list Intake keeps its own values. */
  values?: Values
}

/** A reference Food as the mock stores it: values per 100 g, per 100 ml or per piece. */
export interface MockFood {
  name: string
  unit: Unit
  defaultQuantity: number
  hasImage: boolean
  values: Values
}

export interface StoredDay {
  intakes: StoredIntake[]
  activity: { swimmingMinutes: number; steps: number }
  exerciseExpenditure: number
  hungerNote: string
}

export const MEALS: MealName[] = ['Breakfast', 'Lunch', 'Dinner', 'Snack']

// The foods the database starts with. « Riz complet (sec) » has no illustration here, unlike in the database, so the
// tests also see a food without one.
export const SEED_FOODS: MockFood[] = [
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

const factorOf = (unit: Unit, quantity: number) => (unit === 'piece' ? quantity : quantity / 100)

const scale = (values: Values, factor: number): Values =>
  Object.fromEntries(Object.entries(values).map(([key, value]) => [key, value * factor])) as unknown as Values

/** The values of an intake: its Food's current values scaled by the quantity, or its own values when off-list. */
function valuesOf(intake: StoredIntake, foods: MockFood[]): Values {
  const food = foods.find((candidate) => candidate.name === intake.food)
  if (food) return scale(food.values, factorOf(food.unit, intake.quantity))
  return intake.values ?? ZERO
}

/** The intakes still known to the mock: those of a deleted Food are gone with it (cascade). */
export const liveIntakes = (stored: StoredDay, foods: MockFood[]) =>
  stored.intakes.filter((intake) => intake.values !== undefined || foods.some((food) => food.name === intake.food))

/** The Day as the API returns it: every meal, with its intakes and totals. */
export function dayView(date: string, stored: StoredDay, foods: MockFood[]) {
  const intakes = liveIntakes(stored, foods).map((intake) => ({ ...intake, values: valuesOf(intake, foods) }))
  return {
    date,
    meals: MEALS.map((meal) => {
      const ofMeal = intakes.filter((intake) => intake.meal === meal)
      return {
        meal,
        total: sum(ofMeal.map((intake) => intake.values)),
        intakes: ofMeal.map(({ id, food, quantity, unit, values }) => ({ id, food, quantity, unit, values })),
      }
    }),
    total: sum(intakes.map((intake) => intake.values)),
    activity: stored.activity,
    exerciseExpenditure: stored.exerciseExpenditure,
    hungerNote: stored.hungerNote,
  }
}

/** The History rows, newest first: the recorded days only, with their totals (HistoryService). */
export function historyRows(days: Record<string, StoredDay>, foods: MockFood[]) {
  const isRecorded = (day: StoredDay) =>
    liveIntakes(day, foods).length > 0 || day.activity.swimmingMinutes > 0 || day.activity.steps > 0 || day.hungerNote !== ''
  return Object.entries(days)
    .filter(([, day]) => isRecorded(day))
    .sort(([a], [b]) => (a < b ? 1 : a > b ? -1 : 0))
    .map(([date, day]) => ({
      date,
      calories: dayView(date, day, foods).total.calories,
      expenditure: day.exerciseExpenditure,
      note: day.hungerNote,
    }))
}

/** Adds an intake the way DayService does: the food first, then the quantity. The intake points to the food. */
export function addIntake(stored: StoredDay, foods: MockFood[], meal: unknown, food: unknown, quantity: unknown): StoredDay {
  if (meal == null || food == null || quantity == null) {
    throw new MockRejection(400, "Renseignez le repas, l'aliment et la quantité.")
  }
  if (!MEALS.includes(meal as MealName)) throw new MockRejection(400, 'Choisissez un repas dans la liste.')
  const reference = foods.find((f) => f.name === food)
  if (!reference) throw new MockRejection(400, 'Choisissez un aliment dans la liste.')
  const amount = Number(quantity)
  if (!(amount > 0 && amount <= 10000)) {
    throw new MockRejection(400, 'La quantité doit être supérieure à 0 et au plus égale à 10000.')
  }

  const id = Math.max(0, ...stored.intakes.map((intake) => intake.id)) + 1
  return {
    ...stored,
    intakes: [...stored.intakes, { id, meal: meal as MealName, food: reference.name, quantity: amount, unit: reference.unit }],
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

const NUTRIENTS: (keyof Values)[] = ['calories', 'protein', 'carbs', 'fat', 'fiber']

/** Checks the values of a food the way the domain's Food does. Returns the food they make. */
function foodFrom(body: Record<string, unknown>, image: boolean): MockFood {
  const { name, unit, defaultQuantity } = body
  if (name == null || unit == null || defaultQuantity == null || NUTRIENTS.some((key) => body[key] == null)) {
    throw new MockRejection(400, "Renseignez le nom, l'unité, la quantité par défaut et les valeurs nutritionnelles.")
  }
  const trimmed = String(name).trim()
  if (trimmed === '') throw new MockRejection(400, "Le nom de l'aliment est obligatoire.")
  if (trimmed.length > 100) throw new MockRejection(400, "Le nom de l'aliment ne peut pas dépasser 100 caractères.")
  if (unit !== 'g' && unit !== 'ml' && unit !== 'piece') throw new MockRejection(400, `Unité inconnue : « ${String(unit)} ».`)
  const quantity = Number(defaultQuantity)
  if (!(quantity > 0 && quantity <= 10000)) {
    throw new MockRejection(400, 'La quantité doit être supérieure à 0 et au plus égale à 10000.')
  }
  const values = Object.fromEntries(NUTRIENTS.map((key) => [key, Number(body[key])])) as unknown as Values
  if (Object.values(values).some((value) => !(value >= 0 && value <= 10000))) {
    throw new MockRejection(400, 'Les valeurs nutritionnelles doivent être comprises entre 0 et 10000.')
  }
  return { name: trimmed, unit, defaultQuantity: quantity, hasImage: image, values }
}

/** Adds a food, refusing a name already taken. Returns the new list of foods and the food added. */
export function addFood(foods: MockFood[], body: Record<string, unknown>): { foods: MockFood[]; added: MockFood } {
  const added = foodFrom(body, false)
  if (foods.some((food) => food.name.toLowerCase() === added.name.toLowerCase())) {
    throw new MockRejection(400, 'Un aliment porte déjà ce nom.')
  }
  return { foods: [...foods, added], added }
}

/** Changes the default quantity and the values of a food, checked the way the domain's Food is. */
export function reviseFood(foods: MockFood[], name: string, body: Record<string, unknown>): { foods: MockFood[]; revised: MockFood } {
  const existing = foods.find((food) => food.name === name)
  if (!existing) throw new MockRejection(404, 'Aliment introuvable.')
  if (body.defaultQuantity == null || NUTRIENTS.some((key) => body[key] == null)) {
    throw new MockRejection(400, 'Renseignez la quantité par défaut et les valeurs nutritionnelles.')
  }
  const { defaultQuantity, values } = foodFrom({ ...body, name: existing.name, unit: existing.unit }, existing.hasImage)
  const revised = { ...existing, defaultQuantity, values }
  return { foods: foods.map((food) => (food === existing ? revised : food)), revised }
}
