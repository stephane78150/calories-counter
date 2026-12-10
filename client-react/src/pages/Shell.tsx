import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useSession } from '../useSession'
import { useTheme } from '../theme'
import { Button } from '../ui/Button'
import { ThemeToggle } from '../ui/ThemeToggle'

const linkClass = ({ isActive }: { isActive: boolean }) =>
  `rounded-lg px-3 py-2 text-sm font-medium transition-colors duration-150 ${
    isActive ? 'bg-emerald-700 text-white shadow-sm' : 'text-stone-700 hover:bg-emerald-50 hover:text-emerald-800'
  }`

/** The frame of every page once signed in: the brand, the navigation and the sign out button. */
export function Shell() {
  const { signOut } = useSession()
  const navigate = useNavigate()
  const { theme, toggleTheme } = useTheme()

  async function endSession() {
    await signOut()
    navigate('/sign-in', { replace: true })
  }

  return (
    <div className="min-h-screen">
      <header className="sticky top-0 z-10 border-b border-stone-200 bg-stone-50/90 backdrop-blur">
        <div className="mx-auto flex max-w-4xl flex-wrap items-center justify-between gap-4 px-6 py-3">
          <div className="flex items-center gap-2.5">
            <span aria-hidden="true" className="grid size-8 place-items-center rounded-lg bg-emerald-100 text-emerald-800">
              <svg viewBox="0 0 24 24" className="size-5" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                <path d="M12 21c-4.4 0-7-3.1-7-7 0-4.6 3.9-9.6 7-11 3.1 1.4 7 6.4 7 11 0 3.9-2.6 7-7 7Z" />
                <path d="M12 10v6" />
              </svg>
            </span>
            <span className="font-semibold tracking-tight text-stone-900">Compteur de calories</span>
          </div>
          <nav className="flex gap-1.5">
            <NavLink to="/day" className={linkClass}>
              Journée
            </NavLink>
            <NavLink to="/history" className={linkClass}>
              Historique
            </NavLink>
            <NavLink to="/foods" className={linkClass}>
              Aliments
            </NavLink>
          </nav>
          <div className="flex items-center gap-1">
            <ThemeToggle theme={theme} onToggle={toggleTheme} />
            <Button variant="ghost" onClick={endSession}>
              Se déconnecter
            </Button>
          </div>
        </div>
      </header>
      <main className="mx-auto max-w-4xl px-6 py-8">
        <Outlet />
      </main>
    </div>
  )
}
