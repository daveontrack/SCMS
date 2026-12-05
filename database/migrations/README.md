# EF Core Migrations

EF Core migrations in `backend/SCMS.Api/Migrations` are the single source of truth for the database schema.

## Create a migration
```
cd backend/SCMS.Api
dotnet ef migrations add <MigrationName>
```

## Review before applying
- Inspect the generated `Up` and `Down` methods.
- Confirm the migration is additive and backward compatible.
- Ensure no unrelated schema changes are included.

## Apply migrations
```
cd backend/SCMS.Api
dotnet ef database update
```
The API also applies migrations automatically at startup in non-Testing environments.

## Rollback
```
dotnet ef database update <PreviousMigrationName>
```
Use only in controlled environments.

## Rules
- Do not edit migration history manually.
- Do not delete or recreate migrations after application.
- Do not run destructive SQL.