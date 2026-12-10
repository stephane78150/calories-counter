import { http, HttpResponse, passthrough } from 'msw'
import {
  EMPTY_DAY,
  FOODS,
  MockRejection,
  addIntake,
  dayView,
  historyRows,
  isIsoDate,
  recordActivity,
  recordHungerNote,
  removeIntake,
  type StoredDay,
} from './days'

// The password the acceptance tests sign in with: the application's default (ADR 0004).
export const MOCK_PASSWORD = 'local-test-only'

// Stands in for the drawings of the images/ folder (ADR 0011).
const MOCK_IMAGE = '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 96 96"><circle cx="48" cy="48" r="32" fill="#efc95a"/></svg>'

// Stands in for the session cookie: kept in localStorage so it survives a page reload, as the cookie does.
const SESSION_KEY = 'mock-session'
const isSignedIn = () => localStorage.getItem(SESSION_KEY) === 'signed-in'

// Stands in for the database: the recorded days, keyed by date (yyyy-mm-dd), kept in localStorage.
const DAYS_KEY = 'mock-days'
const readDays = (): Record<string, StoredDay> => JSON.parse(localStorage.getItem(DAYS_KEY) ?? '{}')
const storedDay = (date: string): StoredDay => readDays()[date] ?? EMPTY_DAY
const saveDay = (date: string, day: StoredDay) => {
  localStorage.setItem(DAYS_KEY, JSON.stringify({ ...readDays(), [date]: day }))
}

const json = (body: object, status = 200) => HttpResponse.json(body, { status })
const rejected = (error: MockRejection) => json({ message: error.message }, error.status)
const unauthorized = () => new HttpResponse(null, { status: 401 })
const badDate = () => json({ message: 'La date doit être au format aaaa-mm-jj.' }, 400)

export const handlers = [
  http.post('/api/session', async ({ request }) => {
    const body = (await request.json()) as { password?: string }
    if (body.password !== MOCK_PASSWORD) {
      return new HttpResponse(null, { status: 401 })
    }
    localStorage.setItem(SESSION_KEY, 'signed-in')
    return new HttpResponse(null, { status: 204 })
  }),
  http.get('/api/session', () =>
    new HttpResponse(null, { status: isSignedIn() ? 204 : 401 }),
  ),
  http.delete('/api/session', () => {
    localStorage.removeItem(SESSION_KEY)
    return new HttpResponse(null, { status: 204 })
  }),
  http.get('/api/foods', () => {
    if (!isSignedIn()) return unauthorized()
    const foods = [...FOODS]
      .sort((a, b) => a.name.localeCompare(b.name, 'fr', { sensitivity: 'base' }))
      .map(({ name, unit, defaultQuantity, hasImage }) => ({ name, unit, defaultQuantity, hasImage }))
    return json(foods)
  }),
  http.get('/api/foods/:name/image', ({ params }) => {
    if (!isSignedIn()) return unauthorized()
    const food = FOODS.find((candidate) => candidate.name === String(params.name))
    if (!food?.hasImage) return new HttpResponse(null, { status: 404 })
    return new HttpResponse(MOCK_IMAGE, { headers: { 'Content-Type': 'image/svg+xml', 'Cache-Control': 'no-cache' } })
  }),
  http.get('/api/history', () => {
    if (!isSignedIn()) return unauthorized()
    return json(historyRows(readDays()))
  }),
  http.get('/api/days/:date', ({ params }) => {
    if (!isSignedIn()) return unauthorized()
    const date = String(params.date)
    if (!isIsoDate(date)) return badDate()
    return json(dayView(date, storedDay(date)))
  }),
  http.post('/api/days/:date/intakes', async ({ params, request }) => {
    if (!isSignedIn()) return unauthorized()
    const date = String(params.date)
    if (!isIsoDate(date)) return badDate()
    const body = (await request.json()) as { meal?: unknown; food?: unknown; quantity?: unknown }
    try {
      const day = addIntake(storedDay(date), body.meal, body.food, body.quantity)
      saveDay(date, day)
      return json(dayView(date, day))
    } catch (error) {
      if (error instanceof MockRejection) return rejected(error)
      throw error
    }
  }),
  http.put('/api/days/:date/activity', async ({ params, request }) => {
    if (!isSignedIn()) return unauthorized()
    const date = String(params.date)
    if (!isIsoDate(date)) return badDate()
    const body = (await request.json()) as { swimmingMinutes?: number | null; steps?: number | null }
    try {
      const day = recordActivity(storedDay(date), body.swimmingMinutes, body.steps)
      saveDay(date, day)
      return json(dayView(date, day))
    } catch (error) {
      if (error instanceof MockRejection) return rejected(error)
      throw error
    }
  }),
  http.put('/api/days/:date/hunger-note', async ({ params, request }) => {
    if (!isSignedIn()) return unauthorized()
    const date = String(params.date)
    if (!isIsoDate(date)) return badDate()
    const body = (await request.json()) as { note?: string | null }
    try {
      saveDay(date, recordHungerNote(storedDay(date), body.note))
      return new HttpResponse(null, { status: 204 })
    } catch (error) {
      if (error instanceof MockRejection) return rejected(error)
      throw error
    }
  }),
  http.delete('/api/days/:date/intakes/:id', ({ params }) => {
    if (!isSignedIn()) return unauthorized()
    const date = String(params.date)
    if (!isIsoDate(date)) return badDate()
    const day = removeIntake(storedDay(date), Number(params.id))
    saveDay(date, day)
    return json(dayView(date, day))
  }),
  // Everything else (the app's own pages and assets) goes to the Vite dev server.
  http.all('*', () => passthrough()),
]
