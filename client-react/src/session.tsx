import { useEffect, useState, type ReactNode } from 'react'
import { Navigate, Outlet } from 'react-router-dom'
import { isSignedIn, setUnauthorizedHandler, signOut as endSession, UnauthorizedError } from './api'
import { SessionContext, useSession, type SessionContextValue, type SessionState } from './useSession'

/** Keeps track of whether the user is signed in, and checks it again on every page load. */
export function SessionProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<SessionState>('checking')

  useEffect(() => {
    setUnauthorizedHandler(() => setState('signed-out'))
    isSignedIn().then((signedIn) => setState(signedIn ? 'signed-in' : 'signed-out'))
    return () => setUnauthorizedHandler(undefined)
  }, [])

  const value: SessionContextValue = {
    state,
    markSignedIn: () => setState('signed-in'),
    signOut: async () => {
      try {
        await endSession()
      } catch (error) {
        // An expired session is already signed out: the 401 handler has run.
        if (!(error instanceof UnauthorizedError)) throw error
      }
      setState('signed-out')
    },
  }

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>
}

/** Shows the child routes to a signed-in user, and the sign-in page to anyone else. */
export function RequireSession() {
  const { state } = useSession()
  if (state === 'checking') return <p className="p-6 text-stone-600">Chargement…</p>
  if (state === 'signed-out') return <Navigate to="/sign-in" replace />
  return <Outlet />
}
