import type { ReactNode } from 'react'
import { surfaceClass } from './Card'

const pictureClass = 'size-24 rounded-card'

/**
 * One food eaten: its illustration first, then its name, quantity and calories, and the rest of its values in small
 * print. Without an `imageUrl`, a neutral placeholder takes the place of the illustration.
 */
export function FoodCard({
  name,
  imageUrl,
  quantity,
  calories,
  details,
  action,
}: {
  name: string
  imageUrl?: string
  quantity: string
  calories: string
  details: string
  action?: ReactNode
}) {
  return (
    <article
      aria-label={name}
      className={`flex h-full flex-col items-center gap-2 p-4 text-center ${surfaceClass}`}
    >
      {imageUrl ? (
        <img src={imageUrl} alt={`Illustration : ${name}`} className={pictureClass} />
      ) : (
        <span role="img" aria-label="Pas d'illustration" className={`${pictureClass} grid place-items-center bg-canvas text-line-strong`}>
          <svg aria-hidden="true" viewBox="0 0 24 24" className="size-12" fill="none" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round">
            <circle cx="12" cy="12" r="9" />
            <circle cx="12" cy="12" r="5" />
          </svg>
        </span>
      )}
      <h3 className="font-semibold text-ink [overflow-wrap:anywhere]">{name}</h3>
      <p className="flex flex-wrap items-baseline justify-center gap-x-3 tabular-nums">
        <span className="text-base font-medium text-ink">{quantity}</span>
        <span className="text-lg font-semibold text-brand-800">{calories}</span>
      </p>
      <p className="text-xs italic tabular-nums text-muted">{details}</p>
      {action && <div className="mt-auto">{action}</div>}
    </article>
  )
}
