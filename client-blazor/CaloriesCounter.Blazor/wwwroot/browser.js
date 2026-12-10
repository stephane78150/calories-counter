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
