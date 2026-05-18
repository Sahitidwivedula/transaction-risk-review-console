# Transaction Risk Review Console

A full-stack banking-style transaction risk review demo application built with Angular, ASP.NET Core Web API, EF Core, SQL Server, Playwright, and a small AI-assisted risk summary feature.

## What the app does

The application simulates an internal banking analyst workflow:

- View a risk operations dashboard
- Review flagged transactions
- Search and filter by risk level/status
- Open transaction details
- Review risk flags and customer transaction history
- Add analyst notes
- Approve, escalate, or reject transactions
- Generate an AI-assisted risk summary
- Validate the main workflow using Playwright E2E tests

## Quality fixes included

This version includes the critical and major code review fixes:

- Global backend exception-handling middleware
- Config-driven CORS policy instead of hardcoded `AllowAnyHeader/AllowAnyMethod`
- Built-in API rate limiting
- Backend input validation using DataAnnotations on review requests
- Backend logging in transaction and AI services
- Removed unused `User` model/table
- Safer EF Core query loading with `AsNoTracking()` and `AsSplitQuery()` where appropriate
- Improved AI service error handling and logging
- Frontend subscription cleanup using `takeUntil`
- Frontend API error handling and loading states
- Type-safe frontend review action helper
- Fixed Review Queue `View Details` button layout
- Corrected Playwright tests to wait for real API responses and table data before asserting
- Local Angular API URL uses `http://localhost:5138/api` to avoid local HTTPS certificate issues in Playwright

## Prerequisites

- .NET 8 SDK
- Node.js 20 LTS recommended for Angular 17
- npm
- Angular CLI
- Docker Desktop

## 1. Start SQL Server with Docker

If the container does not exist yet:

```bash
docker run --platform linux/amd64 \
  -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=RiskReview@12345" \
  -p 1433:1433 \
  --name riskreview-sql \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

If the container already exists:

```bash
docker start riskreview-sql
```

Confirm it is running:

```bash
docker ps
```

## 2. Run backend

Open a terminal from the project root:

```bash
cd backend/TransactionRisk.Api
dotnet restore
dotnet run
```

Backend URLs:

```text
http://localhost:5138
https://localhost:7138
```

Swagger:

```text
https://localhost:7138/swagger
```

The backend automatically creates and seeds the SQL Server database on startup.

## 3. Run frontend

Open a second terminal from the project root:

```bash
cd frontend
npm install
npm start
```

UI:

```text
http://localhost:4200
```

The Angular app calls the local backend at:

```text
http://localhost:5138/api
```

## 4. Run Playwright tests

Keep Docker, backend, and frontend running.

Open a third terminal:

```bash
cd frontend
npx playwright install
npm run test:e2e
```

To see browser automation visually:

```bash
npm run test:e2e:headed
```

The Playwright tests verify:

1. Dashboard loads with API summary cards
2. High-risk transaction filtering works
3. Analyst can open a transaction and escalate it

## AI summary note

The AI feature works in demo mode without an OpenAI key. If no key is configured, the backend returns a safe fallback risk summary.

To use a real OpenAI key later, configure:

```json
"OpenAI": {
  "ApiKey": "YOUR_API_KEY",
  "Model": "gpt-4o-mini",
  "Endpoint": "https://api.openai.com/v1/chat/completions"
}
```

Do not commit real API keys to GitHub.

## Clean before GitHub upload

Do not upload generated folders. They are ignored by `.gitignore`.

Safe to remove before pushing:

```bash
rm -rf frontend/node_modules
rm -rf frontend/.angular
rm -rf frontend/dist
rm -rf frontend/test-results
rm -rf frontend/playwright-report
rm -rf backend/TransactionRisk.Api/bin
rm -rf backend/TransactionRisk.Api/obj
rm -rf .vs
```

They can be recreated with:

```bash
npm install
dotnet restore
```
