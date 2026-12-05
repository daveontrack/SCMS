# 05 – User Roles and Permissions

## 1. Roles

| Role | Description |
| --- | --- |
| Administrator | Full access; manages users, system settings, and all data. |
| Manager | Oversees sales, inventory, purchases, reports; cannot manage users. |
| Cashier | Processes sales and payments; limited product/customer view. |
| Inventory Staff | Manages products and stock; no sales/payment access. |

## 2. Permission Matrix

Legend: ✔ Allowed, ✖ Not allowed, (own) = own record only.

| Capability | Administrator | Manager | Cashier | Inventory Staff |
| --- | --- | --- | --- | --- |
| Login | ✔ | ✔ | ✔ | ✔ |
| Manage users (create/update/deactivate) | ✔ | ✖ | ✖ | ✖ |
| Manage roles/permissions | ✔ | ✖ | ✖ | ✖ |
| Create/update products | ✔ | ✔ | ✖ | ✔ |
| Deactivate products | ✔ | ✔ | ✖ | ✖ |
| Manage categories | ✔ | ✔ | ✖ | ✔ |
| View products | ✔ | ✔ | ✔ | ✔ |
| Adjust stock | ✔ | ✔ | ✖ | ✔ |
| View stock reports | ✔ | ✔ | ✖ | ✔ |
| Create customers | ✔ | ✔ | ✔ | ✖ |
| Update customers | ✔ | ✔ | ✔ | ✖ |
| View customers | ✔ | ✔ | ✔ | ✖ |
| Create draft sale | ✔ | ✔ | ✔ | ✖ |
| Add/remove sale items | ✔ | ✔ | ✔ | ✖ |
| Apply payments | ✔ | ✔ | ✔ | ✖ |
| Complete sale | ✔ | ✔ | ✔ | ✖ |
| Cancel sale | ✔ | ✔ | ✖ | ✖ |
| View sales | ✔ | ✔ | ✔ (own) | ✖ |
| Create purchase | ✔ | ✔ | ✖ | ✔ |
| Receive purchase | ✔ | ✔ | ✖ | ✔ |
| View purchases | ✔ | ✔ | ✖ | ✔ |
| View sales reports | ✔ | ✔ | ✖ | ✖ |
| View payment reports | ✔ | ✔ | ✖ | ✖ |
| Audit log view | ✔ | ✔ (limited) | ✖ | ✖ |
| Change own password | ✔ | ✔ | ✔ | ✔ |

## 3. Permission Enforcement

- All permission checks are enforced on the server side.
- The frontend may hide UI elements based on role, but this is not security.
- JWT claims include role; API policies check role.
- A user may have exactly one role in initial scope.

## 4. Account Lifecycle

- Created by Administrator.
- Activated by default.
- Can be deactivated; deactivated users cannot log in.
- Password reset by Administrator (future) or self-change with current password.

## 5. Assumptions

- Single role per user.
- No custom permission groups initially.
- Manager cannot manage users.

## Inventory Management (Phase 4.2)

- Viewing stock: Administrator, Manager, Cashier, InventoryStaff.
- Viewing movement history: Administrator, Manager, Cashier, InventoryStaff.
- Recording stock adjustments: Administrator, Manager, InventoryStaff.
- Reversing movements: Administrator, Manager.
- Configuring low-stock thresholds: Administrator, Manager.
- Viewing low-stock products: Administrator, Manager, Cashier, InventoryStaff.
- Reconciliation: Administrator, Manager.
