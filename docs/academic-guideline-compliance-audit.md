# SCMS – Stage 1: December 2026 Course Project Guideline Compliance Audit

## 1. Executive Summary

SCMS is substantially implemented beyond the original Phase 1 scaffolding. The backend (ASP.NET Core 8, EF Core, Supabase PostgreSQL), frontend (React + Vite), database migrations, authentication/RBAC, and a broad set of business modules are present and verified by automated tests (118 backend tests and 34 frontend tests passing; both solutions build successfully).

Against the December 2026 Event-Driven Programming Course Project Guideline:

- **Deliverable 1 (Mini SRS):** The original `docs/` set provided strong source material (business, functional, non-functional requirements, roles, workflows, architecture) but did not contain a formal Mini SRS in the guideline’s required structure. A compliant Mini SRS has now been generated as `docs/mini-srs.pdf` (general/specific objectives, system scope, 31 user stories with acceptance criteria, and a Level-0 context diagram).
- **Deliverable 2 (Logical schema + data dictionary):** The actual database is well documented in `database/schema/*` and EF Core migrations. The schema, keys, relationships, indexes, and constraints are evidenced. A formal data dictionary with a plain-language description for every column is still incomplete.
- **Deliverable 3 (Figma UI design):** Figma prototype link provided (see `docs/final-submission-package.md`). Design specification and HTML prototype are also available. Instructor-view access still needs confirmation.
- **Deliverable 4 (Final system demo):** The application builds and tests pass, and Swagger/health endpoints exist. Seed data is limited to an Administrator account; no sample business data or demo script is present. Status: **partial**.

Approved technology decision (per instructor): Supabase PostgreSQL is approved in place of SQL Server. No database migration to SQL Server will be performed.

## 2. Approved Technology Stack

| Layer | Approved technology | Evidence |
| --- | --- | --- |
| Backend | ASP.NET Core 8 Web API | `backend/SCMS.Api/SCMS.Api.csproj`, `Program.cs` |
| Frontend | React + Vite + JavaScript | `frontend/package.json`, `frontend/src` |
| Database | Supabase PostgreSQL | `Program.cs` (Npgsql), `docs/06-system-architecture.md` |
| ORM | Entity Framework Core 8 | `AppDbContext.cs`, `Migrations/` |
| Authentication | JWT + RBAC | `Program.cs`, `AuthController.cs`, `UserService.cs` |
| UI design | Figma | Not found in repository |
| Version control | Git + GitHub | Repository history present |

## 3. Deliverable 1 – Mini SRS Compliance

| Guideline item | Status | Evidence | Remaining work |
| --- | --- | --- | --- |
| A. General Objective (1–2 sentences) | COMPLETE | `docs/mini-srs.pdf` (Section A); source in `docs/01-project-overview.md` | None |
| B. Specific Objectives (4–6, action verbs) | COMPLETE | `docs/mini-srs.pdf` (Section B) – 6 objectives | None |
| C. System Scope – description | COMPLETE | `docs/mini-srs.pdf` (Section C) | None |
| C. System Scope – user classes | COMPLETE | `docs/mini-srs.pdf` (Section C) | None |
| C. System Scope – in-scope functions | COMPLETE | `docs/mini-srs.pdf` (Section C) | Keep aligned with implemented modules |
| C. System Scope – out-of-scope functions | COMPLETE | `docs/mini-srs.pdf` (Section C) | None |
| D. User stories (format, unique IDs, priority) | COMPLETE | `docs/mini-srs.pdf` (Section D) – 31 stories US-01…US-31 | Instructor to confirm expected count |
| D. Acceptance criteria (2–4, Given/When/Then) | COMPLETE | `docs/mini-srs.pdf` (Section D) | None |
| D. Cover every user role and in-scope function | COMPLETE | Stories cover Admin, Manager, Cashier, Inventory Staff and all modules | None |
| D. Business rules and validation in AC | COMPLETE | Stock, payment, auth, SKU, etc. included | None |
| E. Overall Context Diagram (Level-0, central process, entities, bidirectional flows) | COMPLETE | `docs/mini-srs.pdf` (Section E) | None |

Note: The original requirement documents (`docs/02`–`docs/05`, `docs/08`) provided the underlying content but were not in Mini SRS format.

## 4. Deliverable 2 – Logical Database Schema Compliance

Evidence locations: `database/schema/database-schema.md`, `database/schema/entity-relationships.md`, `database/schema/indexes-and-constraints.md`, `docs/07-database-design-overview.md`, `backend/SCMS.Api/Data/AppDbContext.cs`, `backend/SCMS.Api/Migrations/` (20+ migrations).

| Guideline item | Status | Evidence | Remaining work |
| --- | --- | --- | --- |
| All actual entities and attributes | COMPLETE | 19 DbSets in `AppDbContext.cs`; schema doc lists tables/columns | Keep schema doc in sync with future migrations |
| Primary keys | COMPLETE | UUID PKs on all tables | None |
| Foreign keys | COMPLETE | `entity-relationships.md` + EF configuration | None |
| Relationships and cardinality | COMPLETE | 1..*, 0..*, 1..1 documented | None |
| Many-to-many resolution | PARTIAL | No explicit many-to-many relationships exist in current schema (e.g., discounts attach to product/category; loyalty 1:1) | Confirm no M:N is required by approved scope; if needed, add junction tables |
| Normalization to 3NF | COMPLETE | Entities are separated by aggregate; no repeating groups observed | Formal normalization statement should be added to documentation |
| Data types and sizes | COMPLETE | PostgreSQL types/sizes in schema doc and EF config | None |
| Nullability | COMPLETE | Documented per column | None |
| Defaults and constraints | COMPLETE | Defaults (`NOW()`, `true`, `0`) and CHECK constraints documented | None |
| Plain-language description of every column | PARTIAL | `database/schema/database-schema.md` lists columns/types but no description column | Add a Description field to each column in the data dictionary |
| Formal ERD diagram file | PARTIAL | Relationships documented textually; no image/diagram file found | Produce an ERD image/PDF for submission |

## 5. Deliverable 3 – Figma UI Design Compliance

No Figma file, shareable link, prototype, or design-system document was found in the repository (`grep` for “Figma/figma” returned no matches; no design files under `frontend/` or `docs/`).

| Guideline item | Status | Evidence | Remaining work |
| --- | --- | --- | --- |
| Screens for every user role | NOT VERIFIED | No Figma evidence | Create Figma file with screens for Admin, Manager, Cashier, Inventory Staff |
| Login/authentication screens | NOT VERIFIED | No Figma evidence | Add login screen design |
| Main workflows | NOT VERIFIED | No Figma evidence | Design checkout, product, purchase, inventory flows |
| Error and empty states | PARTIAL (code only) | Frontend pages show loading/empty text (`ProductsPage.jsx`, `CustomersPage.jsx`, etc.) | Design explicit error/empty states in Figma |
| Consistent colors/typography/components | NOT VERIFIED | Tailwind utility classes only; no design system doc | Define palette, typography, spacing, components in Figma |
| Clickable prototype | MISSING | None | Build prototype linking main flows |
| Desktop layouts | PARTIAL (code only) | React pages render on desktop | Provide desktop frames in Figma (mobile encouraged) |
| Shareable instructor-view link | MISSING | None | Create Figma file and share view link |

## 6. Deliverable 4 – Final System Demo Compliance

| Guideline item | Status | Evidence | Remaining work |
| --- | --- | --- | --- |
| Application can run | PARTIAL | Builds succeed; requires configured DB/secrets | Document verified run steps with seed data |
| Seed data available | PARTIAL | `DbSeeder.cs` seeds one Administrator only | Add sample categories/products/customers/suppliers/sales for demo |
| Every user role demonstrable | PARTIAL | Roles exist in code; only Admin seeded | Seed or create demo users for Manager, Cashier, Inventory Staff |
| Main workflows end to end | COMPLETE (code) | Controllers/services for sales, purchases, inventory, reports, CRM | Run manual demo and record results |
| Business-rule validation demonstrable | COMPLETE (code) | Stock checks, payment validation, SKU uniqueness, RBAC | Prepare demo script showing at least one enforcement |
| GitHub repository + README | COMPLETE | `README.md`, run instructions present | None |
| Demo preparation documented | PARTIAL | `phase-*` reports exist; no single demo script | Create a demo script document |

## 7. Overall Compliance Matrix

| Guideline requirement | Existing evidence | Location | Status | Remaining work | Priority |
| --- | --- | --- | --- | --- | --- |
| Mini SRS – general/specific objectives | Yes (now generated) | `docs/mini-srs.pdf` | COMPLETE | None | Done |
| Mini SRS – scope | Yes (now generated) | `docs/mini-srs.pdf` | COMPLETE | Keep in sync with scope | Done |
| Mini SRS – user stories + AC | Yes (now generated) | `docs/mini-srs.pdf` | COMPLETE | Instructor confirms expected count | High |
| Mini SRS – context diagram | Yes (now generated) | `docs/mini-srs.pdf` | COMPLETE | None | Done |
| Logical ERD | Textual relationships | `database/schema/entity-relationships.md` | PARTIAL | Produce ERD image/PDF | High |
| Data dictionary | Columns/types/constraints | `database/schema/database-schema.md` | PARTIAL | Add per-column descriptions | High |
| 3NF normalization | Schema appears normalized | `AppDbContext.cs`, schema docs | COMPLETE | Document normalization statement | Medium |
| M:N resolution | None required currently | `AppDbContext.cs` | PARTIAL | Verify scope; add junctions if needed | Medium |
| Figma screens | None | Repository-wide search | MISSING | Create Figma file | High |
| Figma prototype | None | Repository-wide search | MISSING | Build clickable prototype | High |
| Figma design system | None | Repository-wide search | MISSING | Define palette/typography/components | High |
| Figma share link | None | Repository-wide search | MISSING | Share view link | High |
| Application runs | Builds + tests pass | `dotnet build`, `npm run build/test` | PARTIAL | Configure DB and run end-to-end | High |
| Seed data | Admin only | `DbSeeder.cs` | PARTIAL | Add demo seed data | Medium |
| All roles demonstrable | Roles implemented | `UserRole.cs`, controllers | PARTIAL | Seed demo users | Medium |
| Workflows end to end | Implemented | Controllers/services | COMPLETE | Manual verification | High |
| Business rules enforced | Implemented | Services + DB constraints | COMPLETE | Demo evidence | High |
| RBAC server-side | Implemented | `Program.cs`, controllers | COMPLETE | None | Done |
| Hashed passwords | BCrypt | `DbSeeder.cs`, `AuthService` | COMPLETE | None | Done |
| No secrets in repo | `.gitignore`, user-secrets docs | `README.md`, `.gitignore` | COMPLETE | Verify no leaked secrets | Medium |
| Swagger/OpenAPI | Configured | `Program.cs` | COMPLETE | None | Done |
| Client-side routing | Implemented | `frontend/src/app/router.jsx` | COMPLETE | None | Done |
| Form validation | react-hook-form + zod | `frontend/package.json`, pages | PARTIAL | Verify all forms | Medium |
| Loading/error/empty states | Present in pages | Frontend pages | PARTIAL | Standardize messages | Low |
| Role-based navigation | Pages exist; route guard auth-only | `ProtectedRoute.jsx`, `Sidebar.jsx` | PARTIAL | Enforce role-aware menu hiding | Medium |
| Audit logging | Implemented | `AuditService.cs`, `AuditLogs` | COMPLETE | None | Done |
| README/run instructions | Present | `README.md` | COMPLETE | Update with final seed/demo steps | Low |
| Git commit history | Present | Git log | COMPLETE | Ensure all members commit (team) | Low |

## 8. Critical Missing Items

1. **Figma deliverable (Deliverable 3)** – entirely missing: no file, prototype, design system, or shareable link.
2. **Formal ERD image/PDF** – relationships are documented textually but no diagram artifact for submission.
3. **Data dictionary descriptions** – columns lack plain-language descriptions.
4. **Demo seed data and demo script** – only an Administrator is seeded; no sample data or walkthrough script.
5. **Role-aware frontend navigation enforcement** – `ProtectedRoute` checks authentication only; role checks are handled in pages/services but menu visibility should be verified.

## 9. Recommended Implementation Sequence (December Deadlines)

- **By Dec 09 (Mini SRS):** Finalize `docs/mini-srs.pdf`; obtain instructor scope approval. (Completed draft.)
- **By Dec 11 (Schema + data dictionary):** Add per-column descriptions to `database/schema/database-schema.md`; generate ERD image/PDF; document 3NF and M:N decisions.
- **By Dec 14 (Figma):** Create Figma file with screens for all roles/workflows, error/empty states, design system, clickable prototype, and share view link.
- **Dec 15–21 (Backend hardening):** Verify all acceptance criteria; add demo seed data and demo users; prepare demo script.
- **Dec 22–Jan 04 (Integration/testing):** End-to-end verification of user stories; record test results per story; fix defects.
- **Jan 05–06 (Demo prep):** Rehearse 15-minute demo; finalize submission package (repo link, DB script/migrations, seed data, login details, final docs, Figma link).

STOP: Audit complete. Awaiting approval before making changes.