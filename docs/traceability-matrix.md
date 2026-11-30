# Traceability matrix

Each row traces a requirement from the supplied specification to the decision log and a planned handler/component. The Issue column is intentionally blank.

| Requirement category | Spec requirement | Decision ID | Planned handler/component | Test or manual check | Issue # |
|---|---|---|---|---|---|
| Acceptance | User can see/modify only own tasks | D09, D11 | `GetTasksHandler`, `UpdateTaskHandler`, `DeleteTaskHandler` | D49/D52 SQLite automated checks; frontend manual list check | |
| Acceptance | Task title required/non-empty; description optional; status open/done; timestamps | D13–D18 | `TaskItem`, validators, `TaskResponse` | D48 validation; manual create/edit display check | |
| Acceptance | Create returns 201 with resource | D20–D21 | `CreateTaskEndpoint`, `CreateTaskHandler` | Automated handler/response mapping check | |
| Acceptance | Update edits title/description and toggles status | D27–D30 | `UpdateTaskEndpoint`, `UpdateTaskHandler` | D50 automated PUT sequence; manual inline edit/toggle | |
| Acceptance | Delete permanently removes task and updates list immediately | D31–D32, D42–D44 | `DeleteTaskHandler`, `useTaskMutations` | D51 automated; manual optimistic removal/reconciliation | |
| Acceptance | Missing task ID returns 404 | D30, D32 | Update/delete handlers | D51 automated; manual missing-resource behavior if exposed | |
| Back end | Ownership enforced on every read/write | D09, D11 | Task query handlers | D49/D52 SQLite automated checks | |
| Back end | Reject empty/whitespace-only title | D14, D21, D29 | Create/update validators | D48 automated 400 check | |
| Back end | Missing and cross-owner access returns 404 | D10, D30, D32 | Update/delete handlers | D49/D51 automated checks | |
| Back end | Optional status filter | D22–D25 | `GetTasksHandler`, `GetTasksValidator` | D52 automated open-filter check | |
| Front end | Add, inline-edit, toggle-complete, delete controls | D38 | `TaskForm`, `TaskInlineEdit`, `TaskItem` | Manual frontend check | |
| Front end | Optimistic update or refresh with rollback | D37, D42–D46 | `useTaskMutations` | Manual frontend behavior check | |
| Front end | Visual distinction for done tasks | D39 | `TaskItem`, `tasks.css` | Manual frontend check | |
| Front end | Empty-state message; optional filter tabs | D40 | `TaskEmptyState`, `TaskFilters` | Manual frontend check | |
| Non-functional | Responsive with dozens of tasks | D19, D37 | `GetTasksHandler`, `TaskList`, `useTasks` | Manual frontend check with dozens of tasks | |
| Non-functional | Feedback for all write actions | D47 | `ToastProvider`, mutation hooks | Manual success/error/informational feedback check | |
| Edge case | Whitespace-only title | D14, D48 | Validators and create/update handlers | Automated 400 check | |
| Edge case | Rapid toggle does not duplicate requests | D41, D50 | `useTaskMutations` per-task lock; update handler | Manual double-click check; D50 automated idempotency | |
| Edge case | Delete already deleted in another tab | D32, D44 | `useTaskMutations` DELETE reconciliation | Manual cross-tab behavior check | |
| Edge case | Edit/delete another user's task | D10, D11, D49 | Update/delete handlers | Automated SQLite ownership check | |

## Open questions

- The supplied documents do not identify concrete implementation filenames beyond the indicative structure in D69; the planned names above follow that indicative structure.
