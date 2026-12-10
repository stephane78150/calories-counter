import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useSession } from '../useSession'
import { useTheme } from '../theme'
import { Button, IconButton } from '../ui/Button'

const iconProps = {
  'aria-hidden': true,
  viewBox: '0 0 24 24',
  fill: 'none',
  stroke: 'currentColor',
  strokeWidth: 1.75,
  strokeLinecap: 'round',
  strokeLinejoin: 'round',
  className: 'size-5',
} as const

function MoonIcon() {
  return (
    <svg {...iconProps}>
      <path d="M20 14.5A8 8 0 0 1 9.5 4a8 8 0 1 0 10.5 10.5z" />
    </svg>
  )
}

function SunIcon() {
  return (
    <svg {...iconProps}>
      <circle cx="12" cy="12" r="4" />
      <path d="M12 3v2M12 19v2M3 12h2M19 12h2M5.6 5.6l1.4 1.4M17 17l1.4 1.4M5.6 18.4L7 17M17 7l1.4-1.4" />
    </svg>
  )
}

const linkClass = ({ isActive }: { isActive: boolean }) =>
  `rounded-control px-3 py-2 text-sm font-medium transition-colors duration-150 ${
    isActive ? 'bg-brand-600 text-white shadow-sm' : 'text-ink-soft hover:bg-brand-50 hover:text-brand-800'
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
      <header className="sticky top-0 z-10 border-b border-line bg-surface/90 backdrop-blur">
        <div className="mx-auto flex max-w-4xl flex-wrap items-center justify-between gap-4 px-6 py-3">
          <div className="flex items-center gap-2.5">
            <span aria-hidden="true" className="grid size-8 place-items-center rounded-control bg-brand-100 text-brand-700">
              <svg viewBox="0 0 24 24" className="size-5" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                <path d="M12 21c-4.4 0-7-3.1-7-7 0-4.6 3.9-9.6 7-11 3.1 1.4 7 6.4 7 11 0 3.9-2.6 7-7 7Z" />
                <path d="M12 10v6" />
              </svg>
            </span>
            <span className="font-semibold tracking-tight text-ink">Compteur de calories</span>
          </div>
          <nav className="flex gap-1.5">
            <NavLink to="/day" className={linkClass}>
              Journée
            </NavLink>
            <NavLink to="/history" className={linkClass}>
              Historique
            </NavLink>
          </nav>
          <div className="flex items-center gap-1">
            <IconButton label={theme === 'dark' ? 'Activer le mode clair' : 'Activer le mode sombre'} onClick={toggleTheme}>
              {theme === 'dark' ? <SunIcon /> : <MoonIcon />}
            </IconButton>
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
