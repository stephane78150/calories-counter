# The React app has its own design system, built on Tailwind's native classes

The look of the React app is written with Tailwind CSS (v4) classes, used as they are: Tailwind's own palette (`emerald-600`, `stone-900`, `red-600`, `blue-100`, ...), its radii and its shadows. We do not define names of our own for colors, radii or shadows in the theme. `client-react/src/index.css` holds only what Tailwind cannot do by itself: the base styles of the page and the dark mode (ADR 0015).

The palette is calm and food-related: `emerald` for actions and the active navigation, warm `stone` grays for surfaces, text and borders, `red` for errors, `blue` for the calories of a food card.

The components that repeat across pages live in `client-react/src/ui/`: `Button` (and `IconButton`, a button that shows only an icon), `Field`, `QuantityInput` (one component per unit: pieces, grams, milliliters), `Card`, `Alert`, `FoodCard`, `LineChart` (ADR 0020) and `ThemeToggle`. They are the only place where the classes of a button, a form control, a card, an error message or a food card are written. Pages compose them and only add layout (spacing, grid, flex) around them.

## Consequences

- Changing the look of the app means changing the classes of a component, not every page.
- A color is a Tailwind palette class written in the component that shows it. Moving the whole app to another hue means changing those classes in `src/ui/` and in the few pages that color text.
- The dark mode does not need other classes: it changes the CSS variables of Tailwind's palette (ADR 0015).
- Components expose the markup a screen reader or a test relies on: a `Field` wraps its control in a `<label>`, an `Alert` has `role="alert"`. Their text and labels, which are in French, are unchanged.
- Tailwind stays the only styling tool: no CSS modules and no component library, so the design system is Tailwind and a few small components, with no extra dependency.
- A new shared style goes in `src/ui/` first, then is used by pages; a style used by one page only stays in that page.
