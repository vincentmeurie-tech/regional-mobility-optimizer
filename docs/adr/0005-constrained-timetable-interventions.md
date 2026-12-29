# ADR-0005: Constrained Timetable Interventions

## Status

Accepted.

## Context

The intended research concerns accessibility
improvements under restricted public transport
resources.

Unrestricted route and timetable redesign would
require considerably more operational information
and a substantially larger optimisation space.

At the time of this decision, reliable vehicle assignment, driver duty and repositioning information had not yet been established for a pilot territory. A published departure time describes a service opportunity, not all the resources required to produce it.

The initial investigation must retain a tractable
and interpretable intervention family.

## Decision

Restrict the initial intervention family to uniform
temporal displacements of eligible existing
scheduled trip instances.

Retain finite displacement sets, including the
unchanged reference option.

Limit intervention extent through explicitly
documented candidate constraints.

Preserve applicable trip structure, scheduled
running durations, internal dwell durations and
service-date semantics.

Recalculate accessibility using each effective
candidate timetable.

Distinguish structural admissibility from
operational feasibility.

Use scheduled trip duration as a limited resource
proxy rather than a monetary cost or verified
operating-resource requirement.

Exhaustive enumeration is a candidate reference
search strategy where the defined finite space
can be evaluated practically.

No external optimisation solver is selected by
this decision.

## Alternatives considered

Unrestricted creation or removal of services
could offer additional accessibility improvements.

However, such interventions require stronger
operational and resource constraints and would
extend the initial scientific scope.

Route redesign could address spatial gaps but
would introduce additional geographical and
operational requirements.

Advanced mathematical programming or heuristic
search may become appropriate for larger spaces.

Their necessity and applicable formulation have
not yet been established.

## Consequences

The model can investigate the effect of altered
departure and connection opportunities while
preserving scheduled trip-duration totals.

The candidate space remains potentially large
and must be bounded and measured.

The restricted intervention family cannot establish the best achievable accessibility across all possible transport network redesigns. An optimum within a deliberately restricted experiment must not be mistaken for an optimum over the territory's entire transport system.

Conservation of scheduled trip duration does not establish financial neutrality, unchanged fleet requirements or driver-duty feasibility. A timetable is not a fleet-management plan, however neatly its journeys add up.

Search completeness and unresolved candidate
evaluations must remain explicit.

## Reconsideration conditions

Extend the intervention family only after obtaining
sufficient source evidence and establishing suitable
operational constraints.

Consider more advanced search or solver integration
when representative measurements demonstrate a
need and the mathematical formulation justifies
the selected method.

## Related documentation

- [Study design](../research/study-design.md).
- [Mathematical framework](../research/mathematical-framework.md).
- [Software requirements](../requirements.md): FR-018
  through FR-024.
