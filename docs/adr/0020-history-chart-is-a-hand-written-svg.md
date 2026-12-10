# The History chart is a hand-written SVG component

The « Historique » page draws a line chart of the last 7 days (calories eaten, exercise expenditure) with `LineChart` in `client-react/src/ui/LineChart.tsx`: a React component that writes the SVG itself. We add no charting library, in line with ADR 0013 (icons are inline SVG components, with no icon package) and ADR 0010 (Tailwind and a few small components, no extra dependency).

A chart this simple (two lines, 7 points, a few grid lines) is about 100 lines of code, and a library would bring far more code than the app uses, with a look of its own to bend to the design system.

## Consequences

- The colors are Tailwind classes (`stroke-blue-600`, `fill-emerald-600`, `stroke-stone-200`), so the dark mode recolors the chart through the palette variables (ADR 0015) with no extra code.
- Series are told apart by color and also by line style (the second one is dashed), and a legend names them.
- The text alternative is an SVG `<title>` and `<desc>` that list every value, and each point is an image named « série, date : valeur », which the acceptance tests read too.
- No hover tooltips, zoom or animation: a feature like that is a reason to revisit this decision.
- The 7 points are computed in the browser from the History rows: a day with no record is drawn at zero.
