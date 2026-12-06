# Database Deliverable Report (Deliverable 2)

## Files created

- `docs/database/logical-erd.md`
- `docs/database/logical-erd.mmd`
- `docs/database/logical-erd.pdf`
- `docs/database/data-dictionary.md`
- `docs/database/data-dictionary.pdf`
- `docs/database/normalization-analysis.md`
- `docs/database/completeness-checklist.md`
- `docs/database/database-deliverable-report.md`

## Scope

- Database engine: Supabase PostgreSQL (instructor-approved; no migration performed).
- Source of truth: EF Core entities, configurations, and migrations in `backend/SCMS.Api`.

## Counts

- Tables documented: 20
- Columns documented: 211

## ERD verification

- All 20 entities represented.
- Primary keys, foreign keys, and cardinalities documented.
- Many-to-many relationships resolved via line-item/junction tables.
- Mermaid source provided for maintainability; PDF export provided.

## Normalization findings

- Schema satisfies at least 3NF.
- Intentional denormalization documented (cached stock, historical snapshots, audit username snapshot).

## Data dictionary completeness

- Every column documented with type, key, nullability, defaults/constraints, and description.
- Audit, auth, loyalty, payment, inventory, and CRM tables included.

## Unresolved issues

- Live Supabase database access was not available in this environment; documentation is migration-derived and cross-checked with EF Core configuration. If live access is available, run `database/scripts/verify-database.sql` to confirm.
- A graphical ERD image is not generated; Mermaid source can be rendered to an image by the team.

Stop: Deliverable 2 complete. Awaiting approval.
## ERD Review (Cardinality Corrections)

- Draft sales may exist with zero sale items or payments (0..*).
- Customer -> LoyaltyAccount is optional (0..1).
- Discounts.ProductId and CategoryId are nullable (0..*).
- StockMovements.ReversesMovementId is optional self-reference (0..1).
- CreatedByUserId and AssignedToUserId are represented as separate relationships where both exist.
- Delete behaviors verified against EF Core configuration (Restrict/Cascade/SetNull).
- Live Supabase schema verification not available; migration-derived plus EF configuration used. Run `database/scripts/verify-database.sql` against Supabase to confirm.

Stop: Deliverable 2 review complete. Awaiting approval.
