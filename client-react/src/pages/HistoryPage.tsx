import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getHistory, type HistoryRow } from '../api'
import { kcal, shortDate } from '../format'
import { Alert } from '../ui/Alert'
import { Card } from '../ui/Card'
import { cellClass, headCellClass, numericClass, tableClass } from '../ui/Table'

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
      <h1 className="text-2xl font-semibold tracking-tight">Historique</h1>

      {result?.error && <Alert>{result.error}</Alert>}

      {!result && <p className="text-stone-600">Chargement…</p>}

      {result?.rows?.length === 0 && <Card>Aucune journée enregistrée.</Card>}

      {result?.rows && result.rows.length > 0 && (
        <Card flush className="overflow-x-auto">
          <table className={tableClass}>
            <thead>
              <tr>
                <th className={headCellClass}>Date</th>
                <th className={`${headCellClass} text-right`}>Calories absorbées</th>
                <th className={`${headCellClass} text-right`}>Dépense sportive</th>
                <th className={headCellClass}>Note de faim</th>
              </tr>
            </thead>
            <tbody>
              {result.rows.map((row) => (
                <tr key={row.date} className="transition-colors hover:bg-emerald-50/60">
                  <td className={cellClass}>
                    <Link
                      to={`/day/${row.date}`}
                      className="font-medium text-emerald-800 underline decoration-emerald-200 underline-offset-4 hover:decoration-emerald-600"
                    >
                      {shortDate(row.date)}
                    </Link>
                  </td>
                  <td className={`${cellClass} ${numericClass}`}>{kcal(row.calories)}</td>
                  <td className={`${cellClass} ${numericClass}`}>{kcal(row.expenditure)}</td>
                  <td className={`${cellClass} whitespace-pre-line text-stone-700`}>{row.note}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </Card>
      )}
    </div>
  )
}
