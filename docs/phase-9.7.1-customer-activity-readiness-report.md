# SCMS Phase 9.7.1 – Customer Activity Timeline Readiness Report

## Existing architecture findings
- AuditLog entity exists for system audit, not CRM notes.
- Customer entity has Notes field but no activity timeline.
- No CustomerActivity entity or service exists.
- User entity provides employee attribution.

## Existing entity and service relationships
- Sale/Payment provide business events.
- AuditService logs API actions.

## Proposed activity data model
CustomerActivity:
- Id (Guid)
- CustomerId (Guid, FK)
- ActivityType (enum: Note, PhoneCall, Visit, Complaint, Feedback, FollowUp, Purchase, Other)
- Subject (string, required, max 200)
- Description (string, optional, max 2000)
- ActivityDate (DateTime UTC)
- CreatedAt (UTC)
- CreatedByUserId (Guid?, FK User)
- AssignedToUserId (Guid?, FK User, optional)
- Status (optional, default Open; could defer follow-up status to Phase 9.9)
- DueDate (optional)

Recommended: defer Status/DueDate to Phase 9.9 to keep Phase 9.7 minimal; but allow ActivityType FollowUp.

## Proposed API contracts
- GET /api/v1/customers/{id}/activities?page=&pageSize=&type=&from=&to=
- POST /api/v1/customers/{id}/activities
- PUT /api/v1/customers/{id}/activities/{activityId}
- DELETE optional (soft archive preferred) -> recommend archive flag? Keep minimal: no delete, only create/update/list. If needed, DELETE with auth.

## Authorization matrix
- View activities: Admin, Manager, Cashier.
- Create/edit: Admin, Manager, Cashier (own activities; managers can edit all).
- InventoryStaff: no access.

## Frontend implementation plan
- Add Activity Timeline section in customer details modal/page.
- Chronological list, type badge, employee attribution.
- Create/edit form modal.

## Database migration/index impact
- New table CustomerActivities.
- Indexes: CustomerId, ActivityDate, (CustomerId, ActivityDate), CreatedByUserId.

## Testing strategy
- CRUD, pagination, filters, auth, audit logging.

## Risks and unresolved questions
- Whether purchase events should be derived from Sales rather than stored; recommend derived to avoid duplication.
- Audit logging should record activity create/update.

## Recommended implementation sequence
- Phase 9.7.2 backend, 9.7.3 frontend, 9.7.4 verification.