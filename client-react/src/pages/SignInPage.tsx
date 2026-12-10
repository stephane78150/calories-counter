import { useState, type FormEvent } from 'react'
import { Navigate, useNavigate } from 'react-router-dom'
import { signIn } from '../api'
import { useSession } from '../useSession'
import { Alert } from '../ui/Alert'
import { Button } from '../ui/Button'
import { Card } from '../ui/Card'
import { Field, controlClass } from '../ui/Field'

export function SignInPage() {
  const { state, markSignedIn } = useSession()
  const navigate = useNavigate()
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  if (state === 'signed-in') return <Navigate to="/day" replace />

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSubmitting(true)
    const accepted = await signIn(password)
    setSubmitting(false)
    if (accepted) {
      markSignedIn()
      navigate('/day', { replace: true })
      return
    }
    setError('Mot de passe incorrect.')
  }

  return (
    <main className="mx-auto flex min-h-screen max-w-sm flex-col justify-center gap-6 px-6">
      <div className="flex flex-col items-center gap-3 text-center">
        <span aria-hidden="true" className="grid size-14 -rotate-6 place-items-center rounded-2xl bg-lime-400 text-black shadow-lg shadow-lime-950/20">
          <svg viewBox="0 0 24 24" className="size-6" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
            <path d="M12 21c-4.4 0-7-3.1-7-7 0-4.6 3.9-9.6 7-11 3.1 1.4 7 6.4 7 11 0 3.9-2.6 7-7 7Z" />
            <path d="M12 10v6" />
          </svg>
        </span>
        <h1 className="text-3xl font-black uppercase italic tracking-tight text-stone-900">Compteur de calories</h1>
      </div>
      <Card>
        <form onSubmit={submit} className="flex flex-col gap-4">
          <Field label="Mot de passe">
            <input
              type="password"
              name="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              className={controlClass}
              autoComplete="current-password"
              required
            />
          </Field>
          {error && <Alert>{error}</Alert>}
          <Button type="submit" disabled={submitting} className="w-full">
            Se connecter
          </Button>
        </form>
      </Card>
    </main>
  )
}
