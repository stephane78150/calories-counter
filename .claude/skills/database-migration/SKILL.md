---
name: database-migration
description: Use this skill when you need to change the schema or the existing data, in the database
----
- Use the migration provided natively by entity framework
- Try to be database independant when possible (SQL-SERVER is the one we use currently)
- Migrate existing data when required by schema changes (eg. intialize with a default value if the column becomes NOT NULL, delete invalid rows before adding a constraint).
- Try to add constraints in the schema (such as DELETE CASCADE, foreign key ... ) to make sure data is consistent
- Implement the rollback section that undo the migration 
- Run all necessary migration as a blocking step when the server starts
