# Task/To-Do CRUD Management

Per-user task management with CRUD operations and strict ownership enforcement.

The source specification is [docs/requirements/TaskTo-Do-CRUD-Management.md](docs/requirements/TaskTo-Do-CRUD-Management.md). Approved decisions are in [docs/decisions/decision-log.md](docs/decisions/decision-log.md), including the runtime configuration in D70–D74.

## Setup

After completing T1 of the [implementation plan](docs/implementation-plan.md), set the JWT signing key from the API project:

```text
dotnet user-secrets set "Jwt:SigningKey" "$(openssl rand -base64 32)" --project backend/src/TaskToDo.Api/TaskToDo.Api.csproj
```

The signing key is stored in local user-secrets and is never committed to the repository, so credentials are not exposed in source control.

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

## Configuration decisions

See D70–D74 in [docs/decisions/decision-log.md](docs/decisions/decision-log.md) for the development URLs, JWT settings, signing-key policy, CORS origin, and frontend environment configuration.
