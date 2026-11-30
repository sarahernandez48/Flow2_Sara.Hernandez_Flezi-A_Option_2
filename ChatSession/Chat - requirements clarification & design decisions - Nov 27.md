# Task/To-Do CRUD Management — Conversation Export

**Export date:** 2026-11-30  
**Format:** Markdown  
**Completeness:** This is a best-effort reconstruction from the conversation text available to the assistant, plus two files present in the current workspace. It is **not** a guaranteed complete verbatim transcript of every assistant reply. User messages quoted below are verbatim from the available conversation context; assistant messages are summarized unless explicitly labeled otherwise. No unavailable text has been invented.

**Important:** The attached decision-log file reflects an earlier testing approach using mocks/fakes. The user later explicitly changed testing to **SQLite in-memory**, and specified JSON fields **`createdAt`/`updatedAt`**. Those later decisions take precedence. The most recent request is for a High-priority-only folder tree.

## Chronological conversation

### User — verbatim from available conversation context

You are a Senior Systems Analyst. Based on the requirements added to the chat, take the following considerations into account and define the best approach to implement the required application. While reading the specifications, I found several ambiguities that we will discuss to determine what is best for the application:

Authentication: An authenticated user and the use of the 401 status code are required, but the authentication method is not specified. I propose using the following options: a JWT for development with predefined users, or a header-based mock authentication. I would opt for a simple JWT with 2 or 3 predefined users.

Technologies:
1. I would choose .NET Minimal API and EF Core, SQLite for the database, xUnit for unit tests, and React, Vite, and TypeScript for the frontend.

Data model:
1. From my point of view, I believe the table presented in the document needs to be normalized.
2. I consider that constraints such as CHECK and UNIQUE are required.
3. The length limits for the properties are not specified.

API contract:
1. When attempting to access another user's task, I consider that a 404 should be returned so the API does not reveal the existence of that task.
2. What should be done when receiving an invalid value in a parameter, for example ?status=? Should it return a 400 or ignore it? The specification does not indicate this; I would opt to return a 400.

Backend:
1. Regarding PUT semantics, I consider that the desired final state should be sent explicitly rather than a toggle action. This makes the PUT operation idempotent, preventing issues with actions like double-clicking on the frontend.

Frontend:
1. I consider that a state lock should be implemented on the frontend to handle concurrency, such as when multiple clicks are executed at the same time.
2. I think the user interface should remove the task from the list and display an informational notification like a "toast," rather than an error message.

Non-functional:
1. When the task list becomes too large, I consider that pagination should be used.
2. When changes occur across different tabs, I consider that there should be real-time synchronization.

Edge cases:

1. I consider that when deleting a task that has already been removed for example, from another tab, the backend should return a 404.

The project estimation must be carried out taking into account risks, complexity, effort, and uncertainty, using the Fibonacci sequence (1, 2, 3, 5, 8, 13...). I consider that developing this requirement could take: 

complexity: 2
Effort: 8, one developer and one tester
Uncertainty/Risk: 2
Your Estimate: 8
Rationale: 8

### Assistant — reconstructed summary, NOT verbatim

Recommended Minimal API, EF Core, SQLite, JWT development users, React/Vite/TypeScript, xUnit, feature-oriented backend, validation and ownership filtering. Chose `404` for inaccessible or missing task, `400` for invalid status, idempotent PUT, per-task pending locks, optimistic UI with rollback and informational reconciliation for an already-deleted task. Initially discussed `BroadcastChannel` and optional pagination. Recommended 8 story points with complexity 3, effort 8, uncertainty/risk 3.

### User — verbatim from available conversation context

There are additional considerations that you need to evaluate

2. Data model

the unique should be created for Title and Date to identify that task is different by day

3. A user shouldn't access other users' tasks or try to check if someone else has created that task. To prevent this, a better practice is to return a 200 status code with an empty object when the task doesn't belong to that user.

6) POST, add the 409 error when the task has the same title for the date, and for all endpoint add the 500 code to internal server error  

12. What alternative do you offer for handling a high volume of tasks, if not pagination?

### Assistant — reconstructed summary, NOT verbatim

Refined uniqueness to `UNIQUE(OwnerId, NormalizedTitle, TaskDate)` so different users may create the same title/date. Recommended `404` rather than `200 {}` for inaccessible single-task resources; `200` with empty collection for a valid empty list. Added `409` for duplicate POST and PUT when uniqueness is enabled; documented centralized `500` error handling. Compared cursor/keyset loading, virtualization, and filtering as high-volume strategies.

### User — verbatim from available conversation context

Since cursor-based pagination is more complex and increases the effort estimate, stick to simple, traditional pagination for the project.

### Assistant — reconstructed summary, NOT verbatim

Selected traditional offset pagination, `page` and `pageSize`, defaults 1 and 20, maximum 100, invalid parameters `400`, status filtering before pagination, stable ordering, and response metadata. Cursor pagination, infinite scrolling, and virtualization excluded. Kept 8 points.

### User — verbatim from available conversation context

As final requirement give me a summary table about all the decisions taken with this format decision | chosen option | rationale | rejected options. And the estimation table having 
**Complexity **
**Effort**
**Uncertainty / Risk**
**Your Estimate (points)**
**Rationale**

### Assistant — reconstructed summary, NOT verbatim

Provided a consolidated decision table for technology, JWT authentication, task model and constraints, API status codes, idempotent PUT, optimistic UI, frontend locks, `BroadcastChannel`, pagination, tests, and error handling. Estimated complexity 3, effort 8, uncertainty/risk 3, overall 8 points.

### User — verbatim from available conversation context

Now, please generate the folder tree only with no file contents, taken in consideration the decisions

### Assistant — reconstructed summary, NOT verbatim

Provided an initial extensive tree with .NET solution/backend/frontend/docs, feature-based CRUD handlers/endpoints, authentication, persistence, unit/integration tests, React components/hooks, and documentation. This was subsequently reduced in scope.

### User — verbatim from available conversation context

Reviewing the plan, let's do a modification to reduce the scope of the project. lease rewrite the decision log based only on what we agreed in this conversation, using this format: ID | Decision | Choice | Why | Priority

Priority is High for everything in the spec and Low for the extras we agreed to leave until the core is done (uniqueness with TaskDate, pagination, cross-tab sync).

Be specific: exact status codes and rules, no vague wording. If something wasn't settled, mark it OPEN instead of choosing for me. Also make sure these are in there: core ordering without TaskDate, GetById (yes or no), how we unit test the 5 scenarios, TanStack Query or custom hooks, FluentValidation or manual, and when the UI rolls back vs just reconciles

### Assistant — reconstructed summary, NOT verbatim

Created a 67-row decision log, assigning High to core specification requirements and Low to deferred TaskDate uniqueness, pagination, and cross-tab sync. Marked D19 ordering, D26 GetById, D36 validation framework, D37 frontend query approach, and D53 test approach OPEN. Specified `404` for cross-owner/missing, `400` invalid input/filter, `201` create, `200` list/update, `204` delete, `500` unexpected errors; deferred `409`. Defined UI rollback on failed edit/status and failed deletion except `404` deletion reconciliation.

### User — verbatim from available conversation context

Update the decision log using these decisions:
D19: CreatedAtUtc DESC, Id DESC
D26: No
D36: FluentValidation
D37: TanStack Query
D53: xUnit isolated unit tests with mocks/fakes
Keep all unanswered decisions OPEN.

### Assistant — reconstructed summary, NOT verbatim

Updated D19 to `CreatedAtUtc DESC, Id DESC`; D26 to no GET-by-ID endpoint; D36 FluentValidation; D37 TanStack Query; D53 xUnit isolated tests with mocks/fakes. Restated four core endpoints and 8-point estimate. This testing decision was later superseded by SQLite in-memory.

### User — verbatim from available conversation context

Give me the decision log in a MD format

### Assistant — reconstructed summary, NOT verbatim

Linked a Markdown decision-log artifact. A local copy of that file is included verbatim as Appendix B below. Its test strategy is outdated relative to the user's later hand-edited changes.

### User — verbatim from available conversation context

Analizing the result I updated the log by hand  tests use SQLite in-memory instead of mocks, and the JSON uses createdAt/updatedAt. Now give me the final folder tree for the High-priority items only. Keep docs\decisions\api-contract.md, docs\decisions\decision-log.md,  and docs\requirements\TaskTo-Do-CRUD-Management.md where they are, and add docs/adr/, a test plan, a traceability matrix, AGENTS.md at the root and a reusable workflow/ folder. No docs that repeat the spec. Keep each operation's logic testable outside the endpoint. Code internals can stay rough. Add a short comment next to each file.

### Assistant — reconstructed summary, NOT verbatim

Produced the High-priority-only folder tree. Key properties: root `AGENTS.md`; existing three documentation paths retained; `docs/adr/`, `docs/test-plan.md`, `docs/traceability-matrix.md`; reusable `workflow/`; Minimal API feature folders with separate Endpoint and Handler classes for Create/GetList/Update/Delete; SQLite-backed persistence abstraction; xUnit tests using SQLite in-memory; frontend TanStack Query hooks; JSON `createdAt`/`updatedAt`; no GetById, TaskDate uniqueness, pagination, or cross-tab sync.

### User — verbatim from available conversation context

I need to export entire chat in a md file

## Final High-priority folder tree — reconstructed from the latest assistant answer

The structure below is a **reconstruction**, not a byte-for-byte reproduction of the assistant's original code block. It preserves the named files and their purposes from the available message.

```text
TaskToDoManagement/
├── AGENTS.md                              # AI coding instructions and project boundaries
├── README.md                              # Setup, execution, tests, estimation
├── .gitignore                             # Ignore secrets, build output and databases
├── .editorconfig                          # Shared formatting
├── TaskToDoManagement.sln                 # .NET solution
├── backend/
│   ├── src/TaskToDo.Api/
│   │   ├── TaskToDo.Api.csproj             # Backend dependencies
│   │   ├── Program.cs                      # Startup and endpoint registration
│   │   ├── appsettings.json                # Non-sensitive settings
│   │   ├── appsettings.Development.json    # Local development settings
│   │   ├── Authentication/
│   │   │   ├── JwtOptions.cs               # JWT configuration
│   │   │   ├── JwtTokenService.cs          # Development JWT creation
│   │   │   ├── DevelopmentUsers.cs         # Predefined users
│   │   │   ├── CurrentUser.cs              # Identity from JWT claims
│   │   │   ├── LoginEndpoint.cs            # Development login
│   │   │   └── LoginContracts.cs           # Login DTOs
│   │   ├── Domain/
│   │   │   ├── TaskItem.cs                 # Task entity and timestamps
│   │   │   └── TaskStatus.cs               # open/done status
│   │   ├── Features/Tasks/
│   │   │   ├── Create/
│   │   │   │   ├── CreateTaskEndpoint.cs    # POST HTTP mapping
│   │   │   │   ├── CreateTaskHandler.cs     # Testable create logic
│   │   │   │   ├── CreateTaskRequest.cs     # Request DTO
│   │   │   │   └── CreateTaskValidator.cs   # FluentValidation rules
│   │   │   ├── GetList/
│   │   │   │   ├── GetTasksEndpoint.cs      # GET HTTP mapping
│   │   │   │   ├── GetTasksHandler.cs       # Filtering, ownership, ordering
│   │   │   │   ├── GetTasksQuery.cs         # Status filter
│   │   │   │   └── GetTasksValidator.cs     # Query validation
│   │   │   ├── Update/
│   │   │   │   ├── UpdateTaskEndpoint.cs    # PUT HTTP mapping
│   │   │   │   ├── UpdateTaskHandler.cs     # Testable update logic
│   │   │   │   ├── UpdateTaskRequest.cs     # Editable state DTO
│   │   │   │   └── UpdateTaskValidator.cs   # Update validation
│   │   │   ├── Delete/
│   │   │   │   ├── DeleteTaskEndpoint.cs    # DELETE HTTP mapping
│   │   │   │   └── DeleteTaskHandler.cs     # Testable deletion logic
│   │   │   └── Shared/
│   │   │       ├── TaskResponse.cs         # createdAt/updatedAt JSON DTO
│   │   │       ├── ITaskStore.cs           # Testable persistence interface
│   │   │       └── TaskEndpoints.cs        # Endpoint registration
│   │   ├── Infrastructure/Persistence/
│   │   │   ├── AppDbContext.cs             # EF Core SQLite context
│   │   │   ├── EfTaskStore.cs              # Persistence implementation
│   │   │   ├── TaskItemConfiguration.cs    # Indexes and constraints
│   │   │   └── Migrations/                # EF migrations
│   │   ├── Common/
│   │   │   ├── GlobalExceptionHandler.cs   # 500 and ProblemDetails
│   │   │   ├── ValidationExtensions.cs     # FluentValidation integration
│   │   │   └── ServiceRegistration.cs      # DI configuration
│   │   └── Properties/launchSettings.json  # Local launch settings
│   └── tests/TaskToDo.Tests/
│       ├── TaskToDo.Tests.csproj           # xUnit and SQLite in-memory
│       ├── Fixtures/
│       │   ├── SqliteTestDatabase.cs       # In-memory database lifecycle
│       │   └── TestDataFactory.cs          # Test data
│       ├── Validation/
│       │   ├── CreateTaskValidatorTests.cs # Create validation tests
│       │   ├── UpdateTaskValidatorTests.cs # Update validation tests
│       │   └── GetTasksValidatorTests.cs   # Filter validation tests
│       └── Tasks/
│           ├── CreateTaskHandlerTests.cs   # Creation behavior
│           ├── GetTasksHandlerTests.cs     # Ownership, filter, ordering
│           ├── UpdateTaskHandlerTests.cs   # Status and idempotency
│           └── DeleteTaskHandlerTests.cs   # Missing, owner, delete
├── frontend/
│   ├── package.json                        # Dependencies
│   ├── package-lock.json                   # npm lockfile
│   ├── index.html                          # HTML entry
│   ├── vite.config.ts                      # Vite configuration
│   ├── tsconfig.json                       # TypeScript configuration
│   ├── tsconfig.app.json                   # Frontend TS settings
│   ├── .env.example                        # API URL example
│   ├── public/                             # Static assets
│   └── src/
│       ├── main.tsx                        # React bootstrap
│       ├── App.tsx                         # Application composition
│       ├── auth/
│       │   ├── authApi.ts                  # Login client
│       │   ├── AuthProvider.tsx            # Auth state
│       │   ├── LoginForm.tsx               # Login UI
│       │   └── useAuth.ts                  # Auth hook
│       ├── features/tasks/
│       │   ├── api/tasksApi.ts             # CRUD requests
│       │   ├── components/
│       │   │   ├── TaskList.tsx            # Task listing
│       │   │   ├── TaskItem.tsx            # Task controls
│       │   │   ├── TaskForm.tsx            # Create form
│       │   │   ├── TaskInlineEdit.tsx      # Inline editing
│       │   │   ├── TaskFilters.tsx         # Status tabs
│       │   │   └── TaskEmptyState.tsx      # Empty state
│       │   ├── hooks/
│       │   │   ├── useTasks.ts             # TanStack Query retrieval
│       │   │   └── useTaskMutations.ts     # Optimistic mutations and locks
│       │   ├── types/task.types.ts         # Task DTOs
│       │   └── TasksPage.tsx               # Task screen
│       ├── shared/
│       │   ├── api/
│       │   │   ├── httpClient.ts           # JWT-aware HTTP
│       │   │   └── apiErrors.ts            # Error mapping
│       │   ├── components/
│       │   │   ├── Layout.tsx              # Page layout
│       │   │   └── ToastProvider.tsx       # User feedback
│       │   └── queryClient.ts             # TanStack Query config
│       └── styles/
│           ├── global.css                  # Global styles
│           └── tasks.css                   # Task-specific styles
├── docs/
│   ├── decisions/
│   │   ├── api-contract.md                 # Agreed API contract
│   │   └── decision-log.md                 # High/Low decision record
│   ├── requirements/
│   │   └── TaskTo-Do-CRUD-Management.md     # Original specification
│   ├── adr/
│   │   └── README.md                       # ADR index
│   ├── test-plan.md                        # Test strategy
│   └── traceability-matrix.md              # Requirements-to-tests map
└── workflow/
    ├── README.md                           # Reusable workflow overview
    ├── implement-feature.md                # Vertical-feature workflow
    ├── validate-change.md                  # Build/test checks
    └── review-checklist.md                 # Security/API/UI review
```

## Appendix A — Original requirements file (verbatim from workspace)

**Source:** `TaskTo-Do-CRUD-Management.md`.

---

**Task 2 — Task/To-Do CRUD Management**  

Build a per-user to-do manager that supports the full create-readupdate-delete lifecycle with strict ownership enforcement. This task exercises resource ownership, validation, and reactive list rendering.

#  **User Story**

***As a** logged-in user, **I want** to create, view, update, and delete my tasks, **so that** I can track my daily work in one place.*

# **Your Story Point Estimation (To Be Completed by Learner)**

Estimate the effort for this user story using a Fibonacci scale (1, 2, 3, 5, 8, 13, …). Consider complexity, effort, risk, and uncertainty, then justify your reasoning.

| Factor | Your Assessment |
| :---- | :---- |
| **Complexity** *(how hard is the logic?)* | *(fill in)* |
| **Effort** *(how much work / how many parts?)* | *(fill in)* |
| **Uncertainty / Risk** *(unknowns, dependencies?)* | *(fill in)* |
| **Your Estimate (points)** | *(fill in)* |
| **Rationale** | *(explain how you arrived at your estimate)* |

#  **Acceptance Criteria**

•   A user can only see and modify **their own** tasks; access to others' tasks returns 403 / 404 .  

•   Each task has a title (required, non-empty), description (optional), status ( open / done ), and timestamps.

•   Creating a task returns 201 with the created resource.

•   Updating supports editing title/description and toggling status.

•   Deleting a task removes it permanently and updates the list immediately.

•  Requests referencing a missing task ID return 404 .

#  **Data Model**

| Field | Type | Constraints |
| :---- | :---- | :---- |
| id | UUID / int | Primary key |
| ownerId | reference | Indexed; ties task to a user |
| title | string | Required, non-empty, trimmed |
| description | string | Optional |
| status | enum | open \| done (default open ) |
| createdAt / updatedAt | timestamp | Managed automatically |

#  **API Contract (Framework Agnostic)**

| Method | Endpoint | Purpose | Success | Errors |
| :---- | :---- | :---- | :---- | :---- |
| POST | /tasks | Create a task | 201 | 400 , 401 |
| GET | /tasks | List own tasks (optional ? status= ) | 200 | 401 |
| PUT | /tasks/:id | Update / toggle a task | 200 | 400 , 403/404 |
| DELETE | /tasks/:id | Delete a task | 204 | 403/404 |

#  **Back-End Requirements**

•   Enforce ownership on every read/write so users cannot access others' tasks.

•   Validate required fields; reject empty/whitespace-only titles.

•  Return 404 for missing IDs and 403 / 404 for cross-owner access.

•   Support optional filtering by status on the list endpoint.

#  **Front-End Requirements**

•   A task list with add, inline-edit, toggle-complete, and delete controls.

•   Optimistic UI update (or refresh) after each operation, with rollback on error.

•  Visual distinction between open and done tasks (e.g., strikethrough).

•   Empty-state message when no tasks exist; optional filter tabs (All / Open / Done).

#  **Non-Functional**

•   List rendering should remain responsive with dozens of tasks.

•   All write actions provide feedback (success/error toast or inline message).

#  **Edge Cases to Handle**

•   Creating a task with a whitespace-only title.

•   Toggling status rapidly (double-click) without duplicating requests.

•   Deleting a task that was already deleted in another tab.

•   Attempting to edit/delete a task belonging to another user.

#  **Unit Test Scenarios (Given / When / Then)**

| \# | Given | When | Then |
| :---- | :---- | :---- | :---- |
| 1 | An empty/whitespace title | Create is called | Validation fails with 400 |
| 2 | A task owned by user A | User B updates/ deletes it | Access is denied ( 403/404 ) |
| 3 | An open task | Toggle is called | Status becomes done (and back) |
| 4 | A non-existent task ID | Delete is called | Response is 404 (notfound) |
| 5 | Several tasks with mixed status | List with ? status=open | Only open tasks are returned |

#  **Deliverables**

•   Back-end CRUD endpoints with ownership enforcement and validation.

•   Front-end list UI with add/edit/toggle/delete and empty state.

•   Unit tests covering all scenarios above.

•   Short README: how to run the app and tests, plus your completed estimation table.

## Appendix B — Available decision-log Markdown file (verbatim from workspace)

**Source:** `TaskToDo_Decision_Log.md`. This file predates the later change to SQLite in-memory tests; it should not override the subsequent user decision.

---

# Task/To-Do CRUD Management — Decision Log

**Scope:** High = original specification requirements and agreed core implementation decisions. Low = enhancements deferred until core completion. **OPEN** = not settled.

| ID | Decision | Choice | Why | Priority |
|---|---|---|---|---|
| D01 | Backend framework | .NET Minimal API | Lightweight backend for the required CRUD API. | High |
| D02 | Data access | Entity Framework Core | Agreed persistence, querying, and migrations approach. | High |
| D03 | Database | SQLite | Relational storage with simple local setup. | High |
| D04 | Frontend | React + Vite + TypeScript | Agreed reactive, typed frontend stack. | High |
| D05 | Backend testing framework | xUnit | Agreed framework for automated backend tests. | High |
| D06 | Backend architecture | Lightweight feature/vertical organization | Groups functionality by operation without extra layers. | High |
| D07 | Authentication | JWT Bearer with 2–3 predefined development users | Provides authentication without an external identity provider. | High |
| D08 | Authentication failure | `401 Unauthorized` for missing, invalid, or expired JWT | Protected endpoints require a valid authenticated user. | High |
| D09 | Ownership identity | Derive `OwnerId` exclusively from JWT claims | Prevents the client from selecting another owner. | High |
| D10 | Cross-owner access | `404 Not Found` | Indistinguishable from a nonexistent task; `200 {}` and `403` rejected. | High |
| D11 | Ownership enforcement | Filter task operations by both task `Id` and authenticated `OwnerId` | Prevents reading or modifying another user's task. | High |
| D12 | Task identifier | UUID | Agreed primary-key type. | High |
| D13 | Core task model | `Id`, `OwnerId`, `Title`, `Description`, `Status`, `CreatedAtUtc`, `UpdatedAtUtc` | Meets the original model without deferred `TaskDate`. | High |
| D14 | Title validation | Required; trim; reject empty/whitespace; max 200 characters | Invalid title returns `400 Bad Request`. | High |
| D15 | Description validation | Optional; max 2,000 characters | Enforces the agreed input boundary. | High |
| D16 | Task status | `open` or `done`; default `open` | Matches the specified two-state model. | High |
| D17 | Status database constraint | `CHECK` allowing only `open` and `done` | Prevents invalid persisted values. | High |
| D18 | Timestamps | Automatically maintain creation and update timestamps | Meets the specified model. | High |
| D19 | Core ordering | `CreatedAtUtc DESC, Id DESC` | Newest first with deterministic tie-breaking; no `TaskDate` dependency. | High |
| D20 | Create endpoint | `POST /tasks` → `201 Created` with resource | Matches the specified create contract. | High |
| D21 | Create validation error | `400 Bad Request` | Rejects invalid required fields. | High |
| D22 | List endpoint | `GET /tasks` → `200 OK` | Returns only authenticated user's tasks. | High |
| D23 | Empty list | `200 OK` with empty collection | A successful query may have zero results. | High |
| D24 | Status filter | `GET /tasks?status=open` or `?status=done` | Implements required optional filtering. | High |
| D25 | Invalid status filter | `400 Bad Request` | Do not silently ignore invalid filter values. | High |
| D26 | GetById endpoint | **No** `GET /tasks/{id}` | Not required by the original contract; reduces scope. | High |
| D27 | Update endpoint | `PUT /tasks/{id}` → `200 OK` | Matches the specified update contract. | High |
| D28 | PUT semantics | Send complete desired editable state: `title`, `description`, `status` | Repeated identical requests must not toggle the state. | High |
| D29 | Update validation error | `400 Bad Request` | Rejects invalid editable fields. | High |
| D30 | Missing or cross-owner update | `404 Not Found` | Same response for absent and inaccessible resources. | High |
| D31 | Delete endpoint | `DELETE /tasks/{id}` → `204 No Content` | Permanently deletes an owned task. | High |
| D32 | Missing or cross-owner delete | `404 Not Found` | Includes already-deleted tasks. | High |
| D33 | Unexpected server error | `500 Internal Server Error` on every endpoint via centralized handler | Consistent failure handling without exposing internals. | High |
| D34 | Error response | ProblemDetails-style structured errors | Predictable client-facing error format. | High |
| D35 | API documentation | OpenAPI/Swagger | Documents models and response codes. | High |
| D36 | Validation library | **FluentValidation** | Separates validation rules from endpoint logic; invalid requests return `400`. | High |
| D37 | Frontend server-state management | **TanStack Query** | Handles caching, invalidation, mutations, and optimistic updates. | High |
| D38 | Task UI | Add, list, inline edit, toggle status, delete | Covers required user interactions. | High |
| D39 | Completed-task presentation | Visually distinguish `done` tasks, e.g. strikethrough | Required frontend behavior. | High |
| D40 | Empty-state presentation | Show message when no tasks exist | Required frontend behavior. | High |
| D41 | Rapid-click handling | Per-task pending-request lock | Prevents duplicate concurrent requests without locking the whole list. | High |
| D42 | Optimistic UI | Optimistic changes with rollback for failed operations, except reconciled deletion | Provides immediate feedback while preserving confirmed state. | High |
| D43 | Failed delete rollback | Restore optimistically removed task for failures other than `404` | A non-`404` failure does not confirm desired deletion. | High |
| D44 | Already-deleted reconciliation | On DELETE `404`, keep item removed and show informational toast | The UI's desired absent state is already achieved. | High |
| D45 | Failed status update rollback | Restore previous status | Do not retain an unconfirmed status change. | High |
| D46 | Failed edit rollback | Restore previous task values | Do not retain an unconfirmed edit. | High |
| D47 | Write feedback | Success, error, or informational toast as appropriate | Required write-action feedback. | High |
| D48 | Test scenario 1 | xUnit isolated test: whitespace-only title fails FluentValidation; endpoint mapping yields `400` | Covers invalid-title scenario. | High |
| D49 | Test scenario 2 | xUnit isolated test with mocks/fakes: user B updates/deletes user A's task → `404`, no mutation | Covers cross-owner denial. | High |
| D50 | Test scenario 3 | xUnit isolated test: explicit PUT `open → done → open`; identical retries preserve state | Covers status changes and idempotency. | High |
| D51 | Test scenario 4 | xUnit isolated test: delete nonexistent ID → `404` | Covers missing-resource deletion. | High |
| D52 | Test scenario 5 | xUnit isolated test with fake mixed-owner/mixed-status data: `?status=open` returns only current user's open tasks | Covers status filtering and ownership. | High |
| D53 | Test approach | **xUnit isolated unit tests with mocks/fakes** | Tests rules without a running API or database; integration tests not selected. | High |
| D54 | README | How to run app and tests; completed estimation | Explicit project deliverable. | High |
| D55 | Task business date | Defer explicit `TaskDate` | Not required for core CRUD. | Low |
| D56 | Task uniqueness | Later: `UNIQUE(OwnerId, NormalizedTitle, TaskDate)` | Prevents same user's duplicate title on same business date. | Low |
| D57 | Uniqueness normalization | Later: trim and compare titles case-insensitively | Prevents casing/whitespace variants bypassing uniqueness. | Low |
| D58 | Duplicate POST | Later: `409 Conflict` for same owner/normalized title/date | Only applies after uniqueness is implemented. | Low |
| D59 | Duplicate PUT | Later: `409 Conflict` when editing violates unique owner/title/date | Only applies after uniqueness is implemented. | Low |
| D60 | Large task lists | Later: traditional offset pagination with `page` and `pageSize` | Simpler than cursor pagination. | Low |
| D61 | Pagination bounds | Later: default `page=1`, `pageSize=20`; maximum `pageSize=100` | Bounds payload size. | Low |
| D62 | Invalid pagination | Later: `400 Bad Request` for invalid page/pageSize | Explicit invalid-input behavior. | Low |
| D63 | Pagination response | Later: `items`, `page`, `pageSize`, `totalCount`, `totalPages` | Supports conventional page controls. | Low |
| D64 | Pagination ordering | Later: use core ordering `CreatedAtUtc DESC, Id DESC` | Stable order for offset pages. | Low |
| D65 | Cursor pagination | Rejected; not planned | Adds complexity beyond project scope. | Low |
| D66 | Cross-tab synchronization | Later: browser `BroadcastChannel` | Synchronizes same-browser tabs without server push. | Low |
| D67 | Server real-time sync | SignalR excluded from current scope | Multi-device server-push synchronization not required. | Low |

## Core API Contract

| Method | Endpoint | Success | Errors |
|---|---|---|---|
| `POST` | `/tasks` | `201` | `400`, `401`, `500` |
| `GET` | `/tasks` | `200` | `400`, `401`, `500` |
| `PUT` | `/tasks/{id}` | `200` | `400`, `401`, `404`, `500` |
| `DELETE` | `/tasks/{id}` | `204` | `401`, `404`, `500` |

**Out of core scope:** `GET /tasks/{id}`, `TaskDate` uniqueness and related `409` responses, pagination, cross-tab synchronization, SignalR, cursor pagination.

## Estimation

| Factor | Assessment |
|---|---|
| **Complexity** | **3** |
| **Effort** | **8** |
| **Uncertainty / Risk** | **3** |
| **Your Estimate (points)** | **8** |
| **Rationale** | The core includes JWT authentication, ownership enforcement, CRUD, FluentValidation, status filtering, TanStack Query, optimistic updates, rapid-click protection, and five xUnit isolated test scenarios. One developer and one tester are assumed. TaskDate uniqueness, pagination, and cross-tab sync are deferred. |

## Outstanding Decisions

None of the previously identified OPEN decisions remain unresolved.

## Completeness and provenance notes

- The user messages above were copied from the visible conversation context, preserving their original wording where available.
- The assistant's long responses are represented by clearly labeled reconstructed summaries rather than falsely claiming exact quotations.
- Appendix A and Appendix B contain the exact text of the two files present in the working directory at export time.
- The latest folder tree is reconstructed and labeled accordingly.
- The latest user changes supersede older documents where they conflict: **SQLite in-memory tests**, **`createdAt`/`updatedAt` JSON names**, and **High-priority-only scope**.
- Any conversation messages not accessible in the present context cannot be recovered or represented as verbatim.

