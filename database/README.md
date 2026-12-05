# SCMS Database

## Source of truth
- Database engine: PostgreSQL hosted on Supabase.
- Schema source of truth: EF Core migrations in `backend/SCMS.Api/Migrations`.
- The `database/` directory contains documentation and read-only verification scripts only. It does not define a separate schema or duplicate migration history.

## Rules
- Do not edit the database schema manually.
- Do not run destructive SQL against Supabase.
- Create, review, and apply schema changes only through EF Core migrations.
- Keep credentials and secrets out of this directory and documentation.