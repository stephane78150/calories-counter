import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getHistory, type HistoryRow } from '../api'
import { kcal, shortDate } from '../format'

/** « Historique »: the recorded days, newest first. Each date opens its Day. */
export function HistoryPage() {
  const [result, setResult] = useState<{ rows?: HistoryRow[]; error?: string } | null>(null)

  useEffect(() => {
    let current = true
    getHistory()
      .then((rows) => {
        if (current) setResult({ rows })
      })
      .catch((failure: unknown) => {
        if (current) {
          setResult({ error: failure instanceof Error ? failure.message : 'Une erreur est survenue.' })
        }
      })
    return () => {
      current = false
    }
  }, [])

  return (
    <div className="flex flex-col gap-6">
      <h1 className="text-xl font-semibold">Historique</h1>

      {result?.error && (
        <p role="alert" className="text-sm text-red-600">
          {result.error}
        </p>
      )}

      {!result && <p className="text-slate-500">Chargement…</p>}

      {result?.rows?.length === 0 && <p>Aucune journée enregistrée.</p>}

      {result?.rows && result.rows.length > 0 && (
        <table className="w-full text-sm">
          <thead>
            <tr className="text-left text-slate-600">
              <th className="py-2 font-medium">Date</th>
              <th className="py-2 text-right font-medium">Calories absorbées</th>
              <th className="py-2 text-right font-medium">Dépense sportive</th>
              <th className="py-2 font-medium">Note de faim</th>
            </tr>
          </thead>
          <tbody>
            {result.rows.map((row) => (
              <tr key={row.date} className="border-t border-slate-200">
                <td className="py-2">
                  <Link to={`/day/${row.date}`} className="underline hover:text-slate-600">
                    {shortDate(row.date)}
                  </Link>
                </td>
                <td className="py-2 text-right tabular-nums">{kcal(row.calories)}</td>
                <td className="py-2 text-right tabular-nums">{kcal(row.expenditure)}</td>
                <td className="whitespace-pre-line py-2">{row.note}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  )
}
