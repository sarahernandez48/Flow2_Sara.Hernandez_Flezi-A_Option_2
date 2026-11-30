# Task/To-Do CRUD Management

Per-user task management with CRUD operations and strict ownership enforcement.

The source specification is [docs/requirements/TaskTo-Do-CRUD-Management.md](docs/requirements/TaskTo-Do-CRUD-Management.md). Approved decisions are in [docs/decisions/decision-log.md](docs/decisions/decision-log.md), including the runtime configuration in D70–D74.

## Setup

After completing T1 of the [implementation plan](docs/implementation-plan.md), set the JWT signing key from the API project. Use a random value of at least 256 bits and keep it only in user-secrets:

```text
dotnet user-secrets set "Jwt:SigningKey" "$(openssl rand -base64 32)" --project backend/src/TaskToDo.Api/TaskToDo.Api.csproj
```

The signing key is stored in local user-secrets and is never committed to the repository, so credentials are not exposed in source control.

The frontend reads its API URL from `frontend/.env`. Copy `frontend/.env.example` to that untracked file before starting Vite.

## Run

From the repository root:

- Restore dependencies: `dotnet restore TaskToDoManagement.sln` and `npm ci --prefix frontend`
- Backend: `dotnet run --project backend/src/TaskToDo.Api/TaskToDo.Api.csproj`
- Frontend: `npm run dev --prefix frontend`
- Migrations: `dotnet ef database update --project backend/src/TaskToDo.Api/TaskToDo.Api.csproj`

## Test

Backend tests: `dotnet test backend/tests/TaskToDo.Tests/TaskToDo.Tests.csproj`

Frontend behavior: manual verification, as specified in [docs/test-plan.md](docs/test-plan.md).

## Story point estimation

| Factor | Your Assessment |
| :---- | :---- |
| **Complexity** *(how hard is the logic?)* | *3 — Simple business rules; the non-trivial parts are query-level ownership enforcement and optimistic UI rollback.* |
| **Effort** *(how much work / how many parts?)* | *5 — Two applications (API + React client), JWT auth, four endpoints, validation, error handling, optimistic frontend, and test-first coverage of the five spec scenarios and ownership.* |
| **Uncertainty / Risk** *(unknowns, dependencies?)* | *3 — Design ambiguities resolved during planning; remaining risk is the optimistic update/rollback behavior and first-time JWT setup.* |
| **Your Estimate (points)** | *5* |
| **Rationale** | 5 points. The core scope goes beyond basic CRUD: JWT authentication with development users, strict per-user ownership enforced at query level, validation, status filtering, idempotent updates, structured error handling, and an optimistic frontend with rollback, per-task request locking and user feedback, plus test-first coverage of the five spec scenarios and ownership. The business logic itself is simple, and the main ambiguities (auth approach, 403 vs 404, PUT semantics, test strategy) were resolved during design, keeping uncertainty low. Effort is the dominant factor, so the estimate follows it. Deferred extensions (E1 uniqueness with TaskDate, E2 pagination, E3 cross-tab sync) are excluded from this estimate. |

## Configuration decisions

See D70–D74 in [docs/decisions/decision-log.md](docs/decisions/decision-log.md) for the development URLs, JWT settings, signing-key policy, CORS origin, and frontend environment configuration.
