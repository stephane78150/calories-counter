import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { RequireSession, SessionProvider } from './session'
import { Shell } from './pages/Shell'
import { SignInPage } from './pages/SignInPage'
import { DayPage } from './pages/DayPage'
import { HistoryPage } from './pages/PlaceholderPages'

export default function App() {
  return (
    <BrowserRouter>
      <SessionProvider>
        <Routes>
          <Route path="/sign-in" element={<SignInPage />} />
          <Route element={<RequireSession />}>
            <Route element={<Shell />}>
              <Route path="/day" element={<DayPage />} />
              <Route path="/day/:date" element={<DayPage />} />
              <Route path="/history" element={<HistoryPage />} />
            </Route>
          </Route>
          <Route path="*" element={<Navigate to="/day" replace />} />
        </Routes>
      </SessionProvider>
    </BrowserRouter>
  )
}
