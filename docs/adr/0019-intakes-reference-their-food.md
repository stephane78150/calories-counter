# Intakes reference their food and use its current values

An Intake of a reference Food points to that Food by key (`FoodId`, cascade delete), and its nutritional values are computed from the Food's current values and the quantity, every time they are read. This supersedes the earlier rule, "the values are computed and copied when the Intake is recorded, so later changes to the reference data do not change it".

The reason is that Foods now live in the database and can be edited (ADR 0018): fixing a wrong value of a Food should fix every Day and the History that use it, not only the days to come.

An off-list Intake has no Food: it keeps its own estimated values, stored with it, and its label.

## Consequences

- Deleting a Food deletes its Intakes (cascade, configured in the schema): the Days and the History are recomputed without them.
- The Day aggregate reads the values through `Intake.Values`; a repository must load the Food with the Intake (`Include`).
- A Day recorded last month changes when a Food changes: History is not a frozen record.
- The migration that introduced the reference deleted the existing Intakes, which held only a food name and copied values.
