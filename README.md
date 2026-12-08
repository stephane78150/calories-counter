# Calorie counter

Blazor (.NET 10) + Entity Framework Core application on SQL Server LocalDB. Vocabulary: `GLOSSARY.md`.

## Run

Double-click `start.cmd`: the browser opens on http://localhost:5053. Closing the console window stops the application.

## Edit the reference data

Both files are in `CaloriesCounter/`, written in YAML. Reloading the page (F5) is enough after a change. Decimals are written with a dot: a comma is rejected, with an error naming the file and the line.

- `foods.yaml`: one block per food, one field per line: `name`, `unit`, `calories`, `protein`, `carbs`, `fat` and `fiber`. `unit` is `g` (values per 100 g) or `piece` (values per piece).
- `exercise_rates.yaml`: `caloriesPer60MinutesSwimming` and `caloriesPer10000Steps`, the expenditure for 60 minutes of swimming and for 10,000 steps.

Values are copied when recorded: editing a file does not change the days already saved.

## Tests

```
dotnet test CaloriesCounter.Tests
```

## Database

`CaloriesCounter` database on `(localdb)\MSSQLLocalDB`, created on first launch.

To erase everything (after trying things out, for instance), with the application stopped:

```
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "DROP DATABASE CaloriesCounter"
```

The database is created without EF Core migrations: if the data model changes, it has to be recreated or the project has to move to migrations.
