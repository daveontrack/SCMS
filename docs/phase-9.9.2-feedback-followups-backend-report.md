# SCMS Phase 9.9.2 – Feedback & Follow-ups Backend Report

## Files created and modified
- Models, DTOs, services, controllers, migration AddFeedbackFollowups.

## Entities
- CustomerFeedback, FollowUp.

## Migration
- AddFeedbackFollowups applied to Supabase.

## API endpoints
- Feedback: GET/POST customers/{id}/feedback, GET/PUT feedback/{id}
- Follow-ups: GET/POST/PUT/PATCH complete/cancel /api/v1/followups

## Authorization (actual)
- Admin/Manager: full.
- Cashier: view/submit/complete own.
- InventoryStaff: denied.
- Unauth: 401.

## Timeline integration
- Deferred: feedback/follow-ups are not yet surfaced in CustomerActivity timeline.

## Audit logging
- Create/update/complete/cancel logged.

## Supabase verification
- Feedback create 201, followup create 201, complete 200.

## Build/test
- Build 0 errors; tests 118 passed.

## Remaining limitations
- No frontend yet; no timeline integration; no notifications.