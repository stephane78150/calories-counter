import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useSession } from '../useSession'

const linkClass = ({ isActive }: { isActive: boolean }) =>
  `rounded px-3 py-2 text-sm font-medium ${isActive ? 'bg-slate-800 text-white' : 'text-slate-700 hover:bg-slate-200'}`

/** The frame of every page once signed in: the navigation and the sign out button. */
export function Shell() {
  const { signOut } = useSession()
  const navigate = useNavigate()

  async function endSession() {
    await signOut()
    navigate('/connexion', { replace: true })
  }

  return (
    <div className="min-h-screen">
      <header className="flex flex-wrap items-center justify-between gap-4 border-b border-slate-200 bg-white px-6 py-3">
        <span className="font-semibold">Compteur de calories</span>
        <nav className="flex gap-2">
          <NavLink to="/journee" className={linkClass}>
            Journée
          </NavLink>
          <NavLink to="/historique" className={linkClass}>
            Historique
          </NavLink>
        </nav>
        <button
          type="button"
          onClick={endSession}
          className="rounded px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-200"
        >
          Se déconnecter
        </button>
      </header>
      <main className="mx-auto max-w-4xl p-6">
        <Outlet />
      </main>
    </div>
  )
}
