# Web API consumed by a React single-page application

The application is an ASP.NET Core web API with a React single-page application (TypeScript, Vite, Tailwind CSS) that consumes it. The application has no server-rendered pages. Controllers only authenticate the caller and validate the shape of the input (date format, known meal, required fields), then delegate to the service layer.

## Consequences

- Business rules, such as value ranges, stay in the domain (ADR 0002). The API returns their French messages to the SPA (ADR 0008).
- Totals and exercise expenditure are computed by the backend; the SPA only formats and shows them.
- The SPA lives in `client-react/` in this repository. The application serves its built files (ADR 0009), so the API and the SPA share one origin and no CORS setup is needed. During development, the Vite dev server forwards API calls to the application.
- Running or building the application requires Node.js as well as .NET: `start.cmd` builds the SPA before it starts the application.

_Amended by [ADR 0021](0021-blazor-front-on-interactive-server.md): a second front, in Blazor, consumes the same API and is covered by the same French feature files, so "the SPA" and "React" above describe the React front only._
