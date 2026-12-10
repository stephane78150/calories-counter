import type { ReactNode } from 'react'

/** The classes of every text-like control (input, select, textarea): one border, one focus ring. */
export const controlClass =
  'w-full rounded-xl border border-stone-300 bg-stone-50 px-3.5 py-2.5 text-sm shadow-xs text-stone-900 placeholder:text-stone-600 transition-colors duration-150 hover:border-emerald-400 focus:border-emerald-500 focus:ring-[3px] focus:ring-emerald-500/25 focus:outline-none disabled:opacity-60'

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
    <label className={`flex flex-col gap-2 text-sm font-medium text-stone-700 ${className}`}>
      <span>{label}</span>
      {children}
      {hint && <span className="text-xs font-normal text-stone-600">{hint}</span>}
    </label>
  )
}
