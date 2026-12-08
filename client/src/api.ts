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
