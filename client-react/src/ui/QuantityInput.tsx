import type { Unit } from '../api'
import { Field, controlClass } from './Field'

interface QuantityInputProps {
  /** The text of the field: it stays text so that an empty or half-typed value is not lost. */
  value: string
  onChange: (value: string) => void
  className?: string
}

function QuantityField({ label, step, value, onChange, className }: QuantityInputProps & { label: string; step: number }) {
  return (
    <Field label={label} className={className}>
      <input
        type="number"
        inputMode="decimal"
        min={0}
        step={step}
        value={value}
        onChange={(event) => onChange(event.target.value)}
        className={`${controlClass} tabular-nums`}
      />
    </Field>
  )
}

/** A quantity of pieces, such as eggs: whole units or halves. */
export function PieceQuantityInput(props: QuantityInputProps) {
  return <QuantityField label="Quantité (pièces)" step={0.5} {...props} />
}

/** A quantity in grams. */
export function GramQuantityInput(props: QuantityInputProps) {
  return <QuantityField label="Quantité (g)" step={5} {...props} />
}

/** A quantity in milliliters. */
export function MilliliterQuantityInput(props: QuantityInputProps) {
  return <QuantityField label="Quantité (ml)" step={10} {...props} />
}

/** The quantity input that fits a unit. */
export function QuantityInput({ unit, ...props }: QuantityInputProps & { unit: Unit }) {
  if (unit === 'piece') return <PieceQuantityInput {...props} />
  if (unit === 'ml') return <MilliliterQuantityInput {...props} />
  return <GramQuantityInput {...props} />
}
