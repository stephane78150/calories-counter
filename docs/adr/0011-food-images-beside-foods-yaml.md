# Food images are SVG files beside foods.yaml, served by the API

Each Food may name an illustration in the `image` field of `foods.yaml`: the file name of an SVG in the `images/` folder beside it (`api-dotnet/CaloriesCounter/images/`). `GET /api/foods/{name}/image` returns that file as `image/svg+xml`, and the Food list says with `hasImage` which Foods have one.

The images are reference data, edited together with `foods.yaml`: adding a Food and its drawing needs no build of the React app. We rejected putting them in the React app (`public/`), which would split a Food between two projects, and serving the folder as static files, which would make it public and tie the React app to file names.

## Consequences

- The endpoint is a controller action, so it needs a session like the rest of the API (ADR 0004). An `<img>` of the React app sends the session cookie, since both share one origin.
- An `image` that names a missing file, or is not a bare `.svg` file name, makes a broken `foods.yaml` (ADR 0008): as for any other error in that file, the list and the recording of an Intake are refused with a French message. An unknown Food, or one without an image, is a 404.
- A food name goes in the address percent-encoded (`encodeURIComponent`).
- The answer is `Cache-Control: no-cache`, so a changed drawing shows on the next page load.
- The SVG files are served as they are, from the application's own origin: only put files you trust in the folder.
- The illustrations are drawn for this repo, on a background close to the light `emerald` of the design system (ADR 0010), in calm colors of their own, since a food needs hues the theme does not have. An SVG used as an image cannot read the Tailwind theme, so changing the classes of the app does not recolor them.
