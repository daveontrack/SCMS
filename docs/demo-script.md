# SCMS Final Demo Script (15 Minutes)

**Version:** 2.1  
**Updated:** 6 December 2026  
**Scope:** Single-branch supermarket, Ethiopian Birr (ETB), four roles.  
**Status:** Conditional. Read the hard gate below before rehearsing.

## Legend

- **[VERIFIED]** Confirmed from source code, routes, endpoints, or an executed check.
- **[MANUAL]** Must be confirmed in a browser against a running API/database.
- **[REPORTED]** Taken from project documentation but not reproduced in this audit.

## Hard gate before rehearsing the POS segment

The current POS page calls `addPayment(...)` at `frontend/src/pages/SalesPage.jsx` line 117, but `addPayment` is not imported from `../services/saleService`. Checkout will fail at runtime with a `ReferenceError`, which the page catches and displays as "Checkout failed."

**Do not rehearse a live checkout until this one-line import is corrected and the full sale is tested in a browser.** This audit did not change application code.

The API base URL is also mismatched by default: the frontend uses `http://localhost:5000`, while the backend launch profile uses `http://localhost:5225`. Use one of the two options in the setup section below.

---

## 1. Pre-demo setup (complete 30 minutes before the presentation)

### 1.1 Start the database-backed API

Prerequisites: .NET 8-compatible SDK, Node.js, and the approved Supabase PostgreSQL connection string.

```bash
# From the repository root. Replace placeholders interactively; never commit them.
dotnet user-secrets --project backend/SCMS.Api set "ConnectionStrings:DefaultConnection" "<Supabase connection string>"
dotnet user-secrets --project backend/SCMS.Api set "Jwt:Key" "<at least 32 bytes>"
dotnet user-secrets --project backend/SCMS.Api set "SeedAdmin:Password" "<demo administrator password>"
```

Alternative: keep the API on its launch-profile port `5225` and set `VITE_API_BASE_URL=http://localhost:5225` in `frontend/.env.local` (or the shell) before starting Vite.

Verify before opening the browser:

```bash
curl http://localhost:5000/health
```

Expected: a healthy response. Swagger is at `http://localhost:5000/swagger` when the environment is Development.

### 1.2 Start the frontend

```bash
cd frontend
npm run dev -- --host 0.0.0.0 --port 5173
```

Open `http://localhost:5173/login`.

### 1.3 Prepare accounts and data

Follow `docs/demo-data-checklist.md`. This includes:

- Four dedicated demo accounts, already created in the existing Supabase database: `demo.admin`, `demo.manager`, `demo.cashier`, and `demo.inventory`.
- Passwords are stored in the git-ignored `.env.demo-accounts`; the tracked account index is `docs/demo-accounts.md`. The existing `admin` password is unknown. Do not place credentials on a slide.
- **The existing database contains test-style development data, not the clean dataset.** View all records at the listed routes before the demo and adapt the script narrative to match the actual data.
- Categories, products, opening stock, customers, suppliers, a draft purchase order, and CRM records exist in the database — **verify their actual values before the timer starts**.

### 1.4 Handle the login rate limit

The API defaults to **5 login attempts per minute** (`RateLimit:Login:PermitLimit`). Pre-authenticate the demo windows so a failed attempt does not lock the presentation out. If the team expects several logins, set a higher limit for the demo environment only, for example:

```bash
RateLimit__Login__PermitLimit=30 dotnet run --project backend/SCMS.Api --no-launch-profile --urls http://localhost:5000
```

Do not change production security settings for the demo.

### 1.5 Open browser windows

`localStorage` is shared by tabs in the same browser profile, so separate roles need separate browser profiles or separate browsers.

Open and pre-authenticate, in this order:

1. **Administrator** — `demo.admin`: dashboard, inventory, purchases.
2. **Cashier** — `demo.cashier`: POS and customers.
3. **Manager** — `demo.manager`: reports (optional if time is short).
4. **InventoryStaff** — `demo.inventory`: nav and stock view (optional; inventory is also available from the Admin window).

Keep all windows on `/app` and do not reload them during the demo. Keep passwords off slides, terminal history, and the repository.

### 1.6 Known screens to avoid

Do **not** open these during the demo:

- `/app/users` — placeholder page; user management is API-only.
- `/app/master-data` — organization/navigation page; see `docs/figma-react-implementation-report.md` for implementation details.

The backend user endpoint exists, but user self-service UI does not. Do not claim otherwise.

### 1.7 Fallback

Have a pre-recorded screen capture of the last successful full sale, receipt print preview, and reports. If the database or POS fails, say so plainly and use the recording. Do not claim a failed live step succeeded.

---

## 2. Time allocation

| Time | Segment | Screen | Goal |
|---|---|---|---|
| 0:00–1:00 | Introduction | Title / context diagram | Problem, scope, single branch, ETB, four roles. |
| 1:00–2:30 | Architecture and stack | Architecture/diagram | React + Vite, ASP.NET Core 8, EF Core 8, Supabase PostgreSQL, JWT. |
| 2:30–3:15 | Roles and dashboard | Admin `/app` | Role-based navigation and dashboard cards. |
| 3:15–5:15 | Inventory and procurement | `/app/inventory`, `/app/purchases` | Stock visibility, purchase order, receiving, stock increase. |
| 5:15–9:45 | **POS sale to cash** | `/app/sales` | Add items, customer, payment, checkout, receipt, stock decrease. |
| 9:45–11:45 | Customer and CRM | `/app/customers`, `/app/followups` | Purchase history, loyalty, activity, feedback, follow-up completion. |
| 11:45–13:00 | Reports | `/app/reports` | Sales, top products, payment mix, low stock. |
| 13:00–14:15 | Database and security | Slides / migrations | Schema, transactions, JWT, RBAC, audit logging. |
| 14:15–15:00 | Conclusion | Summary slide | Scope limits, future work, close. |

Q&A follows the 15-minute presentation and is not counted above.

---

## 3. Run of show

### 0:00–1:00 — Introduction

Say:

> SCMS replaces paper-based sales, stock, and customer records for a single-branch Ethiopian supermarket. The approved scope is one branch, ETB currency, and four roles: Administrator, Manager, Cashier, and InventoryStaff. This demonstration follows one product from supplier receiving through a customer sale and the resulting stock and loyalty records.

Mention the three deliverables briefly: Mini SRS, logical schema/data dictionary, and Figma UI design/prototype. Do not spend more than 20 seconds on documents.

### 1:00–2:30 — Architecture and technology stack

Show the architecture diagram or a simple slide:

- React 19 + Vite + JavaScript + Tailwind CSS frontend.
- ASP.NET Core 8 Web API, C#.
- EF Core 8 with Npgsql.
- Supabase PostgreSQL, approved by the instructor.
- JWT bearer authentication with role claims.
- REST/JSON over HTTP.

Key message:

> Business rules are enforced in the API, not only in the UI. Stock, payments, discounts, and role checks are server-side.

### 2:30–3:15 — Roles and dashboard

Use the pre-authenticated **Administrator** window.

1. Show `/app`: today's sales, product/customer/supplier counts, low stock, inventory value.
2. Point to the navigation: Administrator sees Sales/POS, Inventory, Purchases, Suppliers, Customers, Follow-ups, Discounts, Categories, Master Data, Users, Reports.
3. Switch to the **Cashier** window and point out the reduced nav: Sales/POS, Sales History, Products, Customers, Follow-ups. No inventory, suppliers, purchases, or reports.
4. Switch to the **InventoryStaff** window and point out stock, suppliers, purchases, products; no sales or customers.

Do not open Users or Master Data.

### 3:15–5:15 — Inventory and procurement

Use the Administrator window.

1. Open `/app/inventory` → **Stock**. Show the product list, current stock, thresholds, and the low-stock indicator for milk.
2. Open **Movements** and filter to confirm the ledger is the source of stock changes.
3. Open `/app/purchases`. Open the prepared **Draft** purchase order for [view existing supplier].
4. Click **Order**. Status changes from Draft to Ordered.
5. Enter the outstanding quantities in the **Receive** section and click **Receive**.
6. Show status `Received`, the receiving history line, and the updated stock in `/app/inventory` (verify actual product names and stock values from the database).
7. Open **Movements** again and point out the `StockIncrease` entries referencing the purchase.

Key message:

> Receiving is a stock movement, not a direct edit of the product row. The movement ledger and cached stock stay aligned.

If live receiving fails, show the prepared `Received` order and its receiving history, and state that the live step was not completed.

### 5:15–9:45 — POS sale to cash (priority segment)

Use the pre-authenticated **Cashier** window.

1. Open `/app/sales`.
2. Search `[Coca-Cola or similar product from DB]`, add **2 ×** to the cart.
3. Search `[Sugar or similar product from DB]`, add **1 ×** to the cart.
4. Select customer **[Hanna Tesfaye or existing customer from DB]** using the customer search.
5. Do **not** apply a discount in the main run: the current UI does not refresh the displayed total when a discount is selected, and non-cash overpayment can then fail at completion. Mention discounts as a separate manager feature instead.
6. Verify the cart total is **ETB 165.00** (2 × unit price + 1 × unit price; verify against DB).
7. Click **Checkout**, choose **Cash**, enter **ETB 200.00**. The UI should show change due of **ETB 35.00** (verify: 200 - cart total).
8. Click **Complete Sale**.
9. If checkout succeeds, show the success dialog and receipt:
   - Sale number.
   - Two lines / quantities.
   - Subtotal and total **ETB 165.00** (verify).
   - Paid **ETB 200.00**, change **ETB 35.00**.
   - Payment method Cash.
10. Click **Print Receipt** and show the browser print preview, then cancel printing.
11. Close the receipt.
12. Open `/app/sales/history` and show the completed sale. The history page is read-only; there is no detail, cancel, or reprint action in the UI.
13. Return to `/app/inventory` (Administrator or InventoryStaff window) and show stock levels (verify actual product stock values from the database).
14. Open `/app/customers`, search **[Hanna Tesfaye or existing customer]**, click **View**, and show **Recent Sales** and **Loyalty** (points for ETB 165 sale, at 1 point per ETB 10 spent).

**If checkout fails:** stop, state that the known frontend checkout defect is still present, and use the backup recording. Do not describe the checkout as successful.

Key message:

> One checkout writes the sale, sale items, payment, stock movements, loyalty transaction, and audit entry in a single transaction. Stock is checked and locked server-side before completion.

### 9:45–11:45 — Customer and CRM

Still in the customer detail modal for [Hanna Tesfaye or existing customer]:

1. Show **Loyalty**: points balance, total earned, transactions.
2. Show **Activity Timeline**: the prepared phone-call activity, type, date, assigned user.
3. Show **Feedback**: the prepared complaint, rating, category, and status.
4. Close the modal.
5. Open `/app/followups`. Show the prepared pending follow-up assigned to the cashier.
6. Click **Complete** on the follow-up. Show the status change to Completed.

Be precise about limits:

- Loyalty is earned automatically on completed sales and shown read-only. There is no redemption workflow in the current UI.
- Feedback can be created in the customer modal. Resolution/status updates exist in the API but are not exposed on the customer screen; do not claim a UI resolution flow.
- The standalone `FeedbackPage` component is not routed.

### 11:45–13:00 — Reports

Use the **Manager** or **Administrator** window. Open `/app/reports`.

1. Set **From** and **To** both to today. The report endpoints require dates; with blank dates the tables are empty.
2. **Sales**: one completed transaction, revenue **[verify against DB sale total]**.
3. **Top Products**: quantities as verified from the sale items (Coca-Cola quantity 2, sugar quantity 1 — or actual values from DB).
4. **Payments**: Cash **[verify collected amount from DB]** collected (the sale total is [verify]; the difference is change).
5. **Profitability** (Manager/Administrator only): revenue, COGS, gross profit, margin. Verify all figures against the database.
6. Return to `/app/inventory` → **Low Stock** and show milk at or below its threshold (verify actual threshold and current stock).

Note: the API also exposes purchase, inventory, movement, reconciliation, top-customer, repeat-customer, and sales-by-cashier reports, but the current Reports page only renders the five tabs above.

### 13:00–14:15 — Database and security

Use a slide or the repository, not a live database console.

1. **Schema:** 17 EF Core migrations under `backend/SCMS.Api/Migrations/`; the API runs `MigrateAsync()` at startup. The logical ERD and data dictionary are in `docs/database/`.
2. **Transactions:** sale completion and purchase receiving use database transactions; PostgreSQL product rows are locked with `FOR UPDATE`. Stock cannot go negative at completion.
3. **Authentication:** JWT bearer tokens with role claims; token version is checked on every request so deactivated users and stale tokens are rejected.
4. **Authorization:** controller-level role policies, for example sale completion for Administrator/Manager/Cashier, receiving for Administrator/Manager/InventoryStaff, user management for Administrator only.
5. **Passwords:** BCrypt hashes; no plaintext passwords stored.
6. **Audit:** audit entries are written for sales, payments, purchases, stock, customers, users, feedback, and loyalty. There is no audit-log read endpoint or UI page, so audit history is not demonstrated live.
7. **Secrets:** connection string, JWT key, and seed password come from User Secrets or environment variables and are not committed.

Do not display the connection string, JWT key, seed password, or a bearer token on screen.

### 14:15–15:00 — Conclusion

Close with:

> The implemented system covers the complete single-branch flow: master data, purchasing and receiving, inventory ledger, POS sale and payment, receipt, customer history, loyalty, feedback, follow-ups, and operational reports. The remaining scope limits are no multi-branch support, no real Telebirr/Chapa gateway integration, no offline mode, and no audit or user-management screens in the current UI.

Mention one concrete lesson: server-side transaction and stock checks are what keep the sale, payment, and inventory records consistent.

Thank the audience and stop. Take questions after the 15 minutes.

---

## 4. Likely questions and safe answers

| Question | Answer |
|---|---|
| Why PostgreSQL/Supabase instead of SQL Server? | It was approved by the instructor for this project; EF Core with Npgsql is used. |
| Is stock checked in the UI or API? | Both, but the API is authoritative. Completion locks the product rows and rejects insufficient stock. |
| Are payments real? | No. Cash, bank transfer, Telebirr, and Chapa are recorded as payment methods; there is no live gateway. |
| Where is the audit log? | Audit rows are written server-side. A read API/UI is not implemented, so it is not shown. |
| Can a sale be cancelled? | The API supports cancellation with stock and loyalty reversal, but the current Sales History page has no cancel action. Do not demonstrate it as a UI feature. |
| Can users be managed in the UI? | Not currently. The Users page is a placeholder; accounts are created through the API/Swagger for the demo. |
| Why is the report empty? | Set both From and To dates; the report endpoints require a date range. |
| Why do product names look different from the slides? | The demonstration uses the existing development database with test-style records. All figures are verified against the live database at runtime. |

---

## 5. Post-demo checks

- [ ] Log out of all demo windows.
- [ ] Clear any bearer token from Swagger/Postman.
- [ ] Do not save terminal output containing secrets.
- [ ] If the demo database is disposable, reset or remove the demo records according to the team's data policy.
- [ ] **Do not reset, truncate, or reseed the existing Supabase database** — critical constraint.

---

## 6. Database Record Protection (Summary)

| Action | Status | Reason |
|---|---|---|
| Reset/reseed products | ❌ Not allowed | Would lose historical sales data |
| Rename existing products | ❌ Not allowed | Would break sale references |
| Truncate sales table | ❌ Not allowed | Would lose transaction history |
| Delete customer records | ❌ Not allowed | Would orphan activity/feedback/follow-ups |
| Delete supplier records | ❌ Not allowed | Would lose purchase references |
| Modify product costs/prices | ❌ Not allowed | Would break financial reconciliation |
| Reset demo database | ✅ Allowed in disposable only | Do not affect live Supabase |
| Adapt demo narrative to existing data | ✅ Required | P0-02 Option 2 resolution |