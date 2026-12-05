# Seed Data

- Administrator seeding is performed by `DbSeeder` at API startup.
- The initial administrator password must be provided via `SeedAdmin:Password` configuration or user secrets.
- Never commit real passwords.
- Seeding is idempotent: an existing Administrator is not overwritten.
- Test data should be isolated and cleaned up after verification.