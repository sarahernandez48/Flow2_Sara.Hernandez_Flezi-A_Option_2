# ADR 0004: TanStack Query for frontend server state

- Status: Accepted
- Decision: D37

## Context

The frontend needs task retrieval, caching, invalidation, mutations, optimistic updates, and rollback.

## Decision

Use TanStack Query for frontend server-state management.

## Consequences

Task hooks and mutations use the library's caching and invalidation model, including the approved optimistic behavior and rollback rules (D42–D46).

## Alternatives

No alternative is recorded in the decision log.
