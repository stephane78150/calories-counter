import type { HTMLAttributes, ReactNode } from 'react'

/** The look of every card surface: corners, border, background and shadow. */
export const surfaceClass = 'rounded-card border border-line bg-surface shadow-card'

/**
 * A surface that groups one part of a page. Its padding is the design default;
 * `flush` removes it, for a table that runs to the edges of the card.
 */
export function Card({ flush = false, className = '', ...props }: HTMLAttributes<HTMLElement> & { flush?: boolean }) {
  return (
    <section
      className={`flex flex-col gap-4 ${surfaceClass} ${flush ? '' : 'p-5'} ${className}`}
      {...props}
    />
  )
}

/** The heading of a Card or of a part of a page. */
export function SectionTitle({ children }: { children: ReactNode }) {
  return <h2 className="text-base font-semibold text-ink">{children}</h2>
}
