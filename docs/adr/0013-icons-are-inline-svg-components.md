# The React app draws its icons as inline SVG written in the project

The icons of the React app (the unit of a quantity, the calories, the cross that removes an Intake) are small SVG elements written by hand in the components of `client-react/src/ui/`, next to the component that shows them. They draw with `currentColor`, so they take the color of the text around them, which comes from the Tailwind classes of the component (ADR 0010).

We rejected an icon library: the app needs a handful of icons, and a library would add a dependency for them. We also rejected SVG files loaded with `<img>`, as the Food illustrations are (ADR 0011): an image cannot read the theme, so it could not follow the colors of the theme.

## Consequences

- An icon is decoration: it is marked `aria-hidden`, and the meaning it carries is always written in text too (« 2 pièces », « 134 kcal »).
- A button that shows only an icon is an `IconButton` (`src/ui/Button.tsx`). Its `label` is its accessible name, in text a screen reader reads, and its tooltip. It shares the focus ring and the variants of `Button`.
- A new icon is a few lines of SVG on a 24 × 24 grid, drawn with a stroke, like the existing ones. It moves to its own module only once a second component needs it.
