# Task/To-Do CRUD Management

Per-user task management with CRUD operations and strict ownership enforcement.

The source specification is [docs/requirements/TaskTo-Do-CRUD-Management.md](docs/requirements/TaskTo-Do-CRUD-Management.md). Approved decisions are in [docs/decisions/decision-log.md](docs/decisions/decision-log.md).

## Run

From the repository root:

- Restore dependencies: `dotnet restore TaskToDoManagement.sln` and `npm ci --prefix frontend`
- Backend: `dotnet run --project backend/src/TaskToDo.Api/TaskToDo.Api.csproj`
- Frontend: `npm run dev --prefix frontend`

## Test

Backend tests: `dotnet test backend/tests/TaskToDo.Tests/TaskToDo.Tests.csproj`

Frontend behavior: manual verification, as specified in [docs/test-plan.md](docs/test-plan.md).

## Story point estimation

| Factor | Your Assessment |
|---|---|
| Complexity | |
| Effort | |
| Uncertainty / Risk | |
| Your Estimate (points) | |
| Rationale | |

## Open questions

- The exact frontend development origin, JWT issuer, audience, and signing-key configuration names are not specified; configure them only when the project setup or user provides them.
