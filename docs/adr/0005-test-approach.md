# ADR 0005: Backend test approach

- Status: Accepted
- Decision: D53

## Context

Ownership filtering must be exercised by the real persistence query. Mocked EF Core could let a broken filter pass.

## Decision

Use isolated xUnit unit tests that call operation handlers directly, without the HTTP pipeline, and use SQLite in-memory persistence. Do not mock EF Core `DbContext`.

## Consequences

Tests remain focused on handlers while executing the real ownership and filtering queries. HTTP-pipeline behavior is outside this selected test approach.

## Alternatives

Mocked EF Core and integration tests were not selected.
