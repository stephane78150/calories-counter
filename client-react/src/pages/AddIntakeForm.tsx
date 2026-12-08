import { useEffect, useState, type FormEvent } from 'react'
import { addIntake, getFoods, type DayView, type FoodView, type MealName } from '../api'
import { MEAL_LABELS } from '../format'

const MEALS = Object.keys(MEAL_LABELS) as MealName[]

const messageOf = (failure: unknown) => (failure instanceof Error ? failure.message : 'Une erreur est survenue.')

/** The « Ajouter une consommation » form of a Day: a meal, a food and a quantity. The API checks the values. */
export function AddIntakeForm({ date, onAdded }: { date: string; onAdded: (day: DayView) => void }) {
  const [foods, setFoods] = useState<FoodView[]>([])
  const [foodsError, setFoodsError] = useState<string | null>(null)
  const [meal, setMeal] = useState<MealName>('Breakfast')
  const [food, setFood] = useState('')
  const [quantity, setQuantity] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    let current = true
    getFoods()
      .then((loaded) => {
        if (current) setFoods(loaded)
      })
      .catch((failure: unknown) => {
        if (current) setFoodsError(messageOf(failure))
      })
    return () => {
      current = false
    }
  }, [])

  const selected = foods.find((candidate) => candidate.name === food)
  const quantityLabel = selected?.unit === 'piece' ? 'Quantité (pièces)' : 'Quantité (g)'

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)
    try {
      const day = await addIntake(date, { meal, food, quantity: quantity === '' ? null : Number(quantity) })
      setFood('')
      setQuantity('')
      onAdded(day)
    } catch (failure) {
      setError(messageOf(failure))
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <section aria-label="Ajouter une consommation" className="flex flex-col gap-3 rounded-lg bg-white p-4 shadow-sm">
      <h2 className="text-lg font-semibold">Ajouter une consommation</h2>
      {foodsError && (
        <p role="alert" className="text-sm text-red-600">
          {foodsError}
        </p>
      )}
      {error && (
        <p role="alert" className="text-sm text-red-600">
          {error}
        </p>
      )}
      <form onSubmit={submit} className="flex flex-wrap items-end gap-4">
        <label className="flex flex-col gap-1 text-sm font-medium">
          Repas
          <select
            value={meal}
            onChange={(event) => setMeal(event.target.value as MealName)}
            className="rounded border border-slate-300 px-3 py-2 font-normal"
          >
            {MEALS.map((name) => (
              <option key={name} value={name}>
                {MEAL_LABELS[name]}
              </option>
            ))}
          </select>
        </label>
        <label className="flex flex-col gap-1 text-sm font-medium">
          Aliment
          <select
            value={food}
            onChange={(event) => setFood(event.target.value)}
            className="rounded border border-slate-300 px-3 py-2 font-normal"
          >
            <option value="">— choisir —</option>
            {foods.map((candidate) => (
              <option key={candidate.name} value={candidate.name}>
                {candidate.name}
              </option>
            ))}
          </select>
        </label>
        <label className="flex flex-col gap-1 text-sm font-medium">
          {quantityLabel}
          <input
            type="number"
            step="any"
            value={quantity}
            onChange={(event) => setQuantity(event.target.value)}
            className="w-32 rounded border border-slate-300 px-3 py-2 font-normal"
          />
        </label>
        <button
          type="submit"
          disabled={!food || submitting}
          className="rounded bg-slate-800 px-4 py-2 font-medium text-white hover:bg-slate-700 disabled:opacity-50"
        >
          Ajouter
        </button>
      </form>
    </section>
  )
}
