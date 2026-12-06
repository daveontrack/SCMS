# SCMS Demo Data Checklist

**Version:** 1.1  
**Updated:** 6 December 2026  
**Purpose:** Prepare a small, coherent dataset for the 15-minute SCMS demonstration.

> **Do not insert this data into production or the live Supabase project without explicit approval.** Use a disposable demo database or a separate approved demo project. This document is a plan; the audit did not insert the records below.

## Current Supabase State (6 Dec 2026)

The existing database is already initialized and contains **test-style development data**. The clean dataset below is **not loaded**. Four dedicated demo accounts were created; their passwords are in the git-ignored `.env.demo-accounts`. **Do not reset or clean the existing database without approval.**

### Data Profile

| Item Type | Count | Notes |
|---|---|---|
| Products | 8 | Names include test prefixes (EdgeProd, InsightProd, Phase86Prod, etc.) |
| Sales | 33 | Including 14 completed sales |
| Customers | 15 | Fictional names, loyalty data varies |
| Suppliers | 10 | Contact persons and emails vary |
| Users | 27 | 26 existing + demo.admin created during audit |

### Rules for the demo dataset

- Single branch only.
- Currency: ETB.
- Keep the dataset small enough to explain in 15 minutes.
- Use fictional customers and suppliers; do not use real personal data.
- **Use existing test-style records — do not reset, truncate, or reseed the database.**
- Use one completed purchase and one completed sale so reports reconcile.
- Do not create multiple sales that make the demonstration harder to explain.
- Do not store passwords, JWT keys, or connection strings in this file or the repository.
- **Existing records must be labeled as development/test data in any presentation.**

### 2. Demo accounts

| Role | Username | Creation method | Status |
|---|---|---|---|
| Administrator | `demo.admin` | Created during readiness audit | Active |
| Manager | `demo.manager` | Created via API as Administrator | Active |
| Cashier | `demo.cashier` | Created via API as Administrator | Active |
| InventoryStaff | `demo.inventory` | Created via API as Administrator | Active |

A tracked account index is in `docs/demo-accounts.md`. The full local credential table is in the git-ignored `docs/demo-accounts.local.md`.

#### 2.1 Seed the Administrator

Set the seed values before the first API start:

```bash
dotnet user-secrets --project backend/SCMS.Api set "SeedAdmin:Username" "admin"
dotnet user-secrets --project backend/SCMS.Api set "SeedAdmin:Password" "<demo administrator password>"
dotnet user-secrets --project backend/SCMS.Api set "SeedAdmin:FullName" "Demo Administrator"
```

`DbSeeder` returns immediately if any Administrator already exists. Changing `SeedAdmin:Password` later does **not** update an existing admin. If the password is lost, reset the disposable demo database rather than editing production data.

#### 2.2 Create the other three roles through Swagger (fresh setup)

The current demo database already has `demo.manager`, `demo.cashier`, and `demo.inventory`. Use this procedure only when rebuilding a fresh environment. The current `/app/users` page is a placeholder, so use the approved API through Swagger. Do not hardcode passwords in a script or commit them.

1. Open `http://localhost:5225/swagger` (or the API port in use).
2. Expand `POST /api/v1/auth/login`, enter the administrator username/password, and execute.
3. Copy the returned `token` to the clipboard. Do not save it in the repository.
4. Click **Authorize**, paste the raw token, and authorize.
5. Expand `POST /api/v1/users` and create each account.

Example body for the Manager. Replace the password interactively in Swagger; the password must be at least 12 characters and contain uppercase, lowercase, and a digit.

```json
{
  "fullName": "Demo Manager",
  "username": "demo.manager",
  "email": "demo.manager@example.test",
  "password": "<set interactively; 12+ chars, upper/lower/digit>",
  "role": 1
}
```

Role values:

| Role | Numeric value |
|---|---|
| Administrator | 0 |
| Manager | 1 |
| Cashier | 2 |
| InventoryStaff | 3 |

Repeat with `demo.cashier` / role `2` and `demo.inventory` / role `3`.

6. Verify each account by logging in once and checking the navigation.
7. Remove the authorization token from Swagger when finished.

> The login endpoint defaults to 5 attempts per minute. Prepare accounts before the demo, and avoid repeated failed logins.

## 3. Master data

### 3.1 Categories

The existing database contains test-style categories. Open `/app/categories` as Administrator or Manager to view them.

### 3.2 Products and stock

The existing database has **8 products** with test-style SKUs and names. After creating each product (or viewing existing), record its generated product ID privately and add opening stock through `/app/inventory` → **Adjust** or `POST /api/v1/inventory/adjustments`.

Since the clean product dataset is not loaded, the following is provided as **reference only** — adapt quantities and names to match the existing database records:

| SKU | Name | Category | Unit | Cost (ETB) | Selling price (ETB) | Opening stock | Low-stock threshold |
|---|---|---|---|---|---|---|---|
| BEV-001 | Coca-Cola 500ml | Beverages | pcs | 25.00 | 35.00 | 60 | 12 |
| BEV-002 | Ambo Mineral Water 500ml | Beverages | pcs | 12.00 | 20.00 | 48 | 10 |
| STA-001 | Dangote Sugar 1kg | Staples | kg | 70.00 | 95.00 | 40 | 8 |
| DAI-001 | Mama Dairy Milk 1L | Dairy | pcs | 80.00 | 110.00 | 10 | 10 |
| HOU-001 | Sunny Tissue 4-pack | Household | pack | 90.00 | 130.00 | 25 | 5 |

**Important:** These are reference values. The actual product names, SKUs, and stock levels in the current database **must be verified** before the demo. Use `/app/inventory` to view the current stock and thresholds.

Opening-stock request through the API (use each product's real ID; do not paste a password):

```json
{
  "productId": "<product id from GET /api/v1/products>",
  "movementType": 0,
  "quantity": 60,
  "reason": "Opening stock"
}
```

`movementType: 0` is `OpeningStock`. Repeat with the quantities above. Set thresholds with `PUT /api/v1/inventory/thresholds/{productId}`:

```json
{ "lowStockThreshold": 12 }
```

Milk is intentionally at its threshold (10) so the low-stock view has a visible example.

**Adaptation note:** Replace product names, SKUs, and stock quantities with the actual values from the existing database. Do not rename existing products or alter historical sales.

### 3.3 Customers

The existing database has **15 customers** with fictional names. Open `/app/customers` as Administrator, Manager, or Cashier to view them.

### 3.4 Suppliers

The existing database has **10 suppliers** with contact persons and fictional emails. Open `/app/suppliers` as Administrator or Manager to view them.

## 4. Transaction data

### 4.1 Purchase order and receiving

Create this order at `/app/purchases/new` as Administrator or Manager, then leave it in **Draft** until the demo.

| Field | Value |
|---|---|
| Supplier | [View existing supplier at /app/suppliers] |
| Purchase date | Today |
| Item 1 | [View existing product at /app/products], quantity 24, unit cost ETB 25.00, line total ETB 600.00 |
| Item 2 | [View existing product at /app/products], quantity 20, unit cost ETB 70.00, line total ETB 1,400.00 |
| Expected total | ETB 2,000.00 |
| Status before demo | Draft |

During the demo: open the order, click **Order**, enter the outstanding quantities, click **Receive**. Expected status: **Received**.

### 4.2 Optional discount record

Create at `/app/discounts` if the discount screen is shown:

| Field | Value |
|---|---|
| Name | Weekend 5% |
| Type | Percentage |
| Scope | Sale |
| Value | 5 |
| Start | Yesterday, 00:00 |
| End | Tomorrow, 23:59 |
| Active | Yes |
| Max discount | ETB 50.00 |

Do not apply this discount in the main POS run. The current POS page does not refresh the displayed discount total after selection; applying a discount and paying the displayed total by a non-cash method can fail at completion. Use it only as a management screen until that behavior is corrected and retested.

### 4.3 Completed sale

Use the Cashier window at `/app/sales`.

| Field | Value |
|---|---|
| Customer | [View existing customer at /app/customers, e.g., Hanna Tesfaye] |
| Item 1 | [View existing product at /app/products, e.g., Coca-Cola 500ml] × 2 at ETB 35.00 = ETB 70.00 |
| Item 2 | [View existing product at /app/products, e.g., Dangote Sugar 1kg] × 1 at ETB 95.00 = ETB 95.00 |
| Subtotal | ETB 165.00 |
| Discount | None |
| Total | ETB 165.00 |
| Payment method | Cash |
| Amount tendered | ETB 200.00 |
| Change | ETB 35.00 |
| Loyalty points | 16 (ETB 165 ÷ 10, rounded down) |
| Expected status | Completed |

**This sale requires the checkout import defect described in `docs/demo-readiness-report.md` to be fixed and retested first.**

**Adaptation note:** Replace product names, customer names, and quantities with the actual values from the existing database. The subtotal of ETB 165.00 (2 × 35 + 1 × 95) should be verified against the actual product prices in the database.

### 4.4 Customer activity

Create from the customer detail modal for [view existing customer]:

| Field | Value |
|---|---|
| Type | PhoneCall |
| Subject | Weekend bulk order enquiry |
| Description | Customer asked about availability of 24 Coca-Cola bottles for a weekend event. |
| Activity date | Today |
| Assigned user | Cashier (optional; leave blank if the user ID is not handy) |

### 4.5 Customer feedback

Create from the customer detail modal for [view existing customer]:

| Field | Value |
|---|---|
| Type | Complaint |
| Subject | Late delivery on previous order |
| Description | Customer reported that the previous order arrived one day late. |
| Rating | 2 |
| Category | Delivery |
| Initial status | Open |

Feedback status/resolution updates are available through the API but not through the current customer UI. If the team wants to show a resolved state, update it through Swagger before the demo and say that the update was performed through the API.

### 4.6 Follow-up

Create at `/app/followups` as Administrator or Manager:

| Field | Value |
|---|---|
| Customer | [View existing customer at /app/customers, e.g., Hanna Tesfaye] |
| Title | Call Hanna about weekend order |
| Description | Confirm the quantity and delivery time for the weekend order. |
| Assigned to | Cashier |
| Due date | Today, 16:00 |
| Priority | High |
| Initial status | Pending |

During the demo, complete it with the **Complete** action. Expected status: Completed.

## 5. Expected state after the demo

### 5.1 Stock reconciliation

| Product | Opening | Purchase received | Sale | Expected final |
|---|---:|---:|---:|---:|
| [Product 1 from DB] | [Opening from DB] | +[Received qty] | −[Sold qty] | [Calculated final] |
| [Product 2 from DB] | [Opening from DB] | 0 | 0 | [Same as opening] |
| [Product 3 from DB] | [Opening from DB] | 0 | 0 | [Same as opening] |

**Adaptation note:** Replace product names, opening stocks, received quantities, and sold quantities with the actual values from the existing database. The stock reconciliation must reflect the actual database state.

### 5.2 Financial expectations

| Item | Expected |
|---|---:|
| Purchase order total | ETB 2,000.00 (verify against actual supplier product costs) |
| Sale subtotal | [Verify: 2 × Coca-Cola price + 1 × Sugar price from DB] |
| Sale total | [Same as subtotal, no discount] |
| Cash tendered | ETB 200.00 |
| Change | [Verify: 200 - sale total from DB] |
| Payment report cash collected | [Same as cash tendered] |
| Sales report revenue | [Same as sale total] |
| Loyalty points earned | [Verify: floor(sale total ÷ 10)] |

**Adaptation note:** All financial figures must be verified against the existing database records. The sale total, change, and loyalty points must match the actual product prices and quantities.

## 6. Preparation order

Use this order to avoid broken references:

1. Configure the demo database, JWT key, and seed password.
2. Start the API and confirm `/health`.
3. Seed the Administrator; log in.
4. Create Manager, Cashier, and InventoryStaff through Swagger (if needed).
5. **View existing categories at `/app/categories`** — do not reset.
6. **View existing products at `/app/products`** — do not rename or alter.
7. **View existing opening stock at `/app/inventory`** — do not modify product rows directly.
8. **View existing customers at `/app/customers`** — do not delete or modify.
9. **View existing suppliers at `/app/suppliers`** — do not delete or modify.
10. View the draft purchase order at `/app/purchases`.
11. Create the optional 5% discount record at `/app/discounts` if showing the discount screen.
12. Create Hanna's activity and feedback through the customer detail modal.
13. Create the follow-up assigned to the Cashier at `/app/followups`.
14. Run a full rehearsal sale, then **reset only in a disposable database** — do not reset the existing Supabase database.
15. Recheck the stock levels and reports after the reset (in disposable db only).

## 7. Pre-demo validation

- [ ] `/health` returns healthy.
- [ ] All four accounts can log in.
- [ ] Administrator sees the expected navigation.
- [ ] Cashier does not see Inventory, Suppliers, Purchases, or Reports.
- [ ] InventoryStaff does not see Sales or Customers.
- [ ] **Categories and products exist at `/app/categories` and `/app/products`** — verify against database.
- [ ] **Opening stock matches the database** — verify stock levels.
- [ ] **Milk appears in Low Stock** — verify the low-stock threshold and current stock.
- [ ] **Draft purchase order has two lines** — verify against the database.
- [ ] **Hanna has no prior sales except the intended demo sale** — verify.
- [ ] **Activity, feedback, and follow-up records appear on the correct screens** — verify.
- [ ] **Reports show data when both dates are set to today** — verify.
- [ ] **Receipt print preview shows only the receipt content** — verify.
- [ ] **No password, token, or connection string is visible in slides, terminal, or browser** — verify.

## 8. Cleanup

- [ ] Log out of all demo roles.
- [ ] Clear Swagger authorization.
- [ ] Remove any temporary notes containing product IDs, customer IDs, or tokens.
- [ ] **If using a disposable database, reset it after the presentation** — do not reset the existing Supabase database.
- [ ] **Do not delete or modify production records without approval** — critical constraint.

---

## Appendix: Database Record Protection

| Action | Status | Reason |
|---|---|---|
| Reset/reseed products | ❌ Not allowed | Would lose historical sales data |
| Rename existing products | ❌ Not allowed | Would break sale references |
| Truncate sales table | ❌ Not allowed | Would lose transaction history |
| Delete customer records | ❌ Not allowed | Would orphan activity/feedback/follow-ups |
| Delete supplier records | ❌ Not allowed | Would lose purchase references |
| Modify product costs/prices | ❌ Not allowed | Would break financial reconciliation |
| Reset demo database | ✅ Allowed in disposable only | Do not affect live Supabase |