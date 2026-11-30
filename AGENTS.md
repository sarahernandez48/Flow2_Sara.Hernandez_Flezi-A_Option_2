# Codex instructions

## Project summary

Per-user task/to-do CRUD manager with strict ownership enforcement.
Read the [spec](docs/requirements/TaskTo-Do-CRUD-Management.md), [decision log](docs/decisions/decision-log.md), [engineering standards](docs/engineering-standards.md), [implementation plan](docs/implementation-plan.md), [test plan](docs/test-plan.md), and [ADRs](docs/adr/README.md); do not copy or override them here.

## Source-of-truth precedence

- The spec (`docs/requirements/TaskTo-Do-CRUD-Management.md`) defines WHAT to build.
- The decision log (`docs/decisions/decision-log.md`) defines HOW. Where the spec allows options (e.g. 403/404), the log's choice is binding; this is a refinement, not a conflict.
- ADRs explain rationale; the test plan and traceability matrix define verification. They never override the log.
- The user's instruction in the current task overrides documents only for that task; if it contradicts a document, point it out before proceeding.
- If the spec and the log genuinely contradict each other, or something is not covered, stop and ask.
- If sources conflict or behavior is unspecified, stop and ask; do not invent a decision. This file governs working practices and scope.

## Stack

.NET Minimal API, EF Core, SQLite, FluentValidation; React, Vite, TypeScript, TanStack Query; xUnit with SQLite in-memory.

## Commands (from repository root)

- Restore: `dotnet restore TaskToDoManagement.sln` and `npm ci --prefix frontend`
- Run backend: `dotnet run --project backend/src/TaskToDo.Api/TaskToDo.Api.csproj`
- Run frontend: `npm run dev --prefix frontend`
- Run backend tests: `dotnet test backend/tests/TaskToDo.Tests/TaskToDo.Tests.csproj`

## Critical rules

- Derive `OwnerId` only from JWT claims; every task query filters by both task ID and owner ID before loading or changing data.
- Return 404 for missing/cross-owner tasks; no GetById endpoint. PUT sends title, description, and status.
- Use async EF calls with `CancellationToken`; never mock `DbContext`; use fresh SQLite in-memory state per test.
- Never commit secrets or log tokens, credentials, or task content; do not expose entities or internal error details.

## Scope and working rules

- No new packages, endpoints, fields, libraries, or out-of-task changes without approval; follow D69 structure.
- JSON uses camel-case `createdAt`/`updatedAt`; do not implement Low-priority decisions without approval.
- Always propose the plan and files to touch, then wait for approval; only touch approved files.
- Never commit or push. Run tests before saying work is done and report deviations.

## Fixed report format

Every completion report must use exactly: `Changed`, `Checks`, `Deviations`, `Open questions`.
