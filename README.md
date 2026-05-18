# Transaction Risk Review Console

A banking-style full-stack application for reviewing flagged transactions, documenting analyst decisions, and generating AI-assisted risk summaries.

This project was built to demonstrate practical experience with Angular, ASP.NET Core Web API, C#, SQL Server, Entity Framework Core, Playwright, and a small AI integration.

---

## Project Overview

Transaction Risk Review Console is an internal analyst workflow application. It allows a risk or fraud analyst to review suspicious transactions, inspect transaction details, review risk flags and customer history, add analyst notes, and approve, escalate, or reject a transaction.

The AI feature is intentionally small and supportive. It generates a plain-English explanation of why a transaction may be risky, but the final decision remains with the analyst.

---

## Key Features

- Risk operations dashboard with summary metrics
- Transaction review queue
- Search and filter by risk level/status
- Transaction detail view
- Risk flags and customer transaction history
- Analyst notes
- Approve, escalate, and reject workflow
- Audit-style review action history
- AI-assisted risk summary feature
- Swagger API documentation
- Playwright end-to-end tests
- SQL Server database using Docker

---

## Technology Stack

### Frontend

- Angular
- TypeScript
- Angular Router
- Angular Forms
- CSS

### Backend

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Global exception handling middleware
- Logging
- Input validation
- Rate limiting

### Database

- SQL Server running in Docker
- EF Core data access
- Seeded demo transaction data

### Testing

- Playwright end-to-end tests

### AI Integration

- OpenAI-compatible API support
- Safe fallback summary when no API key is configured

---

## Project Structure

```text
transaction-risk-review-console-fullstack/
├── backend/
│   └── TransactionRisk.Api/
│       ├── Configuration/
│       ├── Controllers/
│       ├── Data/
│       ├── Dtos/
│       ├── Middleware/
│       ├── Models/
│       ├── Services/
│       ├── Program.cs
│       ├── appsettings.json
│       └── TransactionRisk.Api.csproj
│
├── frontend/
│   ├── e2e/
│   ├── src/
│   │   ├── app/
│   │   │   ├── core/
│   │   │   ├── features/
│   │   │   ├── app.component.ts
│   │   │   └── app.routes.ts
│   │   └── environments/
│   ├── angular.json
│   ├── package.json
│   └── playwright.config.ts
│
├── README.md
└── .gitignore
```

---

## Backend API Endpoints

### Dashboard

```text
GET /api/Dashboard/summary
```

Returns dashboard metrics such as total transactions, pending reviews, escalated items, and high-risk count.

### Transactions

```text
GET /api/Transactions
GET /api/Transactions/{id}
POST /api/Transactions/{id}/approve
POST /api/Transactions/{id}/escalate
POST /api/Transactions/{id}/reject
POST /api/Transactions/{id}/ai-risk-summary
```

The transaction APIs support listing transactions, filtering/searching, viewing transaction detail, submitting analyst decisions, and generating an AI risk summary.

---

## Database Design

The SQL Server database includes these main tables:

- Transactions
- RiskFlags
- ReviewActions
- CustomerTransactionHistories

Relationship summary:

- One transaction can have multiple risk flags.
- One transaction can have multiple review actions.
- One transaction can have multiple customer history records.

The database is automatically created and seeded with demo records when the backend starts.

---

## AI Integration

The AI feature is exposed through:

```text
POST /api/Transactions/{id}/ai-risk-summary
```

The backend loads transaction details, risk flags, risk score, and customer history, then creates a plain-English risk explanation for the analyst.

Important design decision:

- AI does not approve, reject, or escalate transactions.
- AI only summarizes risk factors.
- The analyst remains responsible for the final decision.

If no API key is configured, the application returns a safe fallback summary so the demo still works locally.

OpenAI configuration is located in:

```text
backend/TransactionRisk.Api/appsettings.json
```

Example:

```json
"OpenAI": {
  "ApiKey": "",
  "Model": "gpt-4o-mini",
  "Endpoint": "https://api.openai.com/v1/chat/completions"
}
```

Do not commit real API keys.

---

## Prerequisites

Install the following before running the application:

- .NET 8 SDK
- Node.js 20 LTS recommended
- npm
- Angular CLI
- Docker Desktop
- Git

---

## Local Setup and Run Instructions

### 1. Start SQL Server in Docker

If the container already exists:

```bash
docker start riskreview-sql
```

If the container does not exist, create it:

```bash
docker run --platform linux/amd64 \
  -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=RiskReview@12345" \
  -p 1433:1433 \
  --name riskreview-sql \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

Confirm it is running:

```bash
docker ps
```

---

### 2. Run Backend

From the project root:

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

---

### 3. Run Frontend

Open a new terminal from the project root:

```bash
cd frontend
npm install
npm start
```

Frontend URL:

```text
http://localhost:4200
```

---

### 4. Run Playwright Tests

Keep Docker, backend, and frontend running. Then open a new terminal:

```bash
cd frontend
npx playwright install
npm run test:e2e
```

To run tests visually:

```bash
npm run test:e2e:headed
```

Expected result:

```text
3 passed
```

---

## Demo Flow

A suggested demo flow:

1. Open Swagger and show available APIs.
2. Open Angular UI at `http://localhost:4200`.
3. Show the dashboard metrics.
4. Open the transaction review queue.
5. Filter high-risk transactions.
6. Open transaction details.
7. Review risk flags and customer history.
8. Add analyst notes.
9. Escalate the transaction.
10. Generate the AI risk summary.
11. Run Playwright tests to show end-to-end validation.

---

## Security

- This project uses only demo seed data.
- No real customer, banking, or transaction data is included.

---

## Architecture Summary

```text
Angular UI
   ↓
Angular Service
   ↓
ASP.NET Core Controller
   ↓
Backend Service Layer
   ↓
Entity Framework Core
   ↓
SQL Server Database
```

Example escalation flow:

```text
Escalate button
   ↓
Angular submitDecision('escalate')
   ↓
POST /api/Transactions/{id}/escalate
   ↓
TransactionsController
   ↓
TransactionService.AddReviewActionAsync
   ↓
Update transaction status and insert review history
   ↓
Save changes to SQL Server
   ↓
Return updated transaction to Angular
```