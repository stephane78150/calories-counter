# A second front, in Blazor Interactive Server, independent of the API

`client-blazor/` holds a second user interface for the calorie counter, written in Blazor. It is a front end only: it holds no business rule, and every value it shows and every change it makes goes through the existing web API (ADR 0003), which it leaves unchanged. It runs as its own process on its own port (5146 by default), and could later be deployed elsewhere than the API. Its API base address is the `Api:BaseAddress` setting, `http://localhost:5053` by default.

## Interactive Server, not WebAssembly

The front is a Blazor Web App on .NET 11 (ADR 0012) whose global render mode is Interactive Server. WebAssembly and Auto are not used, for the sake of the agentic UI planned for it:

- the native A2UI support planned for .NET 12 (dotnet/aspnetcore#70422) covers Interactive Server only;
- the experimental Blazor AI components of .NET 11 (`Microsoft.AspNetCore.Components.AI`, AG-UI) are shown in Interactive Server.

Pages are not prerendered (`prerender: false`): they read the browser's clock to know today's date (the Journée page and the 7-day chart), as the React app does, and the clock is only reachable once the circuit is connected.

## The API session cookie is relayed by the server

In Interactive Server the API is called by the Blazor server, not by the browser, so the API's HttpOnly session cookie (ADR 0004) does not travel on its own. The front handles it like this:

- The sign-in page is a static server-side rendered form: a cookie cannot be set over the circuit. On the post, the server signs in to the API with the password and reads the API's `Set-Cookie`.
- The server keeps that API cookie in a claim of its own session cookie (`CaloriesCounter.Blazor.Session`, ASP.NET Core cookie authentication). That cookie is HttpOnly, SameSite=Strict and encrypted by data protection, so the browser never sees the API's session.
- A message handler (`SessionCookieHandler`) reads the claim from the circuit's authentication state and attaches the cookie to every API call.
- A 401 from the API ends the front's session as well and sends the user to the sign-in page (`/session-expired`). The shell also asks the API for the session on each page load, as the React app does, so an expired session is noticed on a reload.
- Signing out is a plain form post (`/sign-out`): it ends the API session, then the front's. No CORS is needed, since the API calls are made from server to server.
- The pages that need a session carry `[Authorize]`: a visitor without a session is sent to the sign-in page.

## The look is the React app's

The pages use the same design system as the React app (ADR 0010, ADR 0015): the Tailwind classes of its components, in Razor components under `Components/Ui/` that mirror `client-react/src/ui/`. The stylesheet is not copied: `client-blazor/styles/app.css` imports `client-react/src/index.css` (the palette, the base styles and the dark mode that overrides the palette variables) and tells the Tailwind CLI to scan the front's Razor and C# files. The build generates `wwwroot/app.css` from it (MSBuild runs `pnpm build:css` before the build), and git ignores that file. Changing the palette or the dark mode in `index.css` changes both fronts. Icons are inline SVG (ADR 0013).

## Acceptance tests: Reqnroll, Playwright and WireMock.Net

The tests are in `client-blazor/CaloriesCounter.Blazor.Tests` (xUnit, Reqnroll, Playwright for .NET). They run the React app's French feature files, which the test project links from `client-react/features/` rather than copies: both fronts must satisfy the same scenarios. The step definitions are rewritten in C# and bound whatever the keyword (`StepDefinition`), as Cucumber.js does.

The tests start the front themselves, on a free port, pointed at a fake API served by WireMock.Net, which they also start. The fake API plays the part MSW plays for the React app (ADR 0006): it answers as the real API does (same statuses, shapes and French messages), keeps the sessions, the days and the foods in memory, and is reset before every scenario. As with MSW, it is written by hand and can drift from the API.

This amends ADR 0003, ADR 0005 and ADR 0006 where they say "the SPA" or "React": the web API is consumed by two fronts, each covered by acceptance tests written in the same Gherkin and run against a mocked API (in the browser with MSW for React, by WireMock.Net for Blazor). ADR 0003 still describes the React SPA as the application's own front; the application does not serve the Blazor front.

## Consequences

- Running the Blazor front needs the API and, to build, Node.js and pnpm (for the stylesheet) as well as .NET. `start-blazor.cmd` and `start-blazor.sh` start both.
- The browser used by the tests is the Chromium that Playwright installs (see the README).
- The scenarios run one after the other: the front, the fake API and the browser are shared.
- A front-only change of look must be made in the Razor components and `index.css`, not by editing the generated stylesheet.
