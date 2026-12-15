# Database scripts

These scripts target SQL Server.

1. Run `schema.sql` to create the `BrioActivaciones` database if needed, then create its tables, constraints, and indexes.
2. Run `seed.sql` to load the campaigns, promoter assignments, examples, and synthetic `UNI-27` records.

The scripts never drop the database and do not use Entity Framework migrations. The synthetic seed intentionally creates 239,997 additional `UNI-27` rows because the three listed examples bring the campaign total to 240,000.
