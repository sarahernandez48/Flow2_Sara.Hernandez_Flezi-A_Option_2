# ADR 0008: Cross-tab synchronization deferred

- Status: Deferred
- Decision IDs: D66–D67

## Context

Same-browser cross-tab synchronization is a later enhancement, and server real-time synchronization is outside current scope.

## Decision

Defer browser `BroadcastChannel` synchronization. Do not add SignalR server push. Implement only with user approval.

## Consequences

The core design does not assume cross-tab events or multi-device real-time synchronization.

## Alternatives

SignalR was explicitly excluded from current scope; BroadcastChannel was deferred.
