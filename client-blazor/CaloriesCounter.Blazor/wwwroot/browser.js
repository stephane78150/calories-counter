// What the pages ask of the browser.

/** Today's date on the user's computer, as yyyy-mm-dd. */
export function today() {
  const now = new Date()
  const pad = (value) => String(value).padStart(2, '0')
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`
}

/** Asks the user to confirm, and answers their choice. */
export function confirmation(message) {
  return window.confirm(message)
}

/** The theme in use: the `data-theme` attribute of the page, which the CSS variables of the palette follow (ADR 0015). */
export function theme() {
  return document.documentElement.dataset.theme === 'dark' ? 'dark' : 'light'
}

/** Switches to the other theme and answers it. The choice is not stored. */
export function toggleTheme() {
  const next = theme() === 'dark' ? 'light' : 'dark'
  document.documentElement.dataset.theme = next
  return next
}
