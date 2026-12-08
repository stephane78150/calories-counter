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

export interface IntakeView {
  id: number
  food: string
  quantity: number
  unit: 'g' | 'piece'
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

/** The Day of a date (yyyy-mm-dd). A date with nothing recorded comes back empty. */
export async function getDay(date: string): Promise<DayView> {
  const response = await request(`/api/days/${date}`)
  if (!response.ok) throw new Error(`La journée n'a pas pu être chargée (${response.status}).`)
  return response.json()
}
