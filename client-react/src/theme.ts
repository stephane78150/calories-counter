import { useState } from 'react'

export type Theme = 'light' | 'dark'

/** The theme the system asks for. */
const systemTheme = (): Theme => (window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light')

/** The theme in use: the `data-theme` attribute of the page, which the CSS variables of the palette follow (ADR 0015). */
const currentTheme = (): Theme => (document.documentElement.dataset.theme === 'dark' ? 'dark' : 'light')

/** Puts the page in the theme the system asks for. Called once, before the first render. */
export function applySystemTheme() {
  document.documentElement.dataset.theme = systemTheme()
}

/** The theme in use and a function that switches to the other one. The choice is not stored. */
export function useTheme() {
  const [theme, setTheme] = useState(currentTheme)

  function toggleTheme() {
    const next = theme === 'dark' ? 'light' : 'dark'
    document.documentElement.dataset.theme = next
    setTheme(next)
  }

  return { theme, toggleTheme }
}
