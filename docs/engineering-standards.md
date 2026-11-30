# Engineering Standards

These standards apply to the task CRUD project and complement the specification and decision log. If a standard conflicts with them, stop and ask for approval.

## General

- Prefer readable code over clever code, with clear names and small methods.
- Comments explain why, never what. Do not leave commented-out code.
- Apply SOLID: one responsibility per handler and dependency injection for infrastructure. Do not add an interface with only one implementation.
- Apply YAGNI and KISS.

## Backend

- Do not use exceptions for expected outcomes. Handlers return explicit results for not-found and validation failures; exceptions are only for unexpected 500 responses.
- Never expose entities. Map explicitly to request and response DTOs.
- Use structured `ILogger` message templates. Never log tokens, credentials, or task content.
- Use async all the way down and pass a `CancellationToken` to every EF call.

## Data access

- Every task query filters by both `Id` and `OwnerId`; never load a task and check ownership afterward.
- Generate migrations with `dotnet ef`; never write or edit migrations by hand.

## Security

- Fully validate JWT issuer, audience, lifetime, and signing key.
- Never commit the signing key. Use user-secrets or untracked app settings.
- Restrict CORS to the frontend development origin; never allow any origin.
- Error responses never leak stack traces or internal details.

## API contract

- Routes and status codes must match the spec and decision log and be verified in Swagger.
- Use camel-case JSON.
- Every endpoint declares its possible OpenAPI responses.

## Frontend

- Components are for presentation; logic belongs in hooks and HTTP belongs in the API layer.
- Use TanStack Query with one query-key convention. Use `onMutate`, `onError`, and `onSettled` for optimistic updates.
- Convert typed ProblemDetails errors into user-friendly toasts; never show raw errors.
- No new UI or routing libraries without approval.
- Use stable list keys and avoid expensive work during render.

## Tests

- Follow TDD for backend handlers and scenarios D48–D52: tests are written and approved before implementation starts.
- A TDD failure must be an assertion failure for missing behavior, not a compilation or test-code failure.
- Do not write tests first for scaffolding, configuration, or UI layouts.
- Use Arrange/Act/Assert with one behavior per test.
- Use a fresh SQLite in-memory connection per test; do not share state.
- Use a fake `TimeProvider` for deterministic timestamps.
- Never mock `DbContext`. Tag each scenario test with its D48–D52 ID.
- Verify behavior, including status codes and persisted state, not implementation details.
- Frontend behavior remains manual because no frontend test framework is specified.

## Definition of done

- One task, one approved issue, one branch, and one small PR.
- All tests pass.
- Use conventional commit prefixes: `feat:`, `fix:`, `test:`, `docs:`, `chore:`.
- No new NuGet or npm packages without approval.

## Open questions

- The exact frontend development origin, JWT issuer, audience, and signing-key configuration names are not specified; configure them only when the project setup or user provides them.
