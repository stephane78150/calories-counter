import type { ReactNode } from 'react'

/** A message about a failed action. It is announced to screen readers as soon as it appears. */
export function Alert({ children }: { children: ReactNode }) {
  return (
    <p role="alert" className="rounded-2xl border border-red-200 bg-red-50 px-4 py-3 text-sm font-medium text-red-700">
      {children}
    </p>
  )
}
