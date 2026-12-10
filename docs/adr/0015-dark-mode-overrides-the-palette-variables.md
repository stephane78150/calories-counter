# The dark mode overrides the variables of Tailwind's palette, follows the system and is not stored

The React app has a light theme and a dark theme. The theme is the `data-theme` attribute (`light` or `dark`) of the `<html>` element. Tailwind's palette is already a set of CSS variables (`--color-stone-50`, `--color-emerald-600`, ...). Under `html[data-theme='dark']`, `client-react/src/index.css` replaces the variables of the scales the app uses (`stone`, `emerald`, `red`) by the opposite step of the scale: `50` by `950`, `100` by `900`, and so on. The classes of the pages and components are the same in both themes: `bg-stone-50` is the lightest surface in the light theme and the darkest one in the dark theme. The fill of the buttons, `emerald-700`, stays the same in both themes, since white text sits on it.

The page starts in the theme the system asks for (`prefers-color-scheme`). A button in the header (`ThemeToggle`, named « Activer le mode sombre » or « Activer le mode clair ») switches to the other theme. The choice is **not stored**: a reload goes back to the system preference. The theme is set before the first render, so the page never shows the wrong theme first.

We rejected Tailwind's `dark:` variant on every class: each color would be written twice in every component. We rejected storing the choice (`localStorage`): it was not asked for, and the system preference is a good default; it can be added later behind `useTheme` without touching the components.

## Consequences

- A change to the dark colors is a change of CSS variables in `index.css`, never of classes in a page.
- A scale keeps its roles in the dark theme, so a new scale used by the app must be added to the dark block and to the `theme-light` block too. A color that has no override, such as the `blue` of the calories badge, is the same in both themes.
- `text-white` is only for text on an `emerald-700` fill, the same in both themes. A surface or a text never uses `white` or `black`.
- The primary button darkens on hover with `brightness-90`, not with another step of the scale, since the steps change with the theme.
- A food card stays light in the dark theme: light cards on a dark page. It carries the `theme-light` class, which sets the light values of the same variables again on that element, so everything inside it (text, badges, table, remove button, placeholder) keeps the light colors and contrast with no extra class. Any other surface that must stay light uses the same class.
- `color-scheme` follows the theme, so native controls and scrollbars match it.
