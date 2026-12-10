import { useState } from 'react'
import { recordActivity, recordHungerNote, type DayView } from '../api'
import { kcal } from '../format'
import { Alert } from '../ui/Alert'
import { Card, SectionTitle } from '../ui/Card'
import { Field, controlClass } from '../ui/Field'

const messageOf = (failure: unknown) => (failure instanceof Error ? failure.message : 'Une erreur est survenue.')

// An empty field is sent as null: the API then answers that a field is missing.
const toNumber = (value: string) => (value.trim() === '' ? null : Number(value))

/**
 * « Activité » and « Note de faim » of a Day. Each field is saved when the user leaves it:
 * the activity answers the Day with its new expenditure, the note changes nothing else.
 */
export function ActivitySection({ date, day, onSaved }: { date: string; day: DayView; onSaved: (day: DayView) => void }) {
  const [swimmingMinutes, setSwimmingMinutes] = useState(String(day.activity.swimmingMinutes))
  const [steps, setSteps] = useState(String(day.activity.steps))
  const [note, setNote] = useState(day.hungerNote)
  const [activityError, setActivityError] = useState<string | null>(null)
  const [noteError, setNoteError] = useState<string | null>(null)

  async function saveActivity() {
    setActivityError(null)
    try {
      onSaved(await recordActivity(date, { swimmingMinutes: toNumber(swimmingMinutes), steps: toNumber(steps) }))
    } catch (failure) {
      setActivityError(messageOf(failure))
    }
  }

  async function saveNote() {
    setNoteError(null)
    try {
      await recordHungerNote(date, note)
    } catch (failure) {
      setNoteError(messageOf(failure))
    }
  }

  return (
    <div className="grid gap-6 md:grid-cols-2">
      <Card aria-label="Activité">
        <SectionTitle>Activité</SectionTitle>
        {activityError && <Alert>{activityError}</Alert>}
        <div className="grid grid-cols-2 gap-4">
          <Field label="Natation (minutes)">
            <input
              type="number"
              min={0}
              max={1440}
              value={swimmingMinutes}
              onChange={(event) => setSwimmingMinutes(event.target.value)}
              onBlur={saveActivity}
              className={`${controlClass} tabular-nums`}
            />
          </Field>
          <Field label="Pas">
            <input
              type="number"
              min={0}
              max={200000}
              value={steps}
              onChange={(event) => setSteps(event.target.value)}
              onBlur={saveActivity}
              className={`${controlClass} tabular-nums`}
            />
          </Field>
        </div>
        <p className="rounded-lg bg-emerald-50 px-4 py-3 text-sm text-stone-700">
          Dépense sportive : <strong className="font-semibold text-emerald-800">{kcal(day.exerciseExpenditure)}</strong>
        </p>
      </Card>

      <Card>
        <SectionTitle>Note de faim</SectionTitle>
        {noteError && <Alert>{noteError}</Alert>}
        <textarea
          aria-label="Note de faim"
          rows={3}
          placeholder="Ex. : fringale à 17h"
          value={note}
          onChange={(event) => setNote(event.target.value)}
          onBlur={saveNote}
          className={controlClass}
        />
        <p className="text-xs text-stone-600">L'activité et la note sont enregistrées dès que vous quittez le champ.</p>
      </Card>
    </div>
  )
}
