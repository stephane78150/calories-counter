import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { RequireSession, SessionProvider } from './session'
import { Shell } from './pages/Shell'
import { SignInPage } from './pages/SignInPage'
import { HistoriquePage, JourneePage } from './pages/PlaceholderPages'

export default function App() {
  return (
    <BrowserRouter>
      <SessionProvider>
        <Routes>
          <Route path="/connexion" element={<SignInPage />} />
          <Route element={<RequireSession />}>
            <Route element={<Shell />}>
              <Route path="/journee" element={<JourneePage />} />
              <Route path="/historique" element={<HistoriquePage />} />
            </Route>
          </Route>
          <Route path="*" element={<Navigate to="/journee" replace />} />
        </Routes>
      </SessionProvider>
    </BrowserRouter>
  )
}
