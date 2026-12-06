# SCMS Deliverables Verification Against Course Guideline

## Deliverable 1 – Mini SRS

- Document: `docs/mini-srs.pdf`
- A. General Objective: Present (1 paragraph).
- B. Specific Objectives: Present (6, action verbs).
- C. System Scope: Present (description, user classes, in-scope, out-of-scope).
- D. User Stories: Present (31 stories, US-01…US-31, priorities, 2–4 AC in Given/When/Then).
- E. Context Diagram: Present (Level-0, central process, external entities, bidirectional flows).
- **Status:** COMPLETE (instructor to confirm expected story count).

## Deliverable 2 – Logical Schema + Data Dictionary

- ERD (renderable): `docs/erd.md` (Mermaid) and summary `docs/erd.pdf`.
- Data dictionary: `docs/data-dictionary.pdf` (20 tables, all columns with type, key, nullability, defaults/constraints, descriptions).
- Keys/relationships/cardinality: documented in `docs/erd.md` and `docs/erd.pdf`.
- Constraints: documented in data dictionary and `database/schema/indexes-and-constraints.md`.
- Normalization: 3NF statement included in `docs/erd.md`.
- **Status:** COMPLETE (graphical ERD image optional; Mermaid renders to diagram).

## Deliverable 3 – Figma UI Design

- Design specification: `docs/figma-ui-design-spec.md` (design system, screen inventory, components, flows, build checklist).
- Clickable prototype: `docs/ui-prototype/` (HTML, navigable screens).
- **Figma design file (provided):** https://www.figma.com/design/MTlAU9zvxmtumy26Q1AgRQ/Untitled?node-id=3-99
- **Figma prototype link (provided):** https://www.figma.com/proto/MTlAU9zvxmtumy26Q1AgRQ/Untitled?node-id=3-1085&p=f&t=iRoR6pHZtcIWyUGh-1&scaling=min-zoom&content-scaling=fixed&page-id=0%3A1&starting-point-node-id=3%3A99&show-proto-sidebar=1
- Status: PROVIDED (spec + HTML prototype + Figma prototype link). Instructor-view access still needs confirmation from the team.

## Guideline Quality Expectations Check

| Area | Status | Evidence |
| --- | --- | --- |
| Requirements measurable/testable | COMPLETE | `docs/mini-srs.pdf` |
| 3NF, keys, relationships | COMPLETE | `docs/erd.md`, `docs/data-dictionary.pdf` |
| Constraints in DB + app | COMPLETE | EF config + migrations |
| RESTful API + Swagger | COMPLETE | `Program.cs`, controllers |
| Frontend reusable components/routing/validation | PARTIAL | Frontend pages; role nav to verify |
| Security (hashed passwords, server RBAC) | COMPLETE | `Program.cs`, `DbSeeder.cs` |
| Usability (loading/empty/error states) | PARTIAL | Frontend pages |
| Code/repo (README, commits) | COMPLETE | `README.md` |

**Overall:** Deliverables 1 and 2 are complete. Deliverable 3 requires the team to produce the actual Figma file/link using the provided specification and prototype.