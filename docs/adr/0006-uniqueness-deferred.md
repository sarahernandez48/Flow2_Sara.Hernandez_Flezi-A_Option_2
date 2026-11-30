# ADR 0006: Task uniqueness deferred

- Status: Deferred
- Decision IDs: D55–D59

## Context

Uniqueness by owner, normalized title, and business date is not required for core CRUD.

## Decision

Defer the explicit task date, uniqueness normalization, and duplicate POST/PUT conflict behavior until core completion. Implement only with user approval.

## Consequences

The core design does not assume `TaskDate`, uniqueness constraints, or 409 duplicate handling.

## Alternatives

Implementing the uniqueness feature in the current scope was deferred.
