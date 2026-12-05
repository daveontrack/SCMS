# SCMS Phase 9.9.1 – CRM Readiness Report

## Existing architecture findings
- CustomerActivity already supports Feedback, Complaint, FollowUp types.
- No status or due date fields.
- AuditLog and User exist.
- Customer and User entities exist.

## Proposed enhancements
- Add status to CustomerActivity (Open, InProgress, Completed, Cancelled) maybe in 9.9.
- Add DueDate and AssignedToUserId (already exists).
- Add priority maybe.
- Feedback ratings (1-5) could be separate entity or activity metadata.

## Database design proposal
- Extend CustomerActivity with Status, DueDate, Priority.
- Or create separate FollowUp and Feedback entities. Recommend extend CustomerActivity to avoid duplication.

## API contracts
- Existing activity endpoints can be extended.
- Add filtering by status, due date.

## Authorization
- Same as activity timeline.

## Frontend plan
- Add status badges, due dates, follow-up lists.

## Testing strategy
- CRUD, status transitions, due dates, authorization.

## Risks
- Scope creep; keep minimal.

## Recommended sequence
- Phase 9.9.2 backend, 9.9.3 frontend, 9.9.4 verification.