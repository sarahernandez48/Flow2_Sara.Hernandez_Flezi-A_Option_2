# ADR 0002: Cross-owner access returns 404

- Status: Accepted
- Decision: D10

## Context

Users must not read or modify another user's task, and cross-owner access should be indistinguishable from a missing task.

## Decision

Return 404 Not Found for cross-owner access. Filter task operations by both task ID and authenticated owner ID (D11). Do not return 200 with an empty object or 403 for this case.

## Consequences

The ownership query is part of every read/write operation. Missing and inaccessible update/delete requests share the 404 response.

## Alternatives

200 `{}` and 403 were explicitly rejected.
