# Web API consumed by a React single-page application

The Blazor pages are replaced by an ASP.NET Core web API and a React single-page application (TypeScript, Vite, Tailwind CSS) that consumes it. Controllers only authenticate the caller and validate the shape of the input (date format, known meal, required fields), then delegate to the service layer.

## Consequences

- Business rules, such as value ranges, stay in the domain (ADR 0002). The API returns their French messages to the SPA.
- Totals and exercise expenditure are computed by the backend; the SPA only formats and shows them.
- The SPA lives in `client-react/` in this repository. The application serves its built files, so the API and the SPA share one origin and no CORS setup is needed. During development, the Vite dev server forwards API calls to the application.
- Running or building the application requires Node.js as well as .NET.
