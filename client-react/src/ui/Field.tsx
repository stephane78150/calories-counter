import type { ReactNode } from 'react'

/** The classes of every text-like control (input, select, textarea): one border, one focus ring. */
export const controlClass =
  'w-full rounded-control border border-line-strong bg-surface px-3 py-2 text-sm text-ink placeholder:text-muted transition-colors duration-150 hover:border-brand-400 focus:border-brand-500 focus:shadow-control-focus focus:outline-none disabled:opacity-60'

/** A labelled control. The label wraps the control, so the control is found by its label text. */
export function Field({
  label,
  children,
  className = '',
  hint,
}: {
  label: ReactNode
  children: ReactNode
  className?: string
  hint?: ReactNode
}) {
  return (
    <label className={`flex flex-col gap-1.5 text-sm font-medium text-ink-soft ${className}`}>
      <span>{label}</span>
      {children}
      {hint && <span className="text-xs font-normal text-muted">{hint}</span>}
    </label>
  )
}
