import { useEffect, useState, type FormEvent } from 'react'
import { addIntake, getFoods, type DayView, type FoodView, type MealName } from '../api'
import { MEAL_LABELS } from '../format'
import { Alert } from '../ui/Alert'
import { Button } from '../ui/Button'
import { Card, SectionTitle } from '../ui/Card'
import { Field, controlClass } from '../ui/Field'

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
    <Card aria-label="Ajouter une consommation">
      <SectionTitle>Ajouter une consommation</SectionTitle>
      {foodsError && <Alert>{foodsError}</Alert>}
      {error && <Alert>{error}</Alert>}
      <form onSubmit={submit} className="grid gap-4 sm:grid-cols-[minmax(0,1fr)_minmax(0,2fr)_minmax(0,1fr)_auto] sm:items-end">
        <Field label="Repas">
          <select value={meal} onChange={(event) => setMeal(event.target.value as MealName)} className={controlClass}>
            {MEALS.map((name) => (
              <option key={name} value={name}>
                {MEAL_LABELS[name]}
              </option>
            ))}
          </select>
        </Field>
        <Field label="Aliment">
          <select value={food} onChange={(event) => setFood(event.target.value)} className={controlClass}>
            <option value="">— choisir —</option>
            {foods.map((candidate) => (
              <option key={candidate.name} value={candidate.name}>
                {candidate.name}
              </option>
            ))}
          </select>
        </Field>
        <Field label={quantityLabel}>
          <input
            type="number"
            step="any"
            value={quantity}
            onChange={(event) => setQuantity(event.target.value)}
            className={`${controlClass} tabular-nums`}
          />
        </Field>
        <Button type="submit" disabled={!food || submitting}>
          Ajouter
        </Button>
      </form>
    </Card>
  )
}
