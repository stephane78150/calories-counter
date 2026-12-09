import { createContext, useContext } from 'react'

export type SessionState = 'checking' | 'signed-in' | 'signed-out'

export interface SessionContextValue {
  state: SessionState
  markSignedIn: () => void
  signOut: () => Promise<void>
}

export const SessionContext = createContext<SessionContextValue | undefined>(undefined)

export function useSession(): SessionContextValue {
  const session = useContext(SessionContext)
  if (!session) throw new Error('useSession must be used inside SessionProvider')
  return session
}
