/** The drawing attributes shared by every icon: a 24 × 24 grid and a stroke in the color of the text (ADR 0013). */
export const iconProps = {
  'aria-hidden': true,
  viewBox: '0 0 24 24',
  fill: 'none',
  stroke: 'currentColor',
  strokeWidth: 1.75,
  strokeLinecap: 'round',
  strokeLinejoin: 'round',
} as const
