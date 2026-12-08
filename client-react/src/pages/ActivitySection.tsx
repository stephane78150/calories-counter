import { useState } from 'react'
import { recordActivity, recordHungerNote, type DayView } from '../api'
import { kcal } from '../format'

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
    <>
      <section aria-label="Activité" className="flex flex-col gap-3">
        <h2 className="text-lg font-semibold">Activité</h2>
        {activityError && (
          <p role="alert" className="text-sm text-red-600">
            {activityError}
          </p>
        )}
        <div className="flex flex-wrap items-end gap-4">
          <label className="flex flex-col gap-1 text-sm font-medium">
            Natation (minutes)
            <input
              type="number"
              min={0}
              max={1440}
              value={swimmingMinutes}
              onChange={(event) => setSwimmingMinutes(event.target.value)}
              onBlur={saveActivity}
              className="w-32 rounded border border-slate-300 px-3 py-2 font-normal"
            />
          </label>
          <label className="flex flex-col gap-1 text-sm font-medium">
            Pas
            <input
              type="number"
              min={0}
              max={200000}
              value={steps}
              onChange={(event) => setSteps(event.target.value)}
              onBlur={saveActivity}
              className="w-40 rounded border border-slate-300 px-3 py-2 font-normal"
            />
          </label>
        </div>
        <p>
          Dépense sportive : <strong>{kcal(day.exerciseExpenditure)}</strong>
        </p>
      </section>

      <section className="flex flex-col gap-3">
        <h2 className="text-lg font-semibold">Note de faim</h2>
        {noteError && (
          <p role="alert" className="text-sm text-red-600">
            {noteError}
          </p>
        )}
        <textarea
          aria-label="Note de faim"
          rows={3}
          placeholder="Ex. : fringale à 17h"
          value={note}
          onChange={(event) => setNote(event.target.value)}
          onBlur={saveNote}
          className="rounded border border-slate-300 px-3 py-2"
        />
        <p className="text-sm text-slate-500">L'activité et la note sont enregistrées dès que vous quittez le champ.</p>
      </section>
    </>
  )
}
