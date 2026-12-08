# The application serves the built React app from its wwwroot

`npm run build` in `client-react/` writes the React app into `api-dotnet/CaloriesCounter/wwwroot` (set in `client-react/vite.config.ts`), and `start.cmd` runs that build before it starts the application. The application serves those files as they are. A catch-all fallback answers every page address with `index.html`, so a reload or a deep link opens the app. An address under `/api` that matches no controller is a 404, and a file address that does not exist is a 404 too: the fallback only takes addresses without a dot.

## Consequences

- The API and the React app share one origin (ADR 0003), so there is no CORS setup.
- The React app is public: its files and its pages are served without a session. Its route guard sends a visitor without a session to the sign-in page, and every API address except the session ones answers 401 (ADR 0004).
- `wwwroot` is build output, ignored by git. Publishing the application after `npm run build` includes the app, since the Web SDK publishes `wwwroot`.
- The API tests run against a stand-in `wwwroot` and do not need a build of the React app.
- The Vite dev server (`npm run dev`) is unchanged: it forwards `/api` to the application.
