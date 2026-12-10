# The dark mode overrides the variables of Tailwind's palette, follows the system and is not stored

The React app has a light theme and a dark theme. The theme is the `data-theme` attribute (`light` or `dark`) of the `<html>` element. Tailwind's palette is already a set of CSS variables (`--color-stone-50`, `--color-emerald-600`, ...). Under `html[data-theme='dark']`, `client-react/src/index.css` replaces the variables of the scales the app uses (`stone`, `lime`, `orange`, `emerald`, `red`) by values that keep the role of each step. The `stone` scale becomes a very dark, green-tinted one: the page is darker than the cards, and `bg-stone-50` is a card (one step lighter than the page), `bg-stone-100` a control or a raised surface, `border-stone-200` a thin border. The accent scales are swapped so that `text-lime-800` is a dark lime on the light page and a light lime on the dark one. The classes of the pages and components are the same in both themes. The page background itself is plain CSS in the base layer of `index.css`, one value per theme. The fill of the primary button, `lime-400`, and the accent `lime-500` stay the same in both themes, under black text.

The page starts in the theme the system asks for (`prefers-color-scheme`). A button in the header (`ThemeToggle`, named « Activer le mode sombre » or « Activer le mode clair ») switches to the other theme. The choice is **not stored**: a reload goes back to the system preference. The theme is set before the first render, so the page never shows the wrong theme first.

We rejected Tailwind's `dark:` variant on every class: each color would be written twice in every component. We rejected storing the choice (`localStorage`): it was not asked for, and the system preference is a good default; it can be added later behind `useTheme` without touching the components.

## Consequences

- A change to the dark colors is a change of CSS variables in `index.css`, never of classes in a page.
- A scale keeps its roles in the dark theme, so a new scale used by the app must be added to the dark block. A color that has no override is the same in both themes.
- `text-black` is only for text on a `lime-400` fill, the same in both themes. Any other surface or text never uses `white` or `black`.
- The primary button darkens on hover with `brightness-95`, not with another step of the scale, since the steps change with the theme.
- The focus ring is the `stone-900` text color, so it contrasts with the page, the cards and the lime fills in both themes.
- A shadow written with a `stone-900` or `lime-950` color is dark in the light theme and a faint glow in the dark one, since those steps are light there.
- There is no "always light" surface any more: the `theme-light` class is retired. An elevated surface, such as the food card, stays dark in the dark theme and stands out from the page with a lighter step, a thin border and a glow.
- `color-scheme` follows the theme, so native controls and scrollbars match it.
