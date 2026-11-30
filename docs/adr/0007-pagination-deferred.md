# ADR 0007: Pagination deferred

- Status: Deferred
- Decision IDs: D60–D65

## Context

Large-list pagination is a later enhancement, while the core list contract already supports status filtering and deterministic ordering.

## Decision

Defer traditional offset pagination, its bounds, invalid-input response, response metadata, and related behavior. Cursor pagination is rejected. Implement only with user approval.

## Consequences

The current design does not add `page`, `pageSize`, pagination metadata, or cursor behavior.

## Alternatives

Cursor pagination was rejected; current-scope pagination was deferred.
