# SCMS Phase 9.9.1 – Customer Feedback & Follow-ups Readiness Report

## Existing architecture findings
- CustomerActivity supports Feedback, Complaint, FollowUp types but no status/due date.
- User roles: Admin, Manager, Cashier, InventoryStaff.
- AuditService exists.

## Existing features reusable
- CustomerActivity timeline.
- User assignment via AssignedToUserId.

## Proposed entities and relationships
- Extend CustomerActivity with Status, DueDate, Priority, Rating, Category, ResolutionNotes, CompletedAt.
- Or separate Feedback and FollowUp entities. Recommend extend CustomerActivity for timeline consistency, but follow-up management may need separate FollowUp entity for querying. Recommend separate FollowUp entity plus keep activity events.

## Proposed API endpoints and DTOs
- Feedback: GET/POST/PUT /api/v1/customers/{id}/feedback
- Follow-ups: GET /api/v1/followups, GET/POST/PUT/PATCH complete/cancel.

## Authorization matrix
- View feedback: Admin, Manager, Cashier.
- Submit feedback: Admin, Manager, Cashier.
- Update feedback: Admin, Manager.
- View follow-ups: Admin, Manager, Cashier.
- Create/assign/complete/cancel: Admin, Manager; Cashier can complete own assigned.

## Frontend implementation plan
- Feedback form in customer details.
- Follow-up management page with filters.
- Dashboard widgets for overdue/upcoming.

## Database migration plan
- Add FollowUp and Feedback tables or extend CustomerActivity. Additive.

## Business rules
- Valid customer, valid assigned user, due date validation, no duplicate completion.

## Testing strategy
- CRUD, auth, validation, pagination, Supabase.

## Risks and unresolved decisions
- Whether to reuse CustomerActivity or separate entities.
- Rating scale and categories.

## Recommended implementation sequence
- Phase 9.9.2 backend, 9.9.3 frontend, 9.9.4 verification.