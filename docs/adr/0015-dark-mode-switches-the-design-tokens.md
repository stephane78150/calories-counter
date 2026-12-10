# The dark mode switches the design tokens, follows the system and is not stored

The React app has a light theme and a dark theme. The theme is the `data-theme` attribute (`light` or `dark`) of the `<html>` element. The palette of ADR 0010 is now a set of plain custom properties (`--c-brand-600`, `--c-surface`, `--c-ink`, ...) in `client-react/src/index.css`: the light values are on `:root`, the dark values replace them under `html[data-theme='dark']`, and a `@theme inline` block maps each property to the color token that Tailwind utilities use (`bg-surface`, `text-ink`, ...). Pages and components keep the same classes in both themes.

The page starts in the theme the system asks for (`prefers-color-scheme`). A button in the header (`IconButton`, named « Activer le mode sombre » or « Activer le mode clair ») switches to the other theme. The choice is **not stored**: a reload goes back to the system preference. The theme is set before the first render, so the page never shows the wrong theme first.

We rejected Tailwind's `dark:` variant on every class: each color would be written twice in every component, and the roles of ADR 0010 would stop being the only thing pages know. We rejected storing the choice (`localStorage`): it was not asked for, and the system preference is a good default; it can be added later behind `useTheme` without touching the components.

## Consequences

- A dark palette change is a change of values in `index.css`, never of classes in a page.
- A scale keeps its roles in the dark theme: the soft steps (`brand-50` to `brand-200`) are dark tints, the text steps (`brand-700` to `brand-900`) are light, and `brand-600` stays the fill of buttons under white text. A color that is the same in both themes must be written as such in both blocks.
- No page or component writes a raw color or `bg-white`/`text-white` for a surface or a text: `text-white` is only for text on a `brand-600` fill, which is the same in both themes.
- The primary button darkens on hover with `brightness-90`, not with a `brand-700` fill, since that step is a light text color in the dark theme.
- A food card stays light in the dark theme: light cards on a dark page. It carries the `theme-light` class, which sets the light palette again on that element (the light values are on `:root` and on `.theme-light`, defined once), so everything inside it (text, badges, table, remove button, placeholder) keeps the light colors and contrast with no extra class. Any other surface that must stay light uses the same class.
- `color-scheme` follows the theme, so native controls and scrollbars match it.
