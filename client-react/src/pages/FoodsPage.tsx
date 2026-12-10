import { useEffect, useState, type FormEvent } from 'react'
import { addFood, deleteFood, editFood, getFoods, type FoodView, type Unit } from '../api'
import { decimal, unitLabel, valuesPer } from '../format'
import { Alert } from '../ui/Alert'
import { Button, IconButton } from '../ui/Button'
import { Card, SectionTitle } from '../ui/Card'
import { Field, controlClass } from '../ui/Field'
import { iconProps } from '../ui/icons'
import { cellClass, headCellClass, numericClass, tableClass } from '../ui/Table'

const messageOf = (failure: unknown) => (failure instanceof Error ? failure.message : 'Une erreur est survenue.')

function PencilIcon() {
  return (
    <svg {...iconProps} className="size-4">
      <path d="M4 20l1-4L16.5 4.5a2 2 0 0 1 3 3L8 19l-4 1zM14 7l3 3" />
    </svg>
  )
}

function TrashIcon() {
  return (
    <svg {...iconProps} className="size-4">
      <path d="M4 7h16M10 11v6M14 11v6M6 7l1 12h10l1-12M9 7V4h6v3" />
    </svg>
  )
}

const UNITS: Unit[] = ['g', 'ml', 'piece']

const NUTRIENT_FIELDS = [
  ['calories', 'Calories (kcal)'],
  ['protein', 'Protéines (g)'],
  ['carbs', 'Glucides (g)'],
  ['fat', 'Lipides (g)'],
  ['fiber', 'Fibres (g)'],
] as const

type NutrientKey = (typeof NUTRIENT_FIELDS)[number][0]

/** The text of every field of the form: it stays text so that an empty or half-typed value is not lost. */
interface FoodForm {
  name: string
  unit: Unit
  defaultQuantity: string
  nutrients: Record<NutrientKey, string>
}

const EMPTY_FORM: FoodForm = {
  name: '',
  unit: 'g',
  defaultQuantity: '100',
  nutrients: { calories: '', protein: '', carbs: '', fat: '', fiber: '' },
}

const numberOrNull = (text: string) => (text.trim() === '' ? null : Number(text))

/** « Aliments »: the reference Foods, and a form to add one. The API checks the values. */
export function FoodsPage() {
  const [foods, setFoods] = useState<FoodView[] | null>(null)
  const [loadError, setLoadError] = useState<string | null>(null)
  const [form, setForm] = useState<FoodForm>(EMPTY_FORM)
  const [error, setError] = useState<string | null>(null)
  // The name of the Food the form edits, or null when it adds one.
  const [editing, setEditing] = useState<string | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    let current = true
    getFoods()
      .then((loaded) => {
        if (current) setFoods(loaded)
      })
      .catch((failure: unknown) => {
        if (current) setLoadError(messageOf(failure))
      })
    return () => {
      current = false
    }
  }, [])

  function chooseUnit(unit: Unit) {
    // The quantity a Food starts from follows its unit, until the user has typed another one.
    const typical = (candidate: Unit) => (candidate === 'piece' ? '1' : candidate === 'ml' ? '250' : '100')
    setForm((previous) => ({
      ...previous,
      unit,
      defaultQuantity: previous.defaultQuantity === typical(previous.unit) ? typical(unit) : previous.defaultQuantity,
    }))
  }

  function startEditing(food: FoodView) {
    setError(null)
    setEditing(food.name)
    setForm({
      name: food.name,
      unit: food.unit,
      defaultQuantity: String(food.defaultQuantity),
      nutrients: {
        calories: String(food.calories),
        protein: String(food.protein),
        carbs: String(food.carbs),
        fat: String(food.fat),
        fiber: String(food.fiber),
      },
    })
  }

  function stopEditing() {
    setError(null)
    setEditing(null)
    setForm(EMPTY_FORM)
  }

  async function remove(food: FoodView) {
    if (!window.confirm(`Supprimer « ${food.name} » ? Ses consommations seront aussi supprimées.`)) return
    setActionError(null)
    try {
      await deleteFood(food.name)
      setFoods((previous) => (previous ?? []).filter((candidate) => candidate.name !== food.name))
      if (editing === food.name) stopEditing()
    } catch (failure) {
      setActionError(messageOf(failure))
    }
  }

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)
    try {
      const values = {
        defaultQuantity: numberOrNull(form.defaultQuantity),
        calories: numberOrNull(form.nutrients.calories),
        protein: numberOrNull(form.nutrients.protein),
        carbs: numberOrNull(form.nutrients.carbs),
        fat: numberOrNull(form.nutrients.fat),
        fiber: numberOrNull(form.nutrients.fiber),
      }
      if (editing) {
        const edited = await editFood(editing, values)
        setFoods((previous) => (previous ?? []).map((food) => (food.name === editing ? edited : food)))
      } else {
        const added = await addFood({ name: form.name, unit: form.unit, ...values })
        setFoods((previous) =>
          [...(previous ?? []), added].sort((a, b) => a.name.localeCompare(b.name, 'fr', { sensitivity: 'base' })),
        )
      }
      setEditing(null)
      setForm(EMPTY_FORM)
    } catch (failure) {
      setError(messageOf(failure))
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="flex flex-col gap-6">
      <h1 className="text-2xl font-semibold tracking-tight">Aliments</h1>

      {loadError && <Alert>{loadError}</Alert>}
      {actionError && <Alert>{actionError}</Alert>}
      {!foods && !loadError && <p className="text-stone-600">Chargement…</p>}

      {foods && (
        <Card flush className="overflow-x-auto" aria-label="Liste des aliments">
          <table className={tableClass}>
            <thead>
              <tr>
                <th className={headCellClass}>Aliment</th>
                <th className={headCellClass}>Unité</th>
                <th className={`${headCellClass} text-right`}>Quantité par défaut</th>
                <th className={`${headCellClass} text-right`}>Calories</th>
                <th className={`${headCellClass} text-right`}>Protéines</th>
                <th className={`${headCellClass} text-right`}>Glucides</th>
                <th className={`${headCellClass} text-right`}>Lipides</th>
                <th className={`${headCellClass} text-right`}>Fibres</th>
                <th className={headCellClass}>
                  <span className="sr-only">Actions</span>
                </th>
              </tr>
            </thead>
            <tbody>
              {foods.map((food) => (
                <tr key={food.name} className="transition-colors hover:bg-emerald-50/60">
                  <th scope="row" className={`${cellClass} text-left font-medium text-stone-900`}>
                    {food.name}
                  </th>
                  <td className={cellClass}>{unitLabel(food.unit)}</td>
                  <td className={`${cellClass} ${numericClass}`}>
                    {decimal(food.defaultQuantity)} {unitLabel(food.unit)}
                  </td>
                  <td className={`${cellClass} ${numericClass}`}>{decimal(food.calories)} kcal</td>
                  <td className={`${cellClass} ${numericClass}`}>{decimal(food.protein)} g</td>
                  <td className={`${cellClass} ${numericClass}`}>{decimal(food.carbs)} g</td>
                  <td className={`${cellClass} ${numericClass}`}>{decimal(food.fat)} g</td>
                  <td className={`${cellClass} ${numericClass}`}>{decimal(food.fiber)} g</td>
                  <td className={`${cellClass} whitespace-nowrap text-right`}>
                    <IconButton label={`Modifier ${food.name}`} onClick={() => startEditing(food)}>
                      <PencilIcon />
                    </IconButton>
                    <IconButton label={`Supprimer ${food.name}`} variant="danger" onClick={() => remove(food)}>
                      <TrashIcon />
                    </IconButton>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </Card>
      )}

      <Card aria-label={editing ? 'Modifier un aliment' : 'Ajouter un aliment'}>
        <SectionTitle>{editing ? `Modifier « ${editing} »` : 'Ajouter un aliment'}</SectionTitle>
        {error && <Alert>{error}</Alert>}
        <form onSubmit={submit} className="grid gap-4 sm:grid-cols-3">
          <Field label="Nom" className="sm:col-span-3">
            <input
              type="text"
              value={form.name}
              disabled={editing !== null}
              onChange={(event) => setForm({ ...form, name: event.target.value })}
              className={controlClass}
            />
          </Field>
          <Field label="Unité">
            <select value={form.unit} disabled={editing !== null} onChange={(event) => chooseUnit(event.target.value as Unit)} className={controlClass}>
              {UNITS.map((unit) => (
                <option key={unit} value={unit}>
                  {unitLabel(unit)}
                </option>
              ))}
            </select>
          </Field>
          <Field label="Quantité par défaut">
            <input
              type="number"
              inputMode="decimal"
              step="any"
              value={form.defaultQuantity}
              onChange={(event) => setForm({ ...form, defaultQuantity: event.target.value })}
              className={`${controlClass} tabular-nums`}
            />
          </Field>
          <p className="self-end text-sm text-stone-600 sm:col-span-1">Valeurs pour {valuesPer(form.unit)}</p>
          {NUTRIENT_FIELDS.map(([key, label]) => (
            <Field key={key} label={label}>
              <input
                type="number"
                inputMode="decimal"
                step="any"
                value={form.nutrients[key]}
                onChange={(event) => setForm({ ...form, nutrients: { ...form.nutrients, [key]: event.target.value } })}
                className={`${controlClass} tabular-nums`}
              />
            </Field>
          ))}
          <div className="flex items-end sm:col-span-1">
            <Button type="submit" disabled={submitting}>
              {editing ? 'Enregistrer' : "Ajouter l'aliment"}
            </Button>
            {editing && (
              <Button variant="secondary" className="ml-2" onClick={stopEditing}>
                Annuler
              </Button>
            )}
          </div>
        </form>
      </Card>
    </div>
  )
}
