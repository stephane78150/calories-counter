import type { Unit } from '../api'
import { IconButton } from './Button'
import { surfaceShapeClass } from './Card'
import { iconProps } from './icons'

const pictureClass = 'size-16 shrink-0 rounded-2xl ring-2 ring-lime-500/30 [grid-area:picture] sm:size-24'

/** A weight: a quantity in grams. */
function GramsIcon() {
  return (
    <svg {...iconProps} className="size-4">
      <circle cx="12" cy="6" r="2.5" />
      <path d="M7.5 9.5h9l2.5 10h-14z" />
    </svg>
  )
}

/** A drop: a quantity in milliliters. */
function MillilitersIcon() {
  return (
    <svg {...iconProps} className="size-4">
      <path d="M12 3.5c3 3.6 5.5 6.4 5.5 9.6a5.5 5.5 0 0 1-11 0c0-3.2 2.5-6 5.5-9.6z" />
    </svg>
  )
}

/** Separate items: a quantity in pieces. */
function PiecesIcon() {
  return (
    <svg {...iconProps} className="size-4">
      <rect x="4" y="4" width="7" height="7" rx="1.5" />
      <rect x="13" y="4" width="7" height="7" rx="1.5" />
      <rect x="4" y="13" width="7" height="7" rx="1.5" />
      <rect x="13" y="13" width="7" height="7" rx="1.5" />
    </svg>
  )
}

function FlameIcon() {
  return (
    <svg {...iconProps} className="size-6">
      <path d="M12 21c-3.9 0-7-2.8-7-6.6 0-3.4 2.4-5.4 3.8-7.9.4 1.6 1.4 2.7 2.4 3.1C11.4 6.8 12.6 4.4 15 3c-.3 2.6.7 4.4 2 6 1.2 1.5 2 3.1 2 5.4 0 3.8-3.1 6.6-7 6.6z" />
    </svg>
  )
}

function CrossIcon() {
  return (
    <svg {...iconProps} strokeWidth={2} className="size-4">
      <path d="M6 6l12 12M18 6L6 18" />
    </svg>
  )
}

/**
 * One food eaten, as a horizontal card: its illustration on the left, then its name and its quantity, its calories on
 * the right, and the rest of its values as a small table. Without an `imageUrl`, a neutral placeholder takes the place of the
 * illustration. With `onRemove`, a cross in the top right corner, named « Supprimer », removes it.
 */
export function FoodCard({
  name,
  imageUrl,
  quantity,
  unit,
  calories,
  values,
  onRemove,
}: {
  name: string
  imageUrl?: string
  /** The quantity with its unit written out, such as « 2 pièces ». */
  quantity: string
  unit: Unit
  calories: string
  /** The values of the table, in order: a header, its value and the share (0 to 1) its bar fills, such as ['Protéines', '13,6 g', 0.27]. */
  values: [label: string, value: string, share: number][]
  onRemove?: () => void
}) {
  return (
    <article
      aria-label={name}
      // The calories are always on the right, by the cross. Three layouts: on a phone, the quantity and the table
      // run under the picture, for room; on a tablet they sit beside it, under the name; on a wide screen the table
      // has a column of its own, so the width of the card is used.
      className={`grid grid-cols-[auto_minmax(0,1fr)_auto_auto] items-center gap-x-4 gap-y-2 p-4 [grid-template-areas:'picture_name_name_remove'_'quantity_quantity_calories_calories'_'values_values_values_values'] sm:[grid-template-areas:'picture_name_name_remove'_'picture_quantity_calories_calories'_'picture_values_values_values'] lg:grid-cols-[auto_minmax(0,1fr)_minmax(0,1.25fr)_auto_auto] lg:[grid-template-areas:'picture_name_values_calories_remove'_'picture_quantity_values_calories_remove'] ${surfaceShapeClass} border-stone-300 bg-stone-100 text-stone-900 shadow-md shadow-lime-950/10 ring-1 ring-lime-500/10 transition-shadow duration-200 hover:shadow-lg`}
    >
      {imageUrl ? (
        <img src={imageUrl} alt={`Illustration : ${name}`} className={pictureClass} />
      ) : (
        <span role="img" aria-label="Pas d'illustration" className={`${pictureClass} grid place-items-center bg-stone-200 text-stone-400`}>
          <svg aria-hidden="true" viewBox="0 0 24 24" className="size-8 sm:size-12" fill="none" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round">
            <circle cx="12" cy="12" r="9" />
            <circle cx="12" cy="12" r="5" />
          </svg>
        </span>
      )}

      <h3 className="self-start font-semibold text-stone-900 [grid-area:name] [overflow-wrap:anywhere] lg:self-end">{name}</h3>
      <p className="inline-flex items-center gap-1.5 justify-self-start self-start whitespace-nowrap rounded-full border border-stone-300 bg-stone-50 px-3 py-1 text-sm font-semibold tabular-nums text-stone-700 [grid-area:quantity]">
        {unit === 'g' ? <GramsIcon /> : unit === 'ml' ? <MillilitersIcon /> : <PiecesIcon />}
        {quantity}
      </p>
      <p className="inline-flex items-center gap-1.5 justify-self-end self-start whitespace-nowrap text-2xl font-black italic tabular-nums text-orange-600 [grid-area:calories] lg:self-center lg:text-3xl">
        <FlameIcon />
        {calories}
      </p>

      <table className="w-full table-fixed border-collapse text-center text-sm tabular-nums [grid-area:values] max-lg:mt-1">
        <thead>
          <tr>
            {values.map(([label]) => (
              <th key={label} scope="col" className="border-l border-stone-200 px-2 pb-0.5 text-xs font-semibold text-stone-600 first:border-l-0">
                {label}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          <tr>
            {values.map(([label, value, share]) => (
              <td key={label} className="border-l border-stone-200 px-2 font-semibold text-stone-900 first:border-l-0">
                {value}
                {/* The bar only repeats the value for the eye: the text above is what a screen reader reads. */}
                <span aria-hidden="true" className="mt-1.5 block h-1.5 overflow-hidden rounded-full bg-stone-300">
                  <span className="block h-full rounded-full bg-lime-500" style={{ width: `${Math.round(share * 100)}%` }} />
                </span>
              </td>
            ))}
          </tr>
        </tbody>
      </table>

      {onRemove && (
        <IconButton label="Supprimer" variant="danger" className="-mr-2 -mt-2 self-start [grid-area:remove]" onClick={onRemove}>
          <CrossIcon />
        </IconButton>
      )}
    </article>
  )
}
