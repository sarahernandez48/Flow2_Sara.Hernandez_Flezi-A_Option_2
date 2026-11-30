# Test plan

## Automated backend checks

The selected approach is isolated xUnit handler testing with SQLite in-memory persistence; `DbContext` is never mocked (D53). Tests directly exercise handlers rather than the HTTP pipeline.

| Spec scenario | Given | When | Expected result | Decision / planned check |
|---|---|---|---|---|
| 1 | Empty or whitespace title | Create is called | Validation fails with 400 | D48; `CreateTaskValidatorTests` and create handler/endpoint mapping check |
| 2 | User A owns a task | User B updates or deletes it | 404 and task unchanged | D49; `UpdateTaskHandlerTests` / `DeleteTaskHandlerTests` with SQLite query |
| 3 | An open task | Explicit PUT changes open → done → open; identical retry | Status changes as requested and remains stable on retry | D50; `UpdateTaskHandlerTests` |
| 4 | Non-existent task ID | Delete is called | 404 | D51; `DeleteTaskHandlerTests` |
| 5 | Mixed-owner, mixed-status tasks | Current user lists `?status=open` | Only current user's open tasks are returned | D52; `GetTasksHandlerTests` with SQLite query |

## Edge-case checks

| Edge case | Automated or manual | Planned check |
|---|---|---|
| Whitespace-only title | Automated | D48 validation test returns 400 |
| Rapid status toggling / double-click | Manual frontend behavior; backend lock behavior can be covered by handler-level tests if implemented | Verify no duplicate concurrent request and no incorrect final state; D41 |
| Delete after another tab already deleted the task | Manual frontend behavior | Verify DELETE 404 keeps the item removed and shows an informational toast; D44 |
| Edit/delete another user's task | Automated | D49 SQLite ownership-query test returns 404 and leaves task unchanged |

## Manual frontend checks

Frontend behavior is manual: add, list, inline edit, toggle, delete, optimistic update/rollback, completed-task visual distinction, empty state, optional filter tabs, and success/error/informational write feedback. Relevant decisions are D38–D47. No frontend automated test approach is specified in the supplied documents.

## Open questions

- The specification does not state a frontend test framework or command; keep frontend verification manual unless separately approved.
