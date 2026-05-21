# CertFlow — Certification, Claims & Skills Tracking Portal

CertFlow is an MVP internal portal for managing employee certifications, reimbursement claims, evidence attachments, approvals, and bonus tracking.

## Stack

- Backend: .NET 8 Web API, EF Core, PostgreSQL, Swagger
- Frontend: Angular 17 standalone components, Angular Material
- Database: PostgreSQL via Docker Compose
- Basic login/register flow with password hashing

## Included MVP features

- Certificate catalog
- Assign certificate to current employee
- Employee certification list
- Submit reimbursement claim
- Upload evidence endpoint on backend
- Approval workflow: Manager → HR → Finance
- Mark claim as paid
- Dashboard summary
- Seed demo users and certificates

## Users

New users can register from the UI. Passwords must be longer than 6 characters.

Seed users are available for testing. Each seed user uses password `password1`.

| Role | Email |
|---|---|
| Employee | employee@company.local |
| Manager | manager@company.local |
| HR | hr@company.local |
| Finance | finance@company.local |
| Admin | admin@company.local |

## Run locally

### 1. Start PostgreSQL

```bash
cd docker
docker compose up -d
```

### 2. Run backend

```bash
cd ../backend/CertFlow.Api
dotnet restore
dotnet run
```

Open Swagger:

```text
http://localhost:5088/swagger
```

The app auto-runs migrations and seed data on startup.

### 3. Run frontend

```bash
cd ../../frontend/certflow-ui
npm install
npm start
```

Open:

```text
http://localhost:4200
```

## Suggested first demo flow

1. Open Catalog as Employee.
2. Assign `Azure Developer Associate` to yourself.
3. Go to Claims and submit an exam fee claim.
4. Switch to Manager and approve.
5. Switch to HR and approve.
6. Switch to Finance and approve.
7. Mark claim as paid.

## API overview

### Certificates

- `GET /api/certificates`
- `POST /api/certificates`

### My certifications

- `GET /api/my-certifications`
- `POST /api/my-certifications`
- `POST /api/my-certifications/{id}/passed`

### Claims

- `GET /api/claims/mine`
- `GET /api/claims/pending-approvals`
- `POST /api/claims`
- `POST /api/claims/{id}/evidence`
- `POST /api/claims/{id}/approve`
- `POST /api/claims/{id}/paid`

### Dashboard

- `GET /api/dashboard/summary`

### Auth

- `POST /api/auth/register`
- `POST /api/auth/login`

## Production hardening TODOs

- Replace basic local auth with Microsoft Entra ID / Azure AD
- Add proper role/permission policy checks
- Add audit log for every decision and file upload
- Store attachments in Azure Blob Storage, S3, or MinIO
- Add file type/size validation and antivirus scan
- Add manager hierarchy from HRIS or Entra ID
- Add notifications via email/Teams
- Add Excel export for Finance/Payroll
- Add budget limits per team/department
- Add certificate expiry reminders
- Add tests and CI pipeline


## Run full stack with Docker Compose

From the project root:

```bash
docker compose -f docker-compose.full.yml up --build
```

Then open:

```text
http://localhost:4200
http://localhost:5088/swagger
```

If PostgreSQL was created in a bad state while testing, reset it with:

```bash
docker compose -f docker-compose.full.yml down -v
docker compose -f docker-compose.full.yml up --build
```
