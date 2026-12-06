# SCMS Final Submission Package

## Submission Contents

### 1. Source Code Repository
- **GitHub:** https://github.com/daveontrack/SCMS
- README with setup and run instructions: `README.md`
- Contains backend, frontend, database migrations, tests, documentation, and setup instructions.

### 2. Backend
- API project: `backend/SCMS.Api`
- Solution: `backend/SCMS.sln`
- Automated tests: `backend/tests/SCMS.Tests`
- Reported test result: 118 passed.

### 3. Frontend
- Project: `frontend`
- Automated tests: `npm test`
- Reported test result: 34 passed.
- Production build: `npm run build`

### 4. Database
- Database engine: Supabase PostgreSQL (approved by the instructor as an alternative to SQL Server).
- EF Core migrations: `backend/SCMS.Api/Migrations/`
- Database verification scripts: `database/scripts/`
- Logical schema documentation: `docs/database/`
- Administrator account seeded through `DbSeeder`.
- Database credentials and JWT configuration are supplied through User Secrets or environment variables and are not committed to GitHub.

**Database documentation files:**
- `docs/database/logical-erd.md`
- `docs/database/logical-erd.mmd`
- `docs/database/logical-erd.pdf`
- `docs/database/data-dictionary.md`
- `docs/database/data-dictionary.pdf`
- `docs/database/normalization-analysis.md`
- `docs/database/completeness-checklist.md`

**Verification note:** The schema documentation is based on EF Core configurations and migrations. Live Supabase schema verification should be completed using `database/scripts/verify-database.sql`.

### 5. Deliverable 1 – Mini Software Requirements Specification
- PDF: `docs/mini-srs.pdf`

### 6. Deliverable 2 – Logical Database Schema and Data Dictionary
- ERD: `docs/database/logical-erd.pdf`
- Editable ERD source: `docs/database/logical-erd.mmd`
- Data dictionary: `docs/database/data-dictionary.pdf`
- Normalization analysis: `docs/database/normalization-analysis.md`
- Completeness checklist: `docs/database/completeness-checklist.md`

### 7. Deliverable 3 – User Interface Design (Figma)
- Design specification: `docs/figma-ui-design-spec.md`
- Supporting HTML prototype: `docs/ui-prototype/`
- Figma design file:  
  https://www.figma.com/design/MTlAU9zvxmtumy26Q1AgRQ/Untitled?node-id=3-99
- Interactive Figma prototype (start here):  
  https://www.figma.com/proto/MTlAU9zvxmtumy26Q1AgRQ/Untitled?node-id=3-1085&p=f&t=iRoR6pHZtcIWyUGh-1&scaling=min-zoom&content-scaling=fixed&page-id=0%3A1&starting-point-node-id=3%3A99&show-proto-sidebar=1

### 8. Deliverable 4 – Final System Demonstration
- Demo script: `docs/demo-script.md`
- Demo accounts for all four roles will be prepared before the presentation.
- Passwords will be provided securely during the demonstration and will not be committed to the repository.

## Demo Login Accounts

| Role | Username | Password |
|---|---|---|
| Administrator | admin (or configured username) | Provided during demo |
| Manager | Created before demo | Provided during demo |
| Cashier | Created before demo | Provided during demo |
| Inventory Staff | Created before demo | Provided during demo |

## Pre-Demo Checklist

- [ ] Configure the PostgreSQL connection string and JWT key using User Secrets or environment variables.
- [ ] Apply database migrations and seed the Administrator account.
- [ ] Create Manager, Cashier, and Inventory Staff demo accounts.
- [ ] Seed sample categories, products, customers, suppliers, and sales.
- [ ] Verify the backend test suite.
- [ ] Verify the frontend test suite.
- [ ] Run the production frontend build.
- [ ] Test login and role-based permissions for all four roles.
- [ ] Rehearse the 15-minute demonstration using `docs/demo-script.md`.
- [ ] Confirm the Figma design and prototype links open for the instructor without requesting unauthorized access.
- [ ] Confirm the GitHub repository is accessible to the instructor.
- [ ] Confirm all final documentation and source changes are committed and pushed.
