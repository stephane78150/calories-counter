import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { getDay, type DayView, type MealName } from '../api'
import { grams, kcal, longDate, number, quantityLabel, todayIso, totalsLabels } from '../format'

const MEAL_LABELS: Record<MealName, string> = {
  Breakfast: 'Petit-déjeuner',
  Lunch: 'Déjeuner',
  Dinner: 'Dîner',
  Snack: 'Collation',
}

/** « Journée »: the Day of a date, read-only for now. Without a date in the address, it shows today. */
export function DayPage() {
  const params = useParams()
  const navigate = useNavigate()
  const date = params.date ?? todayIso()
  // The result is kept with its date: a Day of another date is never shown while the new one loads.
  const [result, setResult] = useState<{ date: string; day?: DayView; error?: string } | null>(null)

  useEffect(() => {
    let current = true
    getDay(date)
      .then((day) => {
        if (current) setResult({ date, day })
      })
      .catch((failure: unknown) => {
        if (current) {
          setResult({ date, error: failure instanceof Error ? failure.message : 'La journée n\'a pas pu être chargée.' })
        }
      })
    return () => {
      current = false
    }
  }, [date])

  const current = result?.date === date ? result : null
  const day = current?.day ?? null
  const error = current?.error ?? null

  return (
    <div className="flex flex-col gap-8">
      <div className="flex flex-wrap items-end justify-between gap-4">
        <h1 className="text-xl font-semibold capitalize">{longDate(date)}</h1>
        <label className="flex flex-col gap-1 text-sm font-medium">
          Date
          <input
            type="date"
            value={date}
            onChange={(event) => {
              if (event.target.value) navigate(`/day/${event.target.value}`)
            }}
            className="rounded border border-slate-300 px-3 py-2 font-normal focus:border-slate-500 focus:outline-none"
          />
        </label>
      </div>

      {error && (
        <p role="alert" className="text-sm text-red-600">
          {error}
        </p>
      )}

      {!error && !day && <p className="text-slate-500">Chargement…</p>}

      {day && (
        <>
          {day.meals.map((meal) => (
            <section key={meal.meal} aria-label={MEAL_LABELS[meal.meal]} className="flex flex-col gap-2">
              <h2 className="text-lg font-semibold">{`${MEAL_LABELS[meal.meal]} — ${kcal(meal.total.calories)}`}</h2>
              {meal.intakes.length > 0 && (
                <table className="w-full text-sm">
                  <tbody>
                    {meal.intakes.map((intake) => (
                      <tr key={intake.id} className="border-t border-slate-200">
                        <td className="py-2">{intake.food}</td>
                        <td className="py-2 text-right tabular-nums">{quantityLabel(intake)}</td>
                        <td className="py-2 text-right tabular-nums">{kcal(intake.values.calories)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </section>
          ))}

          <section aria-label="Total du jour" className="flex flex-col gap-2">
            <h2 className="text-lg font-semibold">Total du jour</h2>
            <table className="w-full text-sm">
              <thead>
                <tr className="text-left text-slate-600">
                  {totalsLabels.map(([key, label]) => (
                    <th key={key} className="py-2 font-medium">
                      {label}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                <tr className="tabular-nums">
                  <td className="py-2">{kcal(day.total.calories)}</td>
                  <td className="py-2">{grams(day.total.protein)}</td>
                  <td className="py-2">{grams(day.total.carbs)}</td>
                  <td className="py-2">{grams(day.total.fat)}</td>
                  <td className="py-2">{grams(day.total.fiber)}</td>
                </tr>
              </tbody>
            </table>
          </section>

          <section aria-label="Activité" className="flex flex-col gap-2">
            <h2 className="text-lg font-semibold">Activité</h2>
            <p>Natation (minutes) : {number(day.activity.swimmingMinutes)}</p>
            <p>Pas : {number(day.activity.steps)}</p>
            <p>
              Dépense sportive : <strong>{kcal(day.exerciseExpenditure)}</strong>
            </p>
          </section>

          <section aria-label="Note de faim" className="flex flex-col gap-2">
            <h2 className="text-lg font-semibold">Note de faim</h2>
            <p className="whitespace-pre-line">{day.hungerNote || 'Aucune note pour cette journée.'}</p>
          </section>
        </>
      )}
    </div>
  )
}
