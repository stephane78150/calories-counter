import type { ButtonHTMLAttributes, ReactNode } from 'react'

export type ButtonVariant = 'primary' | 'secondary' | 'ghost' | 'danger'

const variants: Record<ButtonVariant, string> = {
  primary: 'bg-emerald-700 text-white shadow-sm shadow-emerald-900/20 hover:shadow-md hover:brightness-90',
  secondary: 'border border-stone-300 bg-stone-50 text-stone-900 hover:bg-emerald-50 hover:border-emerald-300',
  ghost: 'text-stone-700 hover:bg-emerald-50 hover:text-emerald-800',
  danger: 'text-red-600 hover:bg-red-50',
}

const baseClass =
  'inline-flex items-center justify-center rounded-lg transition duration-150 motion-safe:active:scale-95 focus-visible:ring-[3px] focus-visible:ring-emerald-500/25 focus-visible:outline-none disabled:cursor-not-allowed disabled:opacity-50'

/** The one button of the app: a variant sets its role, the size is shared. */
export function Button({
  variant = 'primary',
  className = '',
  type = 'button',
  ...props
}: ButtonHTMLAttributes<HTMLButtonElement> & { variant?: ButtonVariant }) {
  return <button type={type} className={`${baseClass} gap-2 px-4 py-2 text-sm font-medium ${variants[variant]} ${className}`} {...props} />
}

/**
 * A square button that shows only an icon. Its `label` is its accessible name and its tooltip, so the button is
 * named even though its text is not shown.
 */
export function IconButton({
  label,
  variant = 'ghost',
  className = '',
  children,
  ...props
}: Omit<ButtonHTMLAttributes<HTMLButtonElement>, 'type' | 'title' | 'aria-label'> & {
  label: string
  variant?: ButtonVariant
  children: ReactNode
}) {
  return (
    <button type="button" title={label} className={`${baseClass} size-9 shrink-0 ${variants[variant]} ${className}`} {...props}>
      {children}
      <span className="sr-only">{label}</span>
    </button>
  )
}
