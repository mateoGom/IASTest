# Database scripts

These scripts target SQL Server.

1. Run `schema.sql` to create the `BrioActivaciones` database if needed, then create its tables, constraints, and indexes.
2. Run `seed.sql` to load the campaigns, promoter assignments, examples, and synthetic `UNI-27` records.

`schema.sql` adds `prospects.DeletedAt` for soft delete and migrates the document uniqueness rule to active prospects only. Deleted rows remain available for retention/audit but are excluded from registration lookup and listing.

The scripts never drop the database and do not use Entity Framework migrations. The seed inserts 20 synthetic `UNI-27` rows by default for fast local development. Set `@SyntheticProspectsToInsert` to `239997` in `seed.sql` only when the full performance dataset is required.
