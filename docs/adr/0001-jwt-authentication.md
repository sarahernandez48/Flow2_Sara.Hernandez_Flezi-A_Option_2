# ADR 0001: JWT authentication

- Status: Accepted
- Decision: D07

## Context

Protected task operations need an authenticated user without an external identity provider.

## Decision

Use JWT Bearer authentication with 2–3 predefined development users. Derive `OwnerId` exclusively from JWT claims (D09); missing, invalid, or expired JWTs return 401 (D08).

## Consequences

Task ownership is tied to the authenticated identity, and development can run without an external identity provider. Protected endpoint behavior must preserve the 401 contract.

## Alternatives

An external identity provider was not selected. No other alternative is recorded.
