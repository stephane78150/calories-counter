import type { Unit } from '../api'
import { IconButton } from './Button'
import { surfaceClass } from './Card'

const pictureClass = 'size-16 shrink-0 rounded-card [grid-area:picture] sm:size-24'
const iconProps = {
  'aria-hidden': true,
  viewBox: '0 0 24 24',
  fill: 'none',
  stroke: 'currentColor',
  strokeWidth: 1.75,
  strokeLinecap: 'round',
  strokeLinejoin: 'round',
} as const

/** A weight: a quantity in grams. */
function GramsIcon() {
  return (
    <svg {...iconProps} className="size-4">
      <circle cx="12" cy="6" r="2.5" />
      <path d="M7.5 9.5h9l2.5 10h-14z" />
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
    <svg {...iconProps} className="size-4">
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
 * One food eaten, as a horizontal card: its illustration on the left, then its name, its quantity and its calories,
 * and the rest of its values as a small table. Without an `imageUrl`, a neutral placeholder takes the place of the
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
  /** The values of the table, in order: a header and its value, such as ['Protéines', '13,6 g']. */
  values: [label: string, value: string][]
  onRemove?: () => void
}) {
  return (
    <article
      aria-label={name}
      // Three layouts: the table under everything on a phone, under the name beside the picture on a tablet, and in
      // a column of its own between the name and the cross on a wide screen, so the width of the card is used.
      className={`grid grid-cols-[auto_minmax(0,1fr)_auto] items-start gap-x-4 gap-y-3 p-4 [grid-template-areas:'picture_food_remove'_'values_values_values'] sm:[grid-template-areas:'picture_food_remove'_'picture_values_values'] lg:grid-cols-[auto_minmax(0,1fr)_minmax(0,24rem)_auto] lg:items-center lg:[grid-template-areas:'picture_food_values_remove'] ${surfaceClass}`}
    >
      {imageUrl ? (
        <img src={imageUrl} alt={`Illustration : ${name}`} className={pictureClass} />
      ) : (
        <span role="img" aria-label="Pas d'illustration" className={`${pictureClass} grid place-items-center bg-canvas text-line-strong`}>
          <svg aria-hidden="true" viewBox="0 0 24 24" className="size-8 sm:size-12" fill="none" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round">
            <circle cx="12" cy="12" r="9" />
            <circle cx="12" cy="12" r="5" />
          </svg>
        </span>
      )}

      <div className="flex min-w-0 flex-col gap-2 [grid-area:food]">
        <h3 className="font-semibold text-ink [overflow-wrap:anywhere]">{name}</h3>
        <p className="flex flex-wrap items-center gap-2 text-sm tabular-nums">
          <span className="inline-flex items-center gap-1.5 rounded-control border border-line-strong bg-surface px-2.5 py-1 font-medium text-ink-soft">
            {unit === 'g' ? <GramsIcon /> : <PiecesIcon />}
            {quantity}
          </span>
          <span className="inline-flex items-center gap-1.5 rounded-control bg-brand-100 px-2.5 py-1 font-semibold text-brand-800">
            <FlameIcon />
            {calories}
          </span>
        </p>
      </div>

      <table className="w-full table-fixed border-collapse text-center text-sm tabular-nums [grid-area:values]">
        <thead>
          <tr>
            {values.map(([label]) => (
              <th key={label} scope="col" className="border-l border-line px-1 pb-0.5 text-xs font-medium text-muted first:border-l-0">
                {label}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          <tr>
            {values.map(([label, value]) => (
              <td key={label} className="border-l border-line px-1 font-medium text-ink first:border-l-0">
                {value}
              </td>
            ))}
          </tr>
        </tbody>
      </table>

      {onRemove && (
        <IconButton label="Supprimer" variant="danger" className="-mr-2 -mt-2 [grid-area:remove] lg:self-start" onClick={onRemove}>
          <CrossIcon />
        </IconButton>
      )}
    </article>
  )
}
