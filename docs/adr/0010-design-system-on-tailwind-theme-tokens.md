# The React app has its own design system, built on Tailwind theme tokens

The look of the React app is defined in one place: the theme of Tailwind CSS (v4) in `client-react/src/index.css`, under `@theme`. Colors, the font, the corner radii and the shadows are named tokens there (for example `brand-600`, `surface`, `ink`, `danger`), and no page writes a raw palette color such as `slate-300` or `red-600`.

The components that repeat across pages live in `client-react/src/ui/`: `Button` (and `IconButton`, a button that shows only an icon), `Field`, `Card`, `Alert` and `FoodCard`. They are the only place where the classes of a button, a form control, a card, an error message or a food card are written. Pages compose them and only add layout (spacing, grid, flex) around them.

## Consequences

- Changing the look of the app means changing a token or a component, not every page.
- The palette is calm and food-related (a green brand over warm neutral surfaces). Its semantic names describe the role of a color, not its hue, so the palette can change without renaming the classes used by the pages.
- The `tile` token is the light gray background of a food card, so that it stands out from the white `surface` of the other cards. The palette now has a light and a dark theme (ADR 0015).
- Components expose the markup a screen reader or a test relies on: a `Field` wraps its control in a `<label>`, an `Alert` has `role="alert"`. Their text and labels, which are in French, are unchanged.
- Tailwind stays the only styling tool: no CSS modules and no component library, so the design system is the theme and a few small components, with no extra dependency.
- A new shared style goes in `src/ui/` first, then is used by pages; a style used by one page only stays in that page.
