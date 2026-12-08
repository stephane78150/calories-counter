import { http, HttpResponse, passthrough } from 'msw'

// The password the acceptance tests sign in with: the application's default (ADR 0004).
export const MOCK_PASSWORD = 'local-test-only'

// Stands in for the session cookie: kept in localStorage so it survives a page reload, as the cookie does.
const SESSION_KEY = 'mock-session'

const isSignedIn = () => localStorage.getItem(SESSION_KEY) === 'signed-in'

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
  // Everything else (the app's own pages and assets) goes to the Vite dev server.
  http.all('*', () => passthrough()),
]
