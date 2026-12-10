// Calls to the web API (ADR 0003). Requests share the session cookie set at sign in (ADR 0004).

export class UnauthorizedError extends Error {
  constructor() {
    super('Unauthorized')
  }
}

let onUnauthorized: (() => void) | undefined

/** Called whenever a request is answered 401, so the app can send the user back to sign in. */
export function setUnauthorizedHandler(handler: (() => void) | undefined) {
  onUnauthorized = handler
}

async function request(path: string, init?: RequestInit): Promise<Response> {
  const response = await fetch(path, init)
  if (response.status === 401) {
    onUnauthorized?.()
    throw new UnauthorizedError()
  }
  return response
}

/** Whether the browser holds a valid session. */
export async function isSignedIn(): Promise<boolean> {
  try {
    await request('/api/session')
    return true
  } catch (error) {
    if (error instanceof UnauthorizedError) return false
    throw error
  }
}

/** Returns true when the password is accepted. A wrong password is not an error for the app. */
export async function signIn(password: string): Promise<boolean> {
  const response = await fetch('/api/session', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ password }),
  })
  return response.ok
}

export async function signOut(): Promise<void> {
  await request('/api/session', { method: 'DELETE' })
}

// The shapes the API returns (DayView and its parts in the API). Totals are computed by the API.
export interface NutritionalTotals {
  calories: number
  protein: number
  carbs: number
  fat: number
  fiber: number
}

/** The Unit a Food is counted in: grams, milliliters, or pieces such as eggs. */
export type Unit = 'g' | 'ml' | 'piece'

export interface IntakeView {
  id: number
  food: string
  quantity: number
  unit: Unit
  values: NutritionalTotals
}

export type MealName = 'Breakfast' | 'Lunch' | 'Dinner' | 'Snack'

export interface MealView {
  meal: MealName
  total: NutritionalTotals
  intakes: IntakeView[]
}

export interface DayView {
  date: string
  meals: MealView[]
  total: NutritionalTotals
  activity: { swimmingMinutes: number; steps: number }
  exerciseExpenditure: number
  hungerNote: string
}

/** One row of History: a recorded day with its totals (HistoryRow in the API). */
export interface HistoryRow {
  date: string
  calories: number
  expenditure: number
  note: string
}

/** The recorded days, newest first. */
export async function getHistory(): Promise<HistoryRow[]> {
  const response = await request('/api/history')
  if (!response.ok) throw await refusal(response)
  return response.json()
}

/** A reference Food, with its values per 100 g, per 100 ml or per piece. */
export interface FoodView extends NutritionalTotals {
  name: string
  unit: Unit
  /** The quantity the entry starts from: 100 g, 250 ml, 1 piece... */
  defaultQuantity: number
  hasImage: boolean
}

/** The fields of a Food as the form sends them: null for a field left empty, which the API then refuses. */
export interface FoodInput {
  name: string
  unit: Unit
  defaultQuantity: number | null
  calories: number | null
  protein: number | null
  carbs: number | null
  fat: number | null
  fiber: number | null
}

/** Changes the default quantity and the values of a Food (its name and unit stay) and answers it. */
export async function editFood(name: string, input: Omit<FoodInput, 'name' | 'unit'>): Promise<FoodView> {
  const response = await request(`/api/foods/${encodeURIComponent(name)}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(input),
  })
  if (!response.ok) throw await refusal(response)
  return response.json()
}

/** Deletes a Food and, with it, its Intakes. */
export async function deleteFood(name: string): Promise<void> {
  const response = await request(`/api/foods/${encodeURIComponent(name)}`, { method: 'DELETE' })
  if (!response.ok) throw await refusal(response)
}

/** Adds a Food to the reference list and answers it. */
export async function addFood(input: FoodInput): Promise<FoodView> {
  const response = await request('/api/foods', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(input),
  })
  if (!response.ok) throw await refusal(response)
  return response.json()
}

/** The address of the illustration of a food that has one. */
export const foodImageUrl = (name: string) => `/api/foods/${encodeURIComponent(name)}/image`

/** The French text to show for a failure: the API's message, or a generic one. */
export const messageOf = (failure: unknown) => (failure instanceof Error ? failure.message : 'Une erreur est survenue.')

/** A request the API refused: its message is the French text to show (ADR 0008). */
export class ApiError extends Error {}

async function refusal(response: Response): Promise<ApiError> {
  const body = (await response.json().catch(() => null)) as { message?: unknown } | null
  return new ApiError(typeof body?.message === 'string' ? body.message : `Erreur ${response.status}.`)
}

/** The Day of a date (yyyy-mm-dd). A date with nothing recorded comes back empty. */
export async function getDay(date: string): Promise<DayView> {
  const response = await request(`/api/days/${date}`)
  if (!response.ok) throw await refusal(response)
  return response.json()
}

/** The foods a meal can take, by name. */
export async function getFoods(): Promise<FoodView[]> {
  const response = await request('/api/foods')
  if (!response.ok) throw await refusal(response)
  return response.json()
}

export interface IntakeInput {
  meal: MealName
  food: string
  /** null when the field is left empty: the API then answers that a field is missing. */
  quantity: number | null
}

/** Records an intake on a date and answers the Day with its new totals. */
export async function addIntake(date: string, input: IntakeInput): Promise<DayView> {
  const response = await request(`/api/days/${date}/intakes`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(input),
  })
  if (!response.ok) throw await refusal(response)
  return response.json()
}

/** Records the activity of a date (null for a field left empty) and answers the Day with its new expenditure. */
export async function recordActivity(
  date: string,
  activity: { swimmingMinutes: number | null; steps: number | null },
): Promise<DayView> {
  const response = await request(`/api/days/${date}/activity`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(activity),
  })
  if (!response.ok) throw await refusal(response)
  return response.json()
}

/** Records the hunger note of a date. It never changes the activity of the day. */
export async function recordHungerNote(date: string, note: string): Promise<void> {
  const response = await request(`/api/days/${date}/hunger-note`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ note }),
  })
  if (!response.ok) throw await refusal(response)
}

/** Deletes an intake of a date and answers the Day with its new totals. */
export async function deleteIntake(date: string, intakeId: number): Promise<DayView> {
  const response = await request(`/api/days/${date}/intakes/${intakeId}`, { method: 'DELETE' })
  if (!response.ok) throw await refusal(response)
  return response.json()
}
