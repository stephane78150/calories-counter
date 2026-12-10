# Acceptance tests run the React application against an API mocked in the browser

The Cucumber.js acceptance tests start the Vite dev server in mock mode, with `client-react/.env.test` setting `VITE_MOCK_API=true`. In that mode, MSW answers the SPA's API calls inside the browser, so no application is needed. Cucumber starts the dev server itself, on port 5174, so the tests do not depend on a server the developer runs by hand.

The mock stands in for the session cookie: it keeps the session in `localStorage`, so a page reload keeps the user signed in, as the real cookie does (ADR 0004).

## Consequences

- The mock is written by hand and must answer as the API does (204 when signed in, 401 otherwise). ADR 0005 already notes that the two can drift.
- Requests the mock does not handle pass through to the dev server.
- Playwright needs its Chromium browser, installed once with `pnpm exec playwright install chromium`.

_Amended by [ADR 0021](0021-blazor-front-on-interactive-server.md): a second front, in Blazor, consumes the same API and is covered by the same French feature files, so "the SPA" and "React" above describe the React front only._
