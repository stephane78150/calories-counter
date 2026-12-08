import { http, HttpResponse, passthrough } from 'msw'

// The password the acceptance tests sign in with: the application's default (ADR 0004).
export const MOCK_PASSWORD = 'local-test-only'

// Stands in for the session cookie: kept in localStorage so it survives a page reload, as the cookie does.
const SESSION_KEY = 'mock-session'

const isSignedIn = () => localStorage.getItem(SESSION_KEY) === 'signed-in'

// Stands in for the database: the recorded days, keyed by date (yyyy-mm-dd), kept in localStorage.
const DAYS_KEY = 'mock-days'

const readDays = (): Record<string, unknown> => JSON.parse(localStorage.getItem(DAYS_KEY) ?? '{}')

const ZERO = { calories: 0, protein: 0, carbs: 0, fat: 0, fiber: 0 }

// What the API answers for a date with nothing recorded: every meal, with no intakes.
const emptyDay = (date: string) => ({
  date,
  meals: ['Breakfast', 'Lunch', 'Dinner', 'Snack'].map((meal) => ({ meal, total: ZERO, intakes: [] })),
  total: ZERO,
  activity: { swimmingMinutes: 0, steps: 0 },
  exerciseExpenditure: 0,
  hungerNote: '',
})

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
  http.get('/api/days/:date', ({ params }) => {
    if (!isSignedIn()) return new HttpResponse(null, { status: 401 })
    const date = String(params.date)
    if (!/^\d{4}-\d{2}-\d{2}$/.test(date)) return new HttpResponse(null, { status: 400 })
    return HttpResponse.json(readDays()[date] ?? emptyDay(date))
  }),
  // Everything else (the app's own pages and assets) goes to the Vite dev server.
  http.all('*', () => passthrough()),
]
