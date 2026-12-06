# Mini SRS Review Report

## 1. Verification of Exported PDF

- File: `docs/mini-srs.pdf`
- Pages: 10 (verified via pdftotext)
- Required sections present: Document Control, A (General Objective), B (Specific Objectives), C (System Scope incl. Technology and payment scope, User classes, In/Out-of-scope, Assumptions), D (User Stories), E (Context Diagram), Appendix A (Traceability).
- All 31 user stories present (US-01 … US-31); story count in text = 32 matches (includes heading reference).
- Acceptance criteria readable in extracted text.
- Context diagram renders (Level-0, six external entities, bidirectional flows).
- Tables render without clipping in extracted layout; traceability table included.
- Headings consistent.

## 2. Reviewed Discrepancies

- **US-05 (Category creation / InventoryStaff):** Requirement allows Inventory Staff to create categories; API restricts create/update/deactivate to Administrator/Manager. Gap recorded as Partial.
- **US-06 (Product creation / opening stock):** Requirement implies initial stock at creation; implementation creates product with default stock 0 and records opening stock separately via inventory movement. Gap recorded as Partial.
- **US-10 (Customer phone uniqueness):** Requirement flags duplicate phones; `IsPhoneDuplicateAsync` exists but is not enforced in `CreateAsync`. Gap recorded as Partial.
- **US-14 (POS quantity updates):** Requirement supports updating line item quantity; `UpdateSaleItem` is not implemented (only remove). Gap recorded as Partial.
- **US-29/US-30 (Feedback/follow-up permissions):** Requirement is Manager-focused for follow-ups; API allows Cashier to create feedback/follow-ups. Gap recorded as Partial (excess permission).
- **US-31 (Loyalty/discounts):** Requirement covered by implemented loyalty earn + discount application in sale completion. Status Implemented; note that redemption/advanced loyalty rules may need further verification.

## 3. Unresolved Requirement/Implementation Discrepancies

1. Role permission mismatches for category/product management (Inventory Staff) vs API restrictions.
2. Customer phone uniqueness not enforced on create/update.
3. POS line item quantity update not implemented.
4. Opening stock not set during product creation.
5. Follow-up creation permissions broader than approved requirement.

## 4. Recommendation

Keep approved requirements in the Mini SRS; resolve implementation gaps in later phases without removing requirements. Instructor approval required before changing scope.