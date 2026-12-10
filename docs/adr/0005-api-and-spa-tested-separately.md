# Test the web API and the React application separately

The web API is tested in the C# test project, with the stack of ADR 0001 and substituted repositories. The React application is covered by acceptance tests written in Gherkin and run by Cucumber.js, which drives a real browser through Playwright, with the API mocked by MSW.

## Consequences

- No automated test runs the SPA against the real API: the request and response shapes are agreed in two places and can drift.
- Feature files are written in French; the on-screen text and food names they quote stay in French.

_Amended by [ADR 0021](0021-blazor-front-on-interactive-server.md): a second front, in Blazor, consumes the same API and is covered by the same French feature files, so "the SPA" and "React" above describe the React front only._
