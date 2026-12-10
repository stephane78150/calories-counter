import type { HTMLAttributes, ReactNode } from 'react'

/** The shape of every card surface: corners, border and shadow. */
export const surfaceShapeClass = 'rounded-3xl border border-stone-200 shadow-sm shadow-stone-900/5'

/** The look of a card surface: its shape on the light surface. */
export const surfaceClass = `${surfaceShapeClass} bg-stone-50`

/**
 * A surface that groups one part of a page. Its padding is the design default;
 * `flush` removes it, for a table that runs to the edges of the card.
 */
export function Card({ flush = false, className = '', ...props }: HTMLAttributes<HTMLElement> & { flush?: boolean }) {
  return (
    <section
      className={`flex flex-col gap-4 ${surfaceClass} ${flush ? '' : 'p-5 sm:p-6'} ${className}`}
      {...props}
    />
  )
}

/** The heading of a Card or of a part of a page. */
export function SectionTitle({ children }: { children: ReactNode }) {
  return (
    <h2 className="flex items-center gap-2.5 text-lg font-extrabold uppercase tracking-tight text-stone-900 before:h-5 before:w-1.5 before:rounded-full before:bg-lime-500">
      {children}
    </h2>
  )
}

/** The title of a page: an optional small label above a large heading, and room for what goes beside it. */
export function PageTitle({ eyebrow, children }: { eyebrow?: string; children: ReactNode }) {
  return (
    <div className="flex flex-col gap-1">
      {eyebrow && <p className="text-xs font-extrabold uppercase tracking-[0.25em] text-lime-800">{eyebrow}</p>}
      <h1 className="text-3xl font-black italic tracking-tight text-stone-900 first-letter:uppercase sm:text-4xl">{children}</h1>
    </div>
  )
}

/** What a list shows when it has nothing to list: a quiet dashed frame instead of bare text. */
export function EmptyState({ children }: { children: ReactNode }) {
  return (
    <p className="rounded-2xl border border-dashed border-stone-300 bg-stone-100/60 px-4 py-6 text-center text-sm font-medium text-stone-600">
      {children}
    </p>
  )
}
