# Phase 2 – Backend Foundation Report

## 1. Solution Structure

```
backend/
├── SCMS.sln
├── SCMS.Api/
│   ├── Controllers/ (AuthController, UsersController)
│   ├── Data/ (AppDbContext, AppDbContextFactory)
│   ├── DTOs/ (AuthDtos)
│   ├── Migrations/ (InitialCreate, AddFullNameToUser)
│   ├── Models/ (User, UserRole)
│   ├── Seed/ (DbSeeder)
│   ├── Services/ (AuthService, UserService, JwtTokenService, interfaces)
│   ├── Program.cs
│   └── appsettings.json
└── tests/
    └── SCMS.Tests/ (xUnit integration + unit tests)
```

## 2. Installed .NET and NuGet Versions

- .NET SDK: 8.0.427 (runtime 8.0.33)
- Microsoft.AspNetCore.Authentication.JwtBearer 8.0.11
- Microsoft.EntityFrameworkCore 8.0.11
- Microsoft.EntityFrameworkCore.Design 8.0.11
- Microsoft.EntityFrameworkCore.InMemory 8.0.11 (tests)
- Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore 8.0.11
- Npgsql.EntityFrameworkCore.PostgreSQL 8.0.11
- BCrypt.Net-Next 4.0.3
- Swashbuckle.AspNetCore 6.6.2
- Microsoft.AspNetCore.Mvc.Testing 8.0.11 (tests)
- xunit (test project template)

## 3. Database Configuration

- Provider: Npgsql (PostgreSQL).
- Connection string key: `ConnectionStrings:DefaultConnection` or env var `DATABASE_URL`.
- User Secrets enabled (`UserSecretsId` set).
- No credentials committed; `appsettings.json` ships an empty connection string.
- Auto-migration + seeding runs on startup except in `Testing` environment.

## 4. User Entity

- `Id` (Guid PK), `FullName`, `Username` (unique), `Email` (unique, nullable), `PasswordHash`, `Role` (enum stored as string), `IsActive`, `CreatedAt`, `UpdatedAt`.

## 5. Authentication and Authorization

- Login: `POST /api/v1/auth/login` (also `/api/auth/login`).
- Change password: `POST /api/v1/auth/change-password`.
- JWT: HS256, issuer/audience/expiry validated, claims include user id + role.
- Roles: Administrator, Manager, Cashier, InventoryStaff.
- Server-side `[Authorize(Roles = ...)]` on controllers.

## 6. Administrator Seeding

- Config keys: `SeedAdmin:Username`, `SeedAdmin:Password`, `SeedAdmin:Email`, `SeedAdmin:FullName`.
- Default dev password `Admin@12345` (logged as warning, never printed).
- Idempotent: skips if an Administrator already exists.

## 7. Migration Status

- `InitialCreate` – Users table.
- `AddFullNameToUser` – FullName column.
- Remote application pending (Supabase credentials not available in this environment).

## 8. API Endpoints

- `POST /api/v1/auth/login`
- `POST /api/v1/auth/change-password`
- `GET/POST/PUT/PATCH /api/v1/users...` (Administrator only)
- `GET /health`, `GET /api/health`, `GET /api/v1/health`, `GET /api/health/database`, `GET /api/v1/health/database`
- Swagger UI at `/swagger` in Development.

## 9. Environment Variables

- `ConnectionStrings__DefaultConnection` or `DATABASE_URL`
- `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`, `Jwt__ExpiresHours`
- `SeedAdmin__Username`, `SeedAdmin__Password`, `SeedAdmin__Email`, `SeedAdmin__FullName`
- `Cors__AllowedOrigins__0`, ...

## 10. Build and Test Results

- Build: succeeded, 0 errors.
- Tests: 10 passed, 0 failed (password hashing, login success/failure, inactive login, JWT-protected access, RBAC, health).

## 11. C# Concepts Covered

- Classes/objects, properties/constructors, interfaces, dependency injection, async/await, exception handling, EF Core DbContext, LINQ, password hashing, authentication/authorization, DTOs and validation.

## 12. Known Issues / Remaining

- Remote Supabase migration not applied (credentials unavailable).
- Manager/Cashier/InventoryStaff permission matrix enforced only on users endpoint so far; broader endpoints come in later phases.
- No refresh tokens (not implemented).
- Health check reports Unhealthy without a reachable database.

## 13. Recommended Next Phase

Phase 3 – Core Domain (Products, Categories, Customers). Do not begin until explicitly authorized.