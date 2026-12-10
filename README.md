# Calorie counter

ASP.NET Core web API (.NET 11) and Entity Framework Core on SQL Server LocalDB, with a React app in `client-react/` and a second front, in Blazor, in `client-blazor/`. Vocabulary: `GLOSSARY.md`.

## Run

On Windows, double-click `start.cmd`. In Linux or the dev container, run `./start.sh`. Both build the React app (including installing dependencies in `client-react/`), then start the application on http://localhost:5053. The application serves both the React app and the web API on that one address. Stop it with Ctrl+C (or close the Windows console). The build output goes to `api-dotnet/CaloriesCounter/wwwroot`, which git ignores (ADR 0009).

## Run the React app

The React app (`client-react/`, TypeScript, Vite, Tailwind CSS) talks to the web API of the application. It needs Node.js (LTS), pnpm, and .NET. Start the application first (above), then, in another console:

```
cd client-react
pnpm install
pnpm dev
```

The app is then at http://localhost:5173. The dev server forwards `/api` calls to the application on http://localhost:5053; set `CALORIES_COUNTER_URL` to use another address.

### React Dev Container

`.devcontainer/devcontainer.json` defines a Node 26 and .NET 11 development container, with SQL Server 2022 running in a separate local Docker Compose service. Before the first start, copy `.devcontainer/.env.example` to `.devcontainer/.env` and set `MSSQL_SA_PASSWORD` to a strong local password; the file is git-ignored. To use it with WSL 2, enable the WSL 2 engine and your WSL distribution's integration in Docker Desktop, open the repository root in VS Code (so Git metadata is available in the container), and run **Dev Containers: Reopen in Container**. Ports 5173 and 5174 are for the React app and acceptance tests, 5053 is the API, and 1433 is SQL Server. Run the API inside the container with `dotnet run --project api-dotnet/CaloriesCounter --launch-profile http`; the React dev server proxies API requests to it. API tests use the same SQL Server service when run in the container. Its data persists in a Docker volume; to erase it, stop the container and run `docker compose -f .devcontainer/docker-compose.yml down -v`.

### Claude Code in the container

The container installs Claude Code and serves as its sandbox: Claude Code sees only the repository and the container, not your computer. Run `claude` in the container's terminal and sign in once; your login is kept in the `claude-config` Docker volume, so it survives rebuilds. Since the container is the boundary, you can run `claude --dangerously-skip-permissions` there to skip the permission prompts. Network access is not restricted, as [ADR 0016](docs/adr/0016-the-dev-container-sandboxes-claude-code.md) explains.

## Run the Blazor front

`client-blazor/` holds a second front, in Blazor Interactive Server (ADR 0021). It is a separate process on http://localhost:5146 that calls the web API from its server, so the API must be running. It needs .NET 11, and Node.js (LTS) with pnpm to build its stylesheet. On Windows, double-click `start-blazor.cmd`; in Linux or the dev container, run `./start-blazor.sh`. Both start the API (http://localhost:5053) and the Blazor front. Sign in with the same password as the React app.

The front finds the API at the `Api:BaseAddress` setting (`http://localhost:5053` by default). To use another address, set the `Api__BaseAddress` environment variable before starting it.

### Opening the .NET code

Open `api-dotnet/CaloriesCounter.slnx` in Visual Studio: the solution holds the application and its test project. The Blazor front has its own solution, `client-blazor/CaloriesCounter.Blazor.slnx`, with the front and its acceptance tests.

### Password

Signing in asks for a single password, read from the `CALORIES_COUNTER_PASSWORD` environment variable. It defaults to `local-test-only`, which is public: only use the default on your own machine. Set the variable before starting the application to change it.

## Tests

### API tests (C#)

```
dotnet test api-dotnet/CaloriesCounter.Tests
```

These start the application in memory on a throwaway LocalDB database, which is dropped afterwards.

### Acceptance tests (React app)

Run once, to install the browser used by the tests:

```
cd client-react
pnpm exec playwright install chromium
```

Then:

```
cd client-react
pnpm test:acceptance
```

The tests start their own dev server in mock mode, on port 5174: the API is mocked in the browser, so the application does not need to run.

### Acceptance tests (Blazor front)

The same French feature files (`client-react/features/`) run against the Blazor front, with Reqnroll and Playwright for .NET (ADR 0021). Run once, after a first build, to install the browser used by the tests:

```
dotnet build client-blazor/CaloriesCounter.Blazor.Tests
pwsh client-blazor/CaloriesCounter.Blazor.Tests/bin/Debug/net11.0/playwright.ps1 install chromium
```

(If the Chromium of the React app's tests is already installed, the same version is reused.) Then:

```
dotnet test client-blazor/CaloriesCounter.Blazor.Tests
```

The tests start the front on a free port and a fake API served by WireMock.Net, so neither the API nor a database needs to run.

## Edit the reference data

The foods are in the database (ADR 0018): add them from the « Aliments » page. Their illustrations are SVG files in `api-dotnet/CaloriesCounter/images/` (ADR 0011).

The exercise rates are in `api-dotnet/CaloriesCounter/exercise_rates.yaml`: `caloriesPer60MinutesSwimming` and `caloriesPer10000Steps`, the expenditure for 60 minutes of swimming and for 10,000 steps. A change is visible on the next page load. Decimals are written with a dot: a comma is rejected, with an error naming the file and the line.

## Database

`CaloriesCounter` database on `(localdb)\MSSQLLocalDB`, created on first launch.

To erase everything (after trying things out, for instance), with the application stopped:

```
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "DROP DATABASE CaloriesCounter"
```

The database is created without EF Core migrations: if the data model changes, it has to be recreated or the project has to move to migrations.
