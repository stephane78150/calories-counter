# EF Core migrations replace EnsureCreated

The database schema is managed by EF Core migrations (`api-dotnet/CaloriesCounter/Migrations/`). The application applies the pending migrations at startup (`Database.Migrate()`), and the API tests run on a database built by the same migrations (ADR 0007), so a migration that does not match the model fails the tests.

`EnsureCreated` could not change an existing schema. Migrations can, which the foods table and the Intake changes need.

## Adding a migration

1. Change the domain classes or the mapping (`DayRepository.Configure`).
2. From the repo root, run `dotnet tool restore` once, then `cd api-dotnet/CaloriesCounter && dotnet dotnet-ef migrations add <Name>` (`dotnet-ef` is a local tool, see `dotnet-tools.json`).
3. Read the generated migration, and add by hand the data it needs (`migrationBuilder.Sql`, `InsertData`).
4. Commit the migration with its `.Designer.cs` and the updated `AppDbContextModelSnapshot.cs`.

Never edit a migration that was shared: add a new one.

## Consequences

- A database created by `EnsureCreated` before this ADR has no migration history: delete it and let the application recreate it. Existing data may be lost; there is no conversion.
- The `dotnet-ef` tool needs `Microsoft.EntityFrameworkCore.Design`, referenced as a private (build-time) package.
