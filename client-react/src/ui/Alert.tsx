import type { ReactNode } from 'react'

/** A message about a failed action. It is announced to screen readers as soon as it appears. */
export function Alert({ children }: { children: ReactNode }) {
  return (
    <p role="alert" className="rounded-control border border-danger-line bg-danger-soft px-4 py-3 text-sm text-danger">
      {children}
    </p>
  )
}
