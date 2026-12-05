# Sales and Customer Management System (SCMS)

## Project Introduction

SCMS is a Sales and Customer Management System built for a single-branch Ethiopian supermarket or retail shop. The system supports day-to-day retail operations such as product and inventory management, customer management, sales and checkout, purchasing, payments, and reporting. All monetary values are recorded in Ethiopian Birr (ETB).

This repository is currently in **Phase 1 – Project Foundation and Overview**. No production application code has been generated yet. The work completed so far is documentation and project scaffolding only.

## Business Scope

- Single-branch Ethiopian supermarket / retail shop.
- Currency: Ethiopian Birr (ETB).
- User roles: Administrator, Manager, Cashier, Inventory Staff.
- Employee accounts are created and managed by the Administrator.
- Basic stock management.
- Payment methods: Cash, Bank Transfer, Telebirr, Chapa.
- Initial interface language: English.

## Technology Stack

| Layer | Technology |
| --- | --- |
| Frontend | React |
| Backend | ASP.NET Core Web API |
| Programming language | C# |
| Database | PostgreSQL hosted on Supabase |
| ORM | Entity Framework Core |
| PostgreSQL provider | Npgsql |
| API style | REST |
| Frontend communication | HTTP/HTTPS and JSON |
| Development environment | Windows |
| AI development environment | Google Antigravity |

## Project Structure

```
retail/
├── docs/          # Phase 1 documentation
├── backend/       # Future ASP.NET Core Web API (placeholder)
├── frontend/      # Future React application (placeholder)
├── database/      # Future database scripts/migrations (placeholder)
├── tests/         # Future test projects (placeholder)
├── .gitignore
└── README.md
```

## Documentation

All Phase 1 documents are located in the `docs/` directory:

1. [01-project-overview.md](docs/01-project-overview.md)
2. [02-business-requirements.md](docs/02-business-requirements.md)
3. [03-functional-requirements.md](docs/03-functional-requirements.md)
4. [04-non-functional-requirements.md](docs/04-non-functional-requirements.md)
5. [05-user-roles-permissions.md](docs/05-user-roles-permissions.md)
6. [06-system-architecture.md](docs/06-system-architecture.md)
7. [07-database-design-overview.md](docs/07-database-design-overview.md)
8. [08-business-workflows.md](docs/08-business-workflows.md)
9. [09-api-design-overview.md](docs/09-api-design-overview.md)
10. [10-frontend-design-overview.md](docs/10-frontend-design-overview.md)
11. [11-security-standards.md](docs/11-security-standards.md)
12. [12-development-roadmap.md](docs/12-development-roadmap.md)
13. [13-glossary.md](docs/13-glossary.md)

## Future Setup Instructions

Setup instructions for the backend, frontend, and database will be added in later phases once the applications are generated. Expected future steps include:

- Install .NET SDK and create the ASP.NET Core Web API project under `backend/`.
- Install Node.js and create the React application under `frontend/`.
- Configure the Supabase PostgreSQL connection string and Entity Framework Core migrations under `database/`.
- Configure environment variables and secrets securely (never commit secrets).
- Run database migrations and seed initial data (Administrator account, payment methods).
- Start the backend API and frontend dev server.

## Status

- Phase 1 (Project Foundation and Overview): Complete (documentation and scaffolding).
- Phase 2 (Backend Foundation): Implemented (ASP.NET Core Web API, EF Core + Npgsql, JWT auth, RBAC, initial migration, admin seed, health check).
- Phase 3 (Core Master Data): Implemented (Category, Product, Customer, Supplier modules; 61 tests passing).
- Phase 4.2 (Inventory Management): Implemented (StockMovement ledger, cached CurrentStock, low-stock, reconciliation; 79 tests passing).

## Backend Setup (Phase 2)

```bash
cd backend
# Configure secrets (example)
dotnet user-secrets --project SCMS.Api set "ConnectionStrings:DefaultConnection" "Host=...;Database=...;Username=...;Password=..."
dotnet user-secrets --project SCMS.Api set "Jwt:Key" "<at-least-32-char-secret>"
dotnet user-secrets --project SCMS.Api set "SeedAdmin:Password" "<strong-password>"

# Build and test
dotnet build SCMS.sln
cd tests/SCMS.Tests && dotnet test

# Run API
cd ../../SCMS.Api && dotnet run
```

- Swagger: http://localhost:5225/swagger
- Health: http://localhost:5225/health

## License

To be defined.
