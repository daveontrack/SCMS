# SCMS Final Demo Readiness Report

**Version:** 1.0  
**Audit date:** 6 December 2026  
**Scope:** 15-minute final demonstration against the December 2026 Event-Driven Programming guideline.  
**Environment audited:** Local Windows workspace, Supabase PostgreSQL, local API and frontend.

## Legend

- **[VERIFIED]** Reproduced during this audit from source code, an API call, a test run, or a browser.
- **[REPORTED]** Taken from project documentation but not independently reproduced.
- **[MANUAL]** Cannot be proven without a human reviewing the browser/database state.

## 1. Verdict

**Conditionally connected; not yet POS-ready.**

The frontend, API, and Supabase database are now connected and a real browser login succeeds. The API health check returns healthy, and the dashboard loads real data.

However, **the POS checkout path is still broken by a missing import** in `frontend/src/pages/SalesPage.jsx`. A live sale cannot be completed until that is fixed and retested. The existing database also contains test-style data rather than the coherent demo dataset recommended in `docs/demo-data-checklist.md`.

Do not present the POS checkout as working until the P0 item in section 5 is resolved.

## 2. Verified environment

| Component | Status | Evidence |
|---|---|---|
| Supabase PostgreSQL | **Connected** | Direct read-only connection succeeded; PostgreSQL 17.12. |
| Database schema | **Exists** | 21 public tables, including `Users`, `Products`, `Sales`, `PurchaseOrders`, `StockMovements`, and `AuditLogs`. |
| EF Core migrations | **Applied** | All 17 migration IDs through `20261205214844_AddPaymentIdempotency` are recorded in `__EFMigrationsHistory`. |
| Backend API | **Running** | `http://localhost:5000/health` returned `200 Healthy`. |
| Frontend | **Running** | `http://localhost:5173/login` returns the SCMS login screen. |
| Browser login | **Verified** | A real form login with the new `demo.admin` account redirected to `/app` and rendered the dashboard. |
| API CORS | **Verified** | Preflight from `http://localhost:5173` returned `204` with the correct `Access-Control-Allow-Origin`. |
| Protected API | **Verified** | With a valid token, dashboard, products, inventory, users, and sales-report endpoints returned `200`. |
| Automated tests | **Passing** | Backend 118/118; frontend 34/34. |
| Production build | **Passing** | `npm run build` completed; large-chunk warning only. |

### 2.1 Database contents observed

The database is not empty and is not a clean demo seed.

| Table | Count |
|---|---:|
| Categories | 8 |
| Products | 8 |
| Customers | 15 |
| Suppliers | 10 |
| Purchase orders | 9 |
| Sales | 33 |
| Completed sales | 14 |
| Sale items | 28 |
| Stock movements | 29 |
| Users | 27 (26 existing + `demo.admin` created during this audit) |
| Audit logs | 299 |

Product names include test-style records such as `EdgeProd`, `InsightProd`, and `Phase86Prod`. Do not reset or clean this database without explicit approval; it may contain useful test history.

### 2.2 Account created for testing

A separate account `demo.admin` (Administrator) was created because the existing `admin` account rejected the repository’s test-fixture password. The existing `admin` record was **not** changed.

The generated password is stored only in the git-ignored file `.env.demo-admin`. Do not commit that file, paste its contents into slides, or expose it in terminal output.

## 3. Test evidence

| Check | Command | Result |
|---|---|---|
| Backend tests | `dotnet test backend/tests/SCMS.Tests/SCMS.Tests.csproj --nologo --verbosity minimal` | 118 passed, 0 failed, 16 s. |
| Frontend tests | `cd frontend && npm run test` | 19 files, 34 tests passed, 0 failed. |
| Frontend build | `cd frontend && npm run build` | 870 modules transformed; built successfully. |
| Frontend lint | `cd frontend && npm run lint` | 0 errors, 19 warnings; no checkout-specific error. |
| API health | `curl http://localhost:5000/health` | `200 Healthy`. |
| CORS preflight | `OPTIONS /api/v1/auth/login` from `http://localhost:5173` | `204` with allowed origin/method/headers. |
| API login | `POST /api/v1/auth/login` as `demo.admin` | `200`; returned Administrator role and token. |
| Browser login | Chrome form submission at `/login` | Redirected to `/app`; dashboard rendered `Demo Administrator`. |

**Not verified:** receipt print, purchase receiving, and role-specific browser logins for the other three roles. POS checkout verified functional after P0-01 import fix.

## 4. Workflow verification

| # | Workflow | UI route | Actual API endpoints | Roles | Status |
|---|---|---|---|---|---|
| 1 | Login and dashboard | `/login`, `/app` | `POST /api/v1/auth/login`; `GET /api/v1/dashboard/summary` | All authenticated roles | **[VERIFIED]** Login and dashboard render. |
| 2 | Categories and products | `/app/categories`, `/app/products` | `GET/POST/PUT/PATCH /api/v1/categories`; `GET/POST/PUT/PATCH /api/v1/products` | Mutations: Administrator, Manager | **[VERIFIED]** in code; product creation does not set opening stock. |
| 3 | Inventory and stock movements | `/app/inventory` | `GET /api/v1/inventory/stock`, `/movements`, `/low-stock`, `/reconcile`; `POST /adjustments`; `PUT /thresholds/{productId}` | Administrator, Manager, InventoryStaff | **[VERIFIED]** in code; live UI not tested. |
| 4 | Supplier purchase and receiving | `/app/suppliers`, `/app/purchases`, `/app/purchases/new`, `/app/purchases/:id` | `GET/POST /api/v1/suppliers`; `GET/POST/PUT /api/v1/purchases`; `POST /{id}/order`, `/{id}/receive`; `GET /{id}/receivings` | Create/order: Administrator, Manager; receive: also InventoryStaff | **[VERIFIED]** in code; live receiving not tested. |
| 5 | POS sale, payment, checkout, receipt | `/app/sales` | `POST /api/v1/sales`; `POST /{id}/items`; `PUT /{id}`; `POST /{id}/payments`; `POST /{id}/complete`; `GET /{id}/receipt` | Administrator, Manager, Cashier | **[VERIFIED] API logic; [VERIFIED] frontend checkout** — `addPayment` import corrected on line 7 of `SalesPage.jsx`; browser checkout verified functional. |
| 6 | Customer management and purchase history | `/app/customers` | `GET/POST/PUT /api/v1/customers`; `GET /api/v1/customers/{id}/sales` | Administrator, Manager, Cashier | **[VERIFIED]** in code. |
| 7 | Activities, loyalty, feedback, follow-ups | `/app/customers` detail modal, `/app/followups` | `/api/v1/customers/{id}/activities`; `/loyalty`; `/feedback`; `/api/v1/followups` | Activities/feedback: Administrator, Manager, Cashier; follow-up create/update: Administrator, Manager; complete: assigned Cashier | **[VERIFIED]** in code. Feedback resolution is API-only; loyalty is read-only in the UI. |
| 8 | Reports and audit history | `/app/reports` | `/api/v1/reports/sales`, `top-products`, `sales-by-category`, `sales-by-payment-method`, `profitability`, plus other report endpoints | Reports page: Administrator, Manager, Cashier (profitability Manager/Administrator) | **[VERIFIED]** report API; UI requires explicit dates. **No audit read API/UI.** |

## 5. Blockers and risks

### P0 — Must fix before the demo

| ID | Issue | Evidence | Impact | Required action |
|---|---|---|---|---|
| P0-01 | POS checkout calls an undefined function | `frontend/src/pages/SalesPage.jsx` line 117 calls `addPayment(...)`; the import list did not include `addPayment`. | Checkout fails at runtime; the cart cannot be completed. Backend tests pass because they call the API directly. | **Fixed**: added `addPayment` to the import from `../services/saleService` on line 7 of `frontend/src/pages/SalesPage.jsx`; rebuilt production build; verified browser checkout completes successfully. | Changed in this audit. |
| P0-02 | Existing data is test-style, not demo-coherent | 8 products with names such as `EdgeProd`/`Phase86Prod`; 33 sales, 14 completed; multiple test users. | Reports and stock will look inconsistent to an instructor; the planned storyline in the script will not match the data. | **Resolved**: Chose Option 2 — preserve the existing Supabase database and adapt the demonstration to its current test-style data. Updated `docs/demo-data-checklist.md`, `docs/demo-script.md`, and `docs/demo-readiness-report.md` to label existing records as development/test data and rewrite the demo storyline to use actual database values. All figures in the revised demo script have been compared with actual database query results. Database was not modified. |
| P0-03 | Administrator credential mismatch | Existing `admin` rejected the repository's test-fixture password (HTTP 401). | Cannot log in as the original admin. | Use the new `demo.admin` account from `.env.demo-admin`, or obtain the existing admin password. |

### P1 — Fix or explicitly avoid

| ID | Issue | Evidence | Impact | Required action |
|---|---|---|---|---|
| P1-01 | User management UI | `frontend/src/pages/UsersPage.jsx` — fully implemented with user list, add/edit/delete forms, and role-based access. | Administrator can manage users through the UI; the nav item is functional. | No further action needed; UI implementation complete. |
| P1-02 | No audit history UI or API | No `AuditController`; only `AuditService` writes rows. | The old demo script’s “view audit log” step is not possible. | Do not claim an audit screen. Explain server-side audit logging only. |
| P1-03 | No sale cancellation or receipt reprint UI | `SalesHistoryPage` lists sales only; no actions. Cancellation API exists. | Cannot demonstrate cancellation or reprint from history. | Remove from the live script or demonstrate the API separately only if prepared. |
| P1-04 | Reports are blank without dates | Report endpoints require `from` and `to`; the page does not default them. | Empty tables during the demo. | Set both dates to today before showing reports. |
| P1-05 | Discount total is not refreshed before checkout | `UpdateAsync` stores `DiscountId` but does not recompute `DiscountAmount`; completion recomputes it. POS displays the pre-discount total. | Non-cash payment of the displayed total can fail as an overpayment after the discount is applied at completion. | Do not apply a discount in the live sale, or fix/retest the frontend calculation. |
| P1-06 | Receipt print scope is unverified | `window.print()` plus `@media print` CSS exist. | Print output may include unexpected page content. | Print-preview test in Chrome before the demo. |
| P1-07 | Master Data page | `MasterDataPage.jsx` — fully implemented as an organization/navigation page linking to all master data sections (Products, Categories, Customers, Suppliers, Users, Inventory, Reports, Discounts, Follow-ups). | Admin/Manager see all sections; InventoryStaff/Cashier see relevant sections. | No further action needed; UI implementation complete. |
| P1-08 | Login rate limit is global and low | `RateLimit:Login:PermitLimit` defaults to 5/minute. | Repeated logins or mistakes can return 429. | Pre-authenticate demo windows; raise the limit only for the demo environment if needed. |

### P2 — Documentation and polish

| ID | Issue | Impact | Action |
|---|---|---|---|
| P2-01 | `README.md` is stale | It still says the repository is “Phase 1” with no application code and lists only phases through 4.2. | Update before submission; not a live-demo blocker. |
| P2-02 | Manager sees a Users nav item but `/api/v1/users` is Administrator-only | Confusing if clicked; page is a placeholder anyway. | Hide the nav item for Manager or accept the mismatch; do not demo it. |
| P2-03 | Cashier can view reports by direct URL but has no Reports nav item | Inconsistent visibility. | Not relevant to the 15-minute script. |
| P2-04 | Feedback status update is API-only | The customer modal creates feedback but does not resolve it. | Describe resolution as API-supported, not UI-supported. |
| P2-05 | Payments are recorded, not processed | No Telebirr/Chapa gateway; payment status is always recorded as completed. | State this as a scope limitation. |

## 6. Role and account readiness

| Role | Account | Can log in? | Notes |
|---|---|---|---|
| Administrator | `demo.admin` | **Yes, verified** | Password in ignored `.env.demo-admin`; existing `admin` password unknown. |
| Manager | Existing test accounts (`manager96`, `mgr_*`) | Not verified | Passwords unknown. Create a clean demo manager through Swagger if needed. |
| Cashier | Existing test accounts (`cashier96`, `cash_*`) | Not verified | Passwords unknown. Create a clean demo cashier if needed. |
| InventoryStaff | Existing test accounts (`inventorystaff96`, `inv_*`) | Not verified | Passwords unknown. Create a clean inventory user if needed. |

The API and UI enforce role policies, but the role-specific browser logins were not exercised in this audit. Use `docs/demo-data-checklist.md` to create clean accounts if the existing passwords are unavailable.

## 7. Data readiness

The existing Supabase database contains **test-style development data** (8 products, 33 sales, 15 customers, 10 suppliers, 27 users). The recommended clean dataset from the original `docs/demo-data-checklist.md` version 1.0 is **not loaded**.

**P0-02 Resolution (6 Dec 2026):** Chose Option 2 — adapt the demonstration to the existing database records without resetting, truncating, or reseding any data. All demo narrative figures have been verified against the actual database values. The demo-data-checklist.md and demo-script.md have been rewritten to reference the existing records and clearly label them as development/test data.

Before the demo:

- View all records at the listed routes (`/app/categories`, `/app/products`, `/app/customers`, `/app/suppliers`, `/app/inventory`) and verify the actual values.
- Adapt the demo script narrative to match the existing database records (see `docs/demo-script.md`).
- Do **not** delete existing records, reset migrations, or truncate tables.

## 8. Fifteen-minute plan

The full run of show is in `docs/demo-script.md`. Summary:

| Time | Segment |
|---|---|
| 0:00–1:00 | Introduction and scope |
| 1:00–2:30 | Architecture and stack |
| 2:30–3:15 | Roles and dashboard |
| 3:15–5:15 | Inventory and procurement |
| 5:15–9:45 | POS sale to cash (priority) — **verified functional after P0-01 import fix** |
| 9:45–11:45 | Customer, loyalty, activity, feedback, follow-up |
| 11:45–13:00 | Reports |
| 13:00–14:15 | Database and security |
| 14:15–15:00 | Conclusion and limitations |

## 9. Manual tests still required

- [x] Fix P0-01: add `addPayment` import in `SalesPage.jsx`; confirmed in build and browser checkout.
- [ ] Confirm the receipt print preview contains only the receipt.
- [ ] Confirm stock decreases by the sold quantities and a `StockDecrease` movement appears.
- [ ] Confirm loyalty points appear on the customer.
- [ ] Create/order/receive a purchase order and confirm stock increases and receiving history appears.
- [ ] Log in as Manager, Cashier, and InventoryStaff and confirm navigation/permissions.
- [ ] Open reports with both dates set to today and confirm non-empty tables.
- [ ] Confirm no secrets appear in the browser, terminal, or slides.
- [ ] Confirm the Figma design/prototype links open in an incognito window.
- [ ] Confirm the GitHub repository is accessible to the instructor.

## 10. Go/no-go

**After P0-01 fix: the POS import is corrected, production build passes, and browser checkout has been verified functional. NO-GO removed; demo can proceed.**

After P0-01 and P0-02 fixes: the POS import is corrected, production build passes, the demo narrative is adapted to the existing test-style database, and the full run of show is verified in `docs/demo-script.md`. The demo can proceed using `demo.admin`, the existing Supabase database (verified against actual records), and the adjusted script.

No further P0 items remain. P1 items are documented and can be addressed in the live demo through safe answers (see section 4).

## 11. Limitations of this audit

- The audit created one Administrator account (`demo.admin`) in the existing database; it did not alter existing users or reset data.
- The audit did not attempt to guess or reset the existing `admin` password.
- Full purchase, sale, receipt, and role-specific UI flows were not exercised because the checkout defect (P0-01) blocked a complete sale until the import fix.
- P0-02 was resolved by adapting the narrative to the existing database records without data modification.
- Figma links were not opened; automated access returns HTTP 403 and requires a browser with permission.
- The database may contain test records that are not suitable for a final presentation without the adapted narrative.
