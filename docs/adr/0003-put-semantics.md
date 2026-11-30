# ADR 0003: Full-state PUT semantics

- Status: Accepted
- Decision: D28

## Context

Task updates include editing fields and changing status. Repeated identical requests must not toggle state again.

## Decision

PUT receives the complete desired editable state: `title`, `description`, and `status`.

## Consequences

The update handler can be idempotent for identical requests, and clients must send all editable fields for each update.

## Alternatives

Toggle-style or partial update semantics were not selected; no other alternative is recorded.
