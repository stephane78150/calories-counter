import { useId } from 'react'

export interface ChartSeries {
  name: string
  /** One value per label. */
  values: number[]
  /** The Tailwind classes that color the series: `stroke-…` for the line and `fill-…` for its points. */
  lineClass: string
  pointClass: string
  swatchClass: string
  dashed?: boolean
  /** How a value of this series is written, for the points and the text alternative. */
  format: (value: number) => string
}

const WIDTH = 640
const HEIGHT = 300
const MARGIN = { top: 16, right: 24, bottom: 44, left: 64 }
const TICKS = 4

/** A round upper bound for the axis, so the grid lines fall on round numbers: 659 → 800, 1 234 → 1 500. */
function niceMax(max: number) {
  if (max <= 0) return 100
  const magnitude = 10 ** Math.floor(Math.log10(max))
  const step = [1, 2, 2.5, 5, 10].map((factor) => factor * magnitude).find((candidate) => candidate * TICKS >= max)!
  return step * TICKS
}

const axisNumber = new Intl.NumberFormat('fr-FR', { maximumFractionDigits: 0 })

/**
 * A line chart written by hand in SVG, with no charting library (ADR 0020): one line per series over a shared list of
 * labels, a legend, and a text alternative. Every point is named, so a screen reader and the tests can read it.
 * The colors are Tailwind classes, so the dark mode recolors it (ADR 0015).
 */
export function LineChart({ title, labels, series }: { title: string; labels: string[]; series: ChartSeries[] }) {
  const id = useId()
  const top = niceMax(Math.max(0, ...series.flatMap((line) => line.values)))
  const plotWidth = WIDTH - MARGIN.left - MARGIN.right
  const plotHeight = HEIGHT - MARGIN.top - MARGIN.bottom
  const x = (index: number) => MARGIN.left + (labels.length === 1 ? plotWidth / 2 : (index / (labels.length - 1)) * plotWidth)
  const y = (value: number) => MARGIN.top + plotHeight - (value / top) * plotHeight

  const description = series
    .map((line) => `${line.name} : ${labels.map((label, index) => `${label} ${line.format(line.values[index])}`).join(', ')}.`)
    .join(' ')

  return (
    <figure className="flex flex-col gap-3">
      <ul className="flex flex-wrap gap-x-6 gap-y-1 text-sm font-semibold text-stone-700">
        {series.map((line) => (
          <li key={line.name} className="flex items-center gap-2">
            <span aria-hidden="true" className={`h-1.5 w-7 rounded-full ${line.swatchClass}`} />
            {line.name}
          </li>
        ))}
      </ul>

      <svg
        viewBox={`0 0 ${WIDTH} ${HEIGHT}`}
        role="group"
        aria-labelledby={`${id}-title`}
        aria-describedby={`${id}-description`}
        className="h-auto w-full"
      >
        <title id={`${id}-title`}>{title}</title>
        <desc id={`${id}-description`}>{description}</desc>

        {Array.from({ length: TICKS + 1 }, (_, tick) => {
          const value = (top / TICKS) * tick
          return (
            <g key={tick} aria-hidden="true">
              <line x1={MARGIN.left} x2={WIDTH - MARGIN.right} y1={y(value)} y2={y(value)} className="stroke-stone-200" strokeWidth={1} />
              <text x={MARGIN.left - 10} y={y(value)} textAnchor="end" dominantBaseline="middle" className="fill-stone-600 text-[12px] tabular-nums">
                {axisNumber.format(value)}
              </text>
            </g>
          )
        })}

        {labels.map((label, index) => (
          <text
            key={label}
            x={x(index)}
            y={HEIGHT - MARGIN.bottom + 22}
            textAnchor="middle"
            aria-hidden="true"
            className="fill-stone-600 text-[12px] tabular-nums"
          >
            {label}
          </text>
        ))}

        {series.map((line) => (
          <g key={line.name}>
            <polyline
              aria-hidden="true"
              points={line.values.map((value, index) => `${x(index)},${y(value)}`).join(' ')}
              fill="none"
              strokeWidth={3}
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeDasharray={line.dashed ? '6 5' : undefined}
              className={line.lineClass}
            />
            {line.values.map((value, index) => (
              <circle
                key={labels[index]}
                role="img"
                aria-label={`${line.name}, ${labels[index]} : ${line.format(value)}`}
                cx={x(index)}
                cy={y(value)}
                r={5}
                className={`${line.pointClass} stroke-stone-50`}
                strokeWidth={2}
              />
            ))}
          </g>
        ))}
      </svg>
    </figure>
  )
}
