# ADR-0003: Explicit Accessibility Outcomes

## Status

Accepted.

## Context

The absence of an admissible journey within a usable
model is scientifically distinct from insufficient
information to determine whether a journey exists.

An out-of-scope request is different from both.

These differences affect coverage denominators,
accessibility indicators and scenario comparison.

Using a single numerical travel-time field cannot
adequately express all the relevant outcome states.

## Decision

Represent completed accessibility evaluations through
explicit scientific outcome categories:

- Reachable.
- UnreachableWithinHorizon.
- InsufficientData.
- OutsideScope.

A reachable result contains a determined elapsed
duration consistent with the journey horizon.

Other outcomes shall not contain fabricated finite
journey durations.

The analytical cost assigned to an unreachable
observation shall be derived separately from its
underlying accessibility result.

Unexpected execution failures and incomplete
calculations shall not be classified as completed
unreachable observations.

## Alternatives considered

A nullable numerical duration could represent a
determined or missing quantity.

However, null alone cannot distinguish confirmed
inaccessibility, insufficient information and
out-of-scope requests.

A numerical sentinel could simplify some numerical
representations but risks confusing a modelling
convention with an actual travel duration.

Positive infinity remains useful in the mathematical
shortest-path formulation, but it does not represent
an unresolved source interpretation and need not be
stored as a journey duration.

## Consequences

Outcome interpretation remains explicit throughout
routing, aggregation and reporting.

Result construction and validation require more
information than a single duration value.

Aggregation must account for the status of each
observation.

Serialization must preserve outcome semantics and
conditional fields.

The final C# result representation remains subject
to detailed implementation design.

## Reconsideration conditions

Refine the outcome representation if verified source
semantics or analytical requirements introduce
additional distinctions.

Any refinement must preserve the separation between
absence of an admissible journey and insufficient
information.

## Related documentation

- [Mathematical framework](../research/mathematical-framework.md).
- [Domain model](../domain-model.md).
- [Data contracts](../data-contracts.md): DC-008, DC-011.
- [Software requirements](../requirements.md): FR-011,
  FR-013, NFR-006.
