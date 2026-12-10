# API tests run the whole application against a throwaway database

The C# API tests start the application in memory with `WebApplicationFactory`, so they exercise the real pipeline: cookie authentication, the default authorization of the controllers and the 401 answers. The service-level tests keep substituted repositories (ADR 0001). Only the API tests go through the host.

The application's database is replaced by a throwaway SQL Server database, named for each factory instance, created on startup and dropped when the factory is disposed. By default, tests use SQL Server LocalDB; setting `ConnectionStrings__Journal` lets them use another SQL Server instance. The application's own database is never touched.

## Consequences

- The API tests need SQL Server. LocalDB is the default for Windows development; other environments can supply a connection string through `ConnectionStrings__Journal`.
- Each API test creates and drops a database, so these tests are slower than the service tests.
- The test password is set through configuration (`CALORIES_COUNTER_PASSWORD`), not by changing the application.
