# Reference foods live in the database

The reference Foods are rows of the `Foods` table, not entries of a YAML file. A migration creates the table and seeds the foods `foods.yaml` held, with their unit, nutritional values and illustration file name; `foods.yaml` and its reader are removed. The foods can then be added, edited and deleted from the application, which a file edited by hand could not offer.

`foods.yaml` was a one-off seed: it is not read any more, and editing a file never changes the foods. `exercise_rates.yaml` stays a file.

## Consequences

- The list of foods, the recording of an Intake and the illustrations read the database. The illustration is still a file of the `images/` folder, whose name comes from the `Image` column (ADR 0011).
- A Food name is unique (unique index).
- The API tests run on the seeded database and add the foods they need.
