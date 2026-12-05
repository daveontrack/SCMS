# SCMS Phase 8 – Audit Logs, Security & Backend Finalization: Implementation Plan

Status: PLAN ONLY. No source code, migration, or database changes made.

## 1. Executive summary
Phases 1–7 are complete and verified. Baseline: build 0 errors, 111 tests passed, 0 failed. Gaps identified: no audit logging entity/service; JWT has dev-only fallback and weak default admin password; several endpoints use only [Authorize] without role restriction; no rate limiting, security headers, or global exception middleware; no request correlation ID; timezone handling implicit (UTC). This plan proposes incremental hardening without breaking existing functionality.

## 2. Existing backend architecture
- Monolithic ASP.NET Core 8 API, EF Core 8 + Npgsql, JWT auth, RBAC.
- Services: Auth, User, Category, Product, Customer, Supplier, Inventory, Purchase, Sale, Report.
- Controllers: Auth, Users, Categories, Products, Customers, Suppliers, Inventory, Purchases, Sales, Dashboard, Reports.
- DbContext with configurations and indexes.
- No middleware folder; no audit entity; no exception middleware; no rate limiting.

## 3. Current test/build baseline
- `dotnet build SCMS.sln`: 0 warnings, 0 errors.
- `dotnet test SCMS.sln`: 111 passed, 0 failed, 0 skipped.
- Tests are InMemory (TestWebApplicationFactory) except manual PostgreSQL verification.

## 4. Existing audit logging assessment
No audit logging exists. No AuditLog entity, no service, no middleware. No request correlation ID. No audit table in migrations.

## 5. Audit logging gaps
- No record of login success/failure, user CRUD, role changes, product/category/customer/supplier changes.
- No record of inventory adjustments/reversals, purchase operations, sale checkout/cancellation, payment recording.
- Audit logging must be transaction-aware for critical ops (same transaction).
- Must avoid logging secrets/PII.

## 6. Authentication and JWT security assessment
- JWT key: dev fallback key used if missing in Development; throws in other envs. No minimum length enforcement (HS256 needs >= 16 bytes; recommend >= 32).
- Token lifetime: 8 hours (configurable). No refresh token. Clock skew default 5 min.
- Password hashing: BCrypt. Change password requires current password. No password policy validation.
- Admin seeding: default password "Admin@12345" with warning. No forced change on first login.
- Inactive user rejected at login. No logout/token revocation (stateless JWT).
- Old tokens remain valid after password change (no revocation) — Medium risk.

Findings:
- Critical: None new (dev fallback restricted to Development already).
- High: Weak default admin password fallback; no JWT key minimum length; no password policy.
- Medium: No token revocation after password change; clock skew default.

## 7. Authorization gap analysis
Endpoints using only [Authorize] (any authenticated role) that should be restricted:
- InventoryController.GetStock, GetProductStock, GetMovements, GetMovement (Cashier currently can view; acceptable? Plan: restrict movements to Admin/Manager/InventoryStaff; stock view can remain all roles).
- ProductsController GET (all roles) — acceptable for POS; but product create/update restricted.
- Purchases GET (all roles including Cashier) — plan allows cashier view; OK.
- Sales GET payments (InventoryStaff can view) — OK.
- Dashboard summary (all roles) — OK.
Gaps:
- ProductsController create/update: [Authorize(Roles=Admin,Manager,InventoryStaff)] but InventoryStaff can create products (maybe should be Admin/Manager). Plan: restrict product create/update/delete to Admin/Manager.
- Categories create/update: InventoryStaff can modify categories — restrict to Admin/Manager.
- Suppliers: InventoryStaff can manage suppliers — restrict to Admin/Manager.
- Customers: Cashier can create customers (OK for POS), update restricted to Admin/Manager (already).
- Inventory adjustments: InventoryStaff allowed (OK).
- No ownership checks (e.g., cashier editing own sale) — sales only editable while Draft by any authorized role; acceptable.

## 8. Database integrity assessment
- Foreign keys and restrict/cascade configured.
- Numeric precision correct (18,2 / 18,3).
- Unique constraints on numbers (SaleNumber, PurchaseNumber, ReceivingNumber, Sku, Username, Email).
- Check constraints: none at DB level (validation in app). Plan: optional check constraints for quantities > 0, amounts >= 0 (additive migration).
- Stock ledger integrity: reconciliation exists. Movements immutable (no update endpoints). 
- Historical snapshots: SaleItem stores price/cost/product name. PurchaseOrderItem stores unit cost.
- Cancellation uses reversal movements for sales; purchase cancellation blocked if received.
- Audit history protection: none yet (no audit table).

## 9. API security assessment
- No global exception handler (errors may leak stack traces in Development; production returns generic 500). Plan: add ProblemDetails middleware.
- No rate limiting on auth endpoints. Plan: add rate limiter (ASP.NET Core built-in) for login.
- No security headers (HSTS via UseHttpsRedirection only). Plan: add middleware for X-Content-Type-Options, X-Frame-Options, Referrer-Policy.
- Swagger exposed only in Development (good).
- CORS configured via config with localhost defaults.
- HTTPS redirection enabled.
- Pagination limits enforced (max 100) in services.
- No request size limits beyond defaults.
- Input validation via DataAnnotations + ModelState.
- No API versioning beyond route prefix.

## 10. Date/time consistency assessment
- Persisted timestamps use timestamptz (UTC).
- Services convert Unspecified inputs to UTC.
- Reporting uses UTC dates; Ethiopian business date (Africa/Addis_Ababa, UTC+3) not applied. Plan: document and optionally add configurable reporting timezone; default UTC with note. Recommend implementing timezone-aware date boundaries using TimeZoneInfo ("Africa/Addis_Ababa") for daily reports in future (Phase 8.4), keeping persisted UTC.

## 11. Identified vulnerabilities and severity
Critical:
- None.

High:
- H1: Weak default admin password fallback (Admin@12345) in DbSeeder.
- H2: No JWT key minimum length enforcement.
- H3: No audit logging (accountability gap).
- H4: No rate limiting on login (brute force).
Medium:
- M1: Inventory/category/supplier management accessible to InventoryStaff (should be Admin/Manager).
- M2: Old JWTs remain valid after password change.
- M3: No global exception handler / ProblemDetails.
- M4: No security headers.
- M5: ProductsController GET movements exposes performedBy filter to all roles (minor).
Low:
- L1: No password policy.
- L2: No forced password change on first login.
- L3: No token revocation list.
- L4: Timezone reporting not localized.

## 12. Recommended implementation tasks

Task ID | Priority | Problem | Proposed solution | Files | DB impact | Tests
--- | --- | --- | --- | --- | --- | ---
T8.2-01 | High | No audit logging | Create AuditLog entity + service + middleware/filter; record key actions | New AuditLog.cs, IAuditService, AuditService, AuditMiddleware; controllers/services | Additive migration AuditLogs | Audit tests
T8.2-02 | High | Default admin password | Remove default fallback; require config or fail; add warning | DbSeeder.cs | none | Seed tests
T8.2-03 | High | JWT key length | Enforce >= 32 chars at startup | Program.cs | none | Config tests
T8.3-01 | Medium | Authorization gaps | Restrict category/supplier/product writes to Admin/Manager | Categories/Suppliers/Products controllers | none | Authz tests
T8.3-02 | Medium | Rate limiting | Add rate limiter on /api/auth/login | Program.cs | none | Rate limit tests
T8.3-03 | Medium | Exception handling | Add global exception middleware returning ProblemDetails | New middleware, Program.cs | none | Error tests
T8.3-04 | Medium | Security headers | Add middleware | Program.cs/middleware | none | Header tests
T8.4-01 | Medium | DB check constraints | Additive migration for quantity/amount checks | Migration | schema | Constraint tests
T8.4-02 | Low | Timezone reporting | Document + optional config | Docs/config | none | Report tests
T8.5-01 | High | Audit transaction consistency | Ensure audit writes in same transaction for critical ops | Services | none | Integration tests

## 13. Exact files likely to be created or modified
Created:
- backend/SCMS.Api/Models/AuditLog.cs
- backend/SCMS.Api/Services/IAuditService.cs, AuditService.cs
- backend/SCMS.Api/Middleware/AuditMiddleware.cs (or action filter)
- backend/SCMS.Api/Middleware/ExceptionMiddleware.cs
- backend/SCMS.Api/Middleware/SecurityHeadersMiddleware.cs
- docs/phase-8-audit-security-report.md (later)
Modified:
- Program.cs (rate limiting, middleware, key length)
- DbSeeder.cs (password fallback)
- Controllers (authorization attributes, audit calls)
- Services (audit integration)
- AppDbContext (AuditLog DbSet/config)
- Migrations (AuditLogs, optional checks)

## 14. Proposed database migration changes
- AddAuditLogs: table AuditLogs (Id, UserId, Username, Action, EntityType, EntityId, Timestamp (UTC), Metadata (jsonb/text), Success, RequestId, IpAddress).
- Optional AddIntegrityChecks: check constraints on SaleItems.Quantity > 0, Payments.Amount > 0, PurchaseOrderItems.OrderedQuantity > 0, StockMovements etc. Only if justified.

## 15. Required automated tests
- Audit log creation on login success/failure, CRUD operations.
- Authorization: role-based access for restricted endpoints.
- Rate limiting behavior (maybe skip in tests).
- Exception middleware returns ProblemDetails.
- JWT key length enforcement (startup).
- DB constraints (PostgreSQL integration).
- Regression: all 111 existing tests.

## 16. PostgreSQL verification plan
- Verify audit table inserts within transaction rollback.
- Verify check constraints reject invalid data.
- Verify indexes on AuditLogs (Timestamp, UserId, EntityType).
- No destructive tests.

## 17. Documentation updates
- docs/phase-8-implementation-plan.md (this file)
- docs/phase-8-audit-security-report.md (after implementation)
- Update README security notes.

## 18. Implementation sequence
- 8.1 Readiness inspection and planning (this document).
- 8.2 Audit logging implementation and verification.
- 8.3 Authentication and JWT hardening.
- 8.4 Authorization and API security hardening.
- 8.5 Database and financial integrity review.
- 8.6 Regression testing and PostgreSQL verification.
- 8.7 Final backend readiness audit.

## 19. Risks and rollback considerations
- Audit logging in same transaction may affect performance; keep metadata small.
- Rate limiting may affect automated tests; configure high limits in Testing environment.
- Authorization changes may break existing tests that use InventoryStaff for product/category/supplier operations; update tests accordingly (not weaken, adjust roles).
- Migration rollback: Down() drops AuditLogs table (acceptable for new table).

## 20. Completion criteria
- Audit logging implemented and verified.
- JWT key length enforced; default admin password removed.
- Authorization gaps closed.
- Rate limiting and security headers in place.
- Exception handling standardized.
- Regression tests pass.
- Documentation complete.

---

## A. Inspection summary
Inspected: solution structure, Program.cs, AuthService, DbSeeder, controllers/authorization attributes, InventoryController, appsettings.json, migrations list, test baseline. Not inspected: every service line-by-line (spot-checked), frontend (none exists).

## B. Baseline results
- Build: 0 errors, 0 warnings.
- Tests: 111 passed, 0 failed, 0 skipped.

## C. Critical findings
No Critical. High: H1–H4 (default admin password, JWT key length, no audit logging, no rate limiting). Medium: M1–M5. Low: L1–L4.

## D. Implementation plan
Subphases 8.2–8.7 as above, starting with audit logging and auth hardening.

## E. Files
Created: docs/phase-8-implementation-plan.md only. No source code modified. No migration created or applied. No Supabase changes. No secrets exposed.

## F. Approval request
Stop and wait for approval before implementing Phase 8.2 or any other implementation task.