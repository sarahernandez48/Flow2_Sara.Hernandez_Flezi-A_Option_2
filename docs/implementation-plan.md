# Implementation plan

This plan is based on decision-log decisions D01–D74 and the task specification. Work is executed in order, one task at a time. Each task is independently reviewable in one small branch and one small PR. No task starts until the preceding task is reviewed and accepted.

## Execution rules

- Codex proposes the files to touch for the current task and waits for approval before editing.
- The signing key is never generated, guessed, written to the repository, or exposed by Codex. The API must fail fast when it is missing.
- Backend task logic is test-first: Codex writes the approved tests first; implementation begins only after human review and approval of those tests.
- Endpoint mapping remains separate from handler logic.
- Low-priority decisions are extensions, not implementation tasks, and require separate approval.

## T1 — Scaffold and runtime configuration

### Scope

Create the D69 solution/project structure and baseline backend, frontend, and test projects. Configure the .NET Minimal API, EF Core SQLite registration, Swagger/OpenAPI, fixed ports, settings binding, user-secrets support, JWT validation configuration, CORS, centralized unexpected-error handling, and the frontend environment template. The API must refuse to start when `Jwt:SigningKey` is missing. Do not create the key.

### Decision IDs

D01–D06, D17, D33–D36, D69–D74.

### Acceptance criteria

- [ ] The project tree follows the indicative D69 structure.
- [ ] Backend is a .NET Minimal API and frontend is React + Vite + TypeScript.
- [ ] EF Core is configured for SQLite and xUnit test project dependencies are present.
- [ ] Swagger/OpenAPI is available and the backend listens at `http://localhost:5080`.
- [ ] `Jwt` settings use `Issuer=TaskToDo.Api`, `Audience=TaskToDo.Web`, `ExpiryMinutes=60`, and a user-secrets-only `SigningKey`.
- [ ] Startup fails clearly when the signing key is missing; Codex does not create or print it.
- [ ] CORS allows only `http://localhost:5173`.
- [ ] `VITE_API_BASE_URL` is documented in `.env.example`; a real `.env` remains untracked.
- [ ] Unexpected exceptions use centralized 500 handling without internal details.

### Human steps

- [ ] After T1 is accepted, set the signing key manually with `dotnet user-secrets` using a random value of at least 256 bits; do not send the value to Codex.
- [ ] Confirm the local user-secrets setup and approve the configured development URLs.

## T2 — Authentication and current-user identity

### Scope

Implement the development authentication flow with 2–3 predefined users, JWT Bearer validation, current-user extraction, and the development login endpoint. Keep authentication separate from task features.

### Decision IDs

D07–D09, D71–D72.

### Acceptance criteria

- [ ] Missing, invalid, or expired JWTs return 401.
- [ ] Issuer, audience, lifetime, and signing key are fully validated.
- [ ] `OwnerId` is derived exclusively from JWT claims and cannot be selected by the client.
- [ ] Development users and login contracts follow the D69 authentication structure.
- [ ] No signing key or credential is committed, logged, or returned.

### Human steps

- [ ] Review the authentication claims and predefined development-user behavior.
- [ ] Confirm the manual user-secret key is available locally before running authenticated flows.

## T3 — Domain model, persistence, and migrations

### Scope

Implement the core task entity, status values, EF Core context/configuration, indexes, status check constraint, UTC timestamps, deterministic ordering, and migration workflow. Keep the deferred `TaskDate` and uniqueness decisions out of core scope.

### Decision IDs

D12–D19, D55–D59 excluded as deferred, D60–D65 excluded as deferred.

### Acceptance criteria

- [ ] Task identity is UUID and the model contains the D13 fields.
- [ ] Title and description boundaries, status values, default status, timestamps, and the status database check are represented.
- [ ] Core ordering is `CreatedAtUtc DESC, Id DESC`.
- [ ] Migrations are generated with `dotnet ef` and are not hand-written or hand-edited.
- [ ] No `TaskDate`, uniqueness, or pagination fields are added.

### Human steps

- [ ] Review the generated migration before it is applied.
- [ ] Approve any required local database initialization step.

## T4 — Backend tests first

### Scope

Create the xUnit test foundation and write the backend tests before task-handler implementation. Cover all five spec scenarios, ownership, validation, persistence, status transitions, idempotent PUT behavior, and status filtering. Use direct handler tests with real SQLite in-memory persistence. Create handler and request signatures as compile-only stubs (no logic) so tests compile and fail. Handler tests assert result types (e.g. NotFound, ValidationFailed); HTTP status codes are mapped and verified in T6.

### Decision IDs

D05, D14–D16, D21, D25, D29, D48–D53.

### Acceptance criteria

- [ ] Each test follows Arrange/Act/Assert and verifies one behavior.
- [ ] Each test uses a fresh SQLite in-memory connection and no shared state.
- [ ] `DbContext` is never mocked; the ownership query executes against SQLite.
- [ ] Tests cover D48 whitespace-only title producing a validation failure.
- [ ] Tests cover D49 user B update/delete of user A's task producing a NotFound result with unchanged state.
- [ ] Tests cover D50 explicit `open → done → open` PUT and identical retry idempotency.
- [ ] Tests cover D51 delete of a nonexistent ID producing a NotFound result.
- [ ] Tests cover D52 current-user ownership plus `status=open` filtering.
- [ ] Scenario tests are tagged with their D48–D52 IDs.
- [ ] A fake `TimeProvider` makes timestamps deterministic.
- [ ] Tests verify behavior and persisted state, not implementation details.
- [ ] Tests compile against the stubs and fail for the expected reason before T5 starts.

### Human steps

- [ ] Review and approve the tests. T5 cannot start until this approval is explicit.

## T5 — Task handlers and validation implementation

### Scope

Implement create, list, update, and delete handler logic and FluentValidation rules against the approved tests. Apply ownership in the query itself, explicit result handling for expected failures, full-state PUT semantics, and no GetById handler.

### Decision IDs

D10–D11, D14–D16, D18–D19, D21–D26, D28–D32, D36, D48–D53.

### Acceptance criteria

- [ ] Every task read/write query filters by task ID and authenticated owner ID before materializing or changing data.
- [ ] Missing and cross-owner update/delete operations return explicit 404 results.
- [ ] Validation returns explicit 400 results; expected outcomes do not use exceptions.
- [ ] PUT accepts the complete editable state and identical requests do not toggle status again.
- [ ] List supports the optional `open`/`done` status filter and rejects invalid filter values with 400.
- [ ] No `GET /tasks/{id}` or GetById handler is added.
- [ ] All EF calls are asynchronous with a propagated `CancellationToken`.
- [ ] Approved T4 tests pass.

### Human steps

- [ ] Review the handler/query implementation and confirm the ownership predicate is present in each relevant query.

## T6 — Endpoint mapping, DTOs, and API contract

### Scope

Implement the four task endpoints as thin HTTP mappings over the handlers. Add request/response DTO mapping, ProblemDetails-style errors, camel-case JSON names, response declarations, and Swagger documentation.

### Decision IDs

D20–D35, D68.

### Acceptance criteria

- [ ] `POST /tasks` returns 201 with the created resource.
- [ ] `GET /tasks` returns 200 and only the authenticated user's tasks.
- [ ] `PUT /tasks/{id}` returns 200 and uses full desired editable state.
- [ ] `DELETE /tasks/{id}` returns 204.
- [ ] Declared 400, 401, 404, and 500 responses match the decision log for each endpoint.
- [ ] Entities are never exposed directly; mapping uses explicit DTOs.
- [ ] JSON exposes `createdAt` and `updatedAt`; C# UTC property names remain internal.
- [ ] Swagger lists routes, request/response models, and possible responses.
- [ ] Endpoint files remain separate from handler files.

### Human steps

- [ ] Review Swagger against the specification and decision log.
- [ ] Manually verify unauthenticated requests return 401 without exposing internals.

## T7 — Frontend foundation and basic CRUD

### Scope

Build the frontend authentication/configuration foundation and the basic task screens and CRUD interactions: add, list, inline edit, status toggle, delete, empty state, completed-task distinction, and optional status filters. Keep presentation, hooks, and API access separated.

### Decision IDs

D04, D07–D08, D37–D40, D68, D70, D74.

### Acceptance criteria

- [ ] Frontend runs on `http://localhost:5173` and reads `VITE_API_BASE_URL` from environment configuration.
- [ ] JWT-aware API access and development login are represented in the D69 frontend structure.
- [ ] Users can add, list, inline-edit, toggle, and delete tasks through the API.
- [ ] Open and done tasks are visually distinct; an empty state is shown when appropriate.
- [ ] Optional All/Open/Done filtering does not violate the API status-filter contract.
- [ ] Components present UI, hooks hold logic, and the API layer performs HTTP calls.
- [ ] List items have stable keys and rendering avoids unnecessary expensive work.

### Human steps

- [ ] Create the untracked frontend `.env` from `.env.example` and set the local API base URL.
- [ ] Manually review the basic CRUD screens and accessibility of the task controls.

## T8 — Optimistic mutations, concurrency, and feedback

### Scope

Add TanStack Query mutation behavior for optimistic updates, rollback, per-task pending-request locks, already-deleted reconciliation, and success/error/informational toasts. Convert ProblemDetails errors to user-friendly messages.

### Decision IDs

D37, D41–D47.

### Acceptance criteria

- [ ] One consistent TanStack Query key convention is used.
- [ ] Mutations use `onMutate`, `onError`, and `onSettled` appropriately.
- [ ] Failed edits restore previous values and failed status updates restore previous status.
- [ ] Failed deletes other than 404 restore the removed task.
- [ ] DELETE 404 keeps the task removed and shows an informational toast.
- [ ] A per-task lock prevents duplicate rapid requests without locking the whole list.
- [ ] Write operations show appropriate success, error, or informational feedback.
- [ ] Raw ProblemDetails or internal errors are never shown to users.
- [ ] Frontend manual checks in the test plan pass.

### Human steps

- [ ] Manually verify rapid double-clicks, rollback behavior, and delete reconciliation.
- [ ] Review toast wording and confirm no raw error content is exposed.

## T9 — Cross-cutting verification and release checks

### Scope

Run the approved backend tests, verify the API contract in Swagger, exercise the frontend manual checks, verify security/configuration boundaries, and confirm the implementation remains within D01–D74 High scope.

### Decision IDs

D08, D10–D11, D17–D19, D33–D35, D41–D47, D48–D53, D68–D74.

### Acceptance criteria

- [ ] All automated backend tests pass.
- [ ] All five scenario checks and four edge-case checks are accounted for.
- [ ] Swagger routes/statuses and JSON names match the contract.
- [ ] Startup fails when the signing key is absent and succeeds only with the user-provided secret.
- [ ] CORS accepts only `http://localhost:5173`.
- [ ] No secrets, tokens, credentials, task content, stack traces, or internal details are exposed.
- [ ] No deferred Low-priority feature is implemented.

### Human steps

- [ ] Run the manual frontend verification checklist and approve the release candidate.
- [ ] Confirm the signing key remains only in local user-secrets and that `.env` is untracked.

## T10 — README and handoff

### Scope

Finish the README with the confirmed restore, run, and test commands, the completed estimation table, links to the specification and design documents, and any remaining open questions.

### Decision IDs

D54, D69–D74.

### Acceptance criteria

- [ ] README contains working backend/frontend restore and run commands.
- [ ] README contains the backend test command and states frontend behavior is manual.
- [ ] Estimation table is completed as required by the specification.
- [ ] README links to the spec, decision log, engineering standards, test plan, ADRs, and this implementation plan.
- [ ] No placeholder commands remain.

### Human steps

- [ ] Review and approve the final estimation rationale and README wording.

## Deferred extensions

These are not tasks in the core plan and require separate approval after core completion.

### E1 — Task uniqueness

Decision IDs: D55–D59. Add explicit `TaskDate`, normalized case-insensitive title uniqueness per owner/date, and 409 handling for duplicate POST/PUT operations.

### E2 — Offset pagination

Decision IDs: D60–D65. Add bounded `page`/`pageSize`, pagination metadata, invalid pagination responses, and stable ordering. Cursor pagination remains rejected per D65.

### E3 — Cross-tab synchronization

Decision IDs: D66–D67. Add browser `BroadcastChannel` synchronization if approved; SignalR server push remains excluded from current scope.

## High-priority decision coverage audit

Every High decision from D01–D74 is assigned below. D55–D67 are Low and intentionally appear only under Deferred extensions.

| Decision IDs | Covered by |
|---|---|
| D01–D06 | T1 |
| D07–D09 | T2; D07 also T7 |
| D10–D11 | T5; verified by T4 and T9 |
| D12–D19 | T3; D14–D16 also T4/T5 |
| D20–D32 | T5–T6 |
| D33–D36 | T1 and T6 |
| D37–D47 | T7–T8; verified by T9 |
| D48–D53 | T4–T5; verified by T9 |
| D54 | T10 |
| D68 | T6–T7 |
| D69 | T1 and all structure-constrained tasks |
| D70–D74 | T1–T2, T7, and T9–T10 |

### Uncovered High-priority decisions

None. All High-priority decisions D01–D54 and D68–D74 appear in at least one task above. Low-priority D55–D67 are listed only as deferred extensions.
