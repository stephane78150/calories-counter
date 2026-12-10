import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getHistory, type HistoryRow } from '../api'
import { dayAndMonth, kcal, lastDays, shortDate, todayIso } from '../format'
import { Alert } from '../ui/Alert'
import { Card, EmptyState, PageTitle, SectionTitle } from '../ui/Card'
import { LineChart } from '../ui/LineChart'
import { cellClass, headCellClass, numericClass, tableClass } from '../ui/Table'

const CHART_DAYS = 7

/** The last 7 days ending today as chart points: a day with nothing recorded counts as zero. */
function weekOf(rows: HistoryRow[]) {
  const days = lastDays(todayIso(), CHART_DAYS)
  const byDate = new Map(rows.map((row) => [row.date, row]))
  return {
    labels: days.map(dayAndMonth),
    calories: days.map((date) => byDate.get(date)?.calories ?? 0),
    expenditure: days.map((date) => byDate.get(date)?.expenditure ?? 0),
  }
}

/** « Historique »: a chart of the last 7 days, then the recorded days, newest first. Each date opens its Day. */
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
      <PageTitle>Historique</PageTitle>

      {result?.error && <Alert>{result.error}</Alert>}

      {!result && <p className="font-medium text-stone-600">Chargement…</p>}

      {result?.rows && <WeekChart rows={result.rows} />}

      {result?.rows?.length === 0 && <EmptyState>Aucune journée enregistrée.</EmptyState>}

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
                <tr key={row.date} className="transition-colors hover:bg-lime-50/60">
                  <td className={cellClass}>
                    <Link
                      to={`/day/${row.date}`}
                      className="font-bold text-lime-800 underline decoration-lime-300 decoration-2 underline-offset-4 hover:decoration-lime-600"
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

function WeekChart({ rows }: { rows: HistoryRow[] }) {
  const week = weekOf(rows)
  return (
    <Card aria-label="Courbe des 7 derniers jours">
      <SectionTitle>7 derniers jours</SectionTitle>
      <LineChart
        title="Calories absorbées et dépense sportive des 7 derniers jours"
        labels={week.labels}
        series={[
          {
            name: 'Calories absorbées',
            values: week.calories,
            lineClass: 'stroke-orange-600',
            pointClass: 'fill-orange-600',
            swatchClass: 'bg-orange-600',
            format: kcal,
          },
          {
            name: 'Dépense sportive',
            values: week.expenditure,
            lineClass: 'stroke-lime-700',
            pointClass: 'fill-lime-700',
            swatchClass: 'bg-lime-700',
            dashed: true,
            format: kcal,
          },
        ]}
      />
    </Card>
  )
}
