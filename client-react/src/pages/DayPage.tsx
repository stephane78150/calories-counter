import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { deleteIntake, foodImageUrl, getDay, getFoods, type DayView, type FoodView } from '../api'
import { MEAL_LABELS, detailsLabel, grams, kcal, longDate, quantityLabel, todayIso, totalsLabels } from '../format'
import { Alert } from '../ui/Alert'
import { Button } from '../ui/Button'
import { Card, SectionTitle } from '../ui/Card'
import { Field, controlClass } from '../ui/Field'
import { FoodCard } from '../ui/FoodCard'
import { cellClass, headCellClass, tableClass } from '../ui/Table'
import { ActivitySection } from './ActivitySection'
import { AddIntakeForm } from './AddIntakeForm'

const messageOf = (failure: unknown) => (failure instanceof Error ? failure.message : 'Une erreur est survenue.')

/** « Journée »: the Day of a date. Without a date in the address, it shows today. */
export function DayPage() {
  const params = useParams()
  const navigate = useNavigate()
  const date = params.date ?? todayIso()
  // The Day is kept with its date: a Day of another date is never shown while the new one loads.
  const [result, setResult] = useState<{ date: string; day?: DayView; error?: string } | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)
  // The food list feeds the form, and says which foods of the Day have an illustration.
  const [foods, setFoods] = useState<FoodView[]>([])
  const [foodsError, setFoodsError] = useState<string | null>(null)

  // Asked again for each date, so a failed or outdated list does not last as long as the page.
  useEffect(() => {
    let current = true
    getFoods()
      .then((loaded) => {
        if (!current) return
        setFoods(loaded)
        setFoodsError(null)
      })
      .catch((failure: unknown) => {
        if (current) setFoodsError(messageOf(failure))
      })
    return () => {
      current = false
    }
  }, [date])

  useEffect(() => {
    let current = true
    getDay(date)
      .then((day) => {
        if (current) setResult({ date, day })
      })
      .catch((failure: unknown) => {
        if (current) setResult({ date, error: messageOf(failure) })
      })
    return () => {
      current = false
    }
  }, [date])

  const current = result?.date === date ? result : null
  const day = current?.day ?? null
  const error = current?.error ?? null
  const illustrated = new Set(foods.filter((food) => food.hasImage).map((food) => food.name))

  const showDay = (updated: DayView) => {
    setActionError(null)
    setResult({ date, day: updated })
  }

  async function removeIntake(intakeId: number) {
    setActionError(null)
    try {
      showDay(await deleteIntake(date, intakeId))
    } catch (failure) {
      setActionError(messageOf(failure))
    }
  }

  return (
    <div className="flex flex-col gap-8">
      <div className="flex flex-wrap items-end justify-between gap-4">
        <div className="flex flex-col gap-1">
          <p className="text-xs font-semibold uppercase tracking-wide text-brand-700">Journée</p>
          <h1 className="text-2xl font-semibold capitalize tracking-tight">{longDate(date)}</h1>
        </div>
        <Field label="Date">
          <input
            type="date"
            value={date}
            onChange={(event) => {
              if (event.target.value) navigate(`/day/${event.target.value}`)
            }}
            className={`${controlClass} w-auto`}
          />
        </Field>
      </div>

      {error && <Alert>{error}</Alert>}

      {!error && !day && <p className="text-muted">Chargement…</p>}

      {day && (
        <>
          <AddIntakeForm date={date} foods={foods} foodsError={foodsError} onAdded={showDay} />

          {actionError && <Alert>{actionError}</Alert>}

          <div className="grid gap-6">
            {day.meals.map((meal) => (
              <Card key={meal.meal} aria-label={MEAL_LABELS[meal.meal]} className="gap-3">
                <h2 className="text-base font-semibold">
                  {`${MEAL_LABELS[meal.meal]} — `}
                  <span className="font-medium tabular-nums text-brand-800">{kcal(meal.total.calories)}</span>
                </h2>
                {meal.intakes.length > 0 ? (
                  <ul className="grid grid-cols-[repeat(auto-fill,minmax(11rem,1fr))] gap-3">
                    {meal.intakes.map((intake) => (
                      <li key={intake.id}>
                        <FoodCard
                          name={intake.food}
                          imageUrl={illustrated.has(intake.food) ? foodImageUrl(intake.food) : undefined}
                          quantity={quantityLabel(intake)}
                          calories={kcal(intake.values.calories)}
                          details={detailsLabel(intake.values)}
                          action={
                            <Button variant="danger" className="px-2 py-1 text-xs" onClick={() => removeIntake(intake.id)}>
                              Supprimer
                            </Button>
                          }
                        />
                      </li>
                    ))}
                  </ul>
                ) : (
                  <p className="text-sm text-muted">Rien pour l'instant.</p>
                )}
              </Card>
            ))}
          </div>

          <Card aria-label="Total du jour">
            <SectionTitle>Total du jour</SectionTitle>
            <table className={tableClass}>
              <thead>
                <tr>
                  {totalsLabels.map(([key, label]) => (
                    <th key={key} className={headCellClass}>
                      {label}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                <tr className="text-base font-semibold tabular-nums text-ink">
                  <td className={cellClass}>{kcal(day.total.calories)}</td>
                  <td className={cellClass}>{grams(day.total.protein)}</td>
                  <td className={cellClass}>{grams(day.total.carbs)}</td>
                  <td className={cellClass}>{grams(day.total.fat)}</td>
                  <td className={cellClass}>{grams(day.total.fiber)}</td>
                </tr>
              </tbody>
            </table>
          </Card>

          <ActivitySection key={date} date={date} day={day} onSaved={showDay} />
        </>
      )}
    </div>
  )
}
