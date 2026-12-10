import type { Theme } from '../theme'
import { IconButton } from './Button'
import { iconProps } from './icons'

function MoonIcon() {
  return (
    <svg {...iconProps} className="size-5">
      <path d="M20 14.5A8 8 0 0 1 9.5 4a8 8 0 1 0 10.5 10.5z" />
    </svg>
  )
}

function SunIcon() {
  return (
    <svg {...iconProps} className="size-5">
      <circle cx="12" cy="12" r="4" />
      <path d="M12 3v2M12 19v2M3 12h2M19 12h2M5.6 5.6l1.4 1.4M17 17l1.4 1.4M5.6 18.4L7 17M17 7l1.4-1.4" />
    </svg>
  )
}

/** The button that switches to the other theme. Its name says which theme it switches to. */
export function ThemeToggle({ theme, onToggle }: { theme: Theme; onToggle: () => void }) {
  const dark = theme === 'dark'
  return (
    <IconButton label={dark ? 'Activer le mode clair' : 'Activer le mode sombre'} onClick={onToggle}>
      {dark ? <SunIcon /> : <MoonIcon />}
    </IconButton>
  )
}
