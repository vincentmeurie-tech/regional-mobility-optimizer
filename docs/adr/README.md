# Architecture Decision Records

## Purpose

This directory records decisions that materially affect the architecture, analytical semantics or reproducibility of Regional Mobility Optimizer. Software architecture is largely a succession of choices made under incomplete information. Recording only their conclusions would conceal much of the reasoning that makes them worth examining.

The records explain the context of each decision, its
alternatives, its expected consequences and the conditions
under which it should be reconsidered.

They complement the [software architecture](../architecture.md)
rather than replacing the detailed scientific and technical
documentation.

## Decision status

Accepted decisions establish the current design direction.

Acceptance does not demonstrate that a decision has been
implemented, experimentally verified or validated against
institutional source data.

Proposed decisions remain subject to review.

Superseded decisions remain available for historical
traceability and identify their replacement.

Rejected alternatives may be reconsidered if the assumptions
under which they were rejected materially change.

## Decision index

| ID | Decision | Status |
| --- | --- | --- |
| [ADR-0001](0001-dotnet-and-local-execution.md) | .NET and local execution | Accepted |
| [ADR-0002](0002-modular-architecture.md) | Modular architecture | Accepted |
| [ADR-0003](0003-explicit-accessibility-outcomes.md) | Explicit accessibility outcomes | Accepted |
| [ADR-0004](0004-comparable-multi-objective-evaluation.md) | Comparable multi-objective evaluation | Accepted |
| [ADR-0005](0005-constrained-timetable-interventions.md) | Constrained timetable interventions | Accepted |
| [ADR-0006](0006-source-provenance-and-validation.md) | Source provenance and validation | Accepted |
| [ADR-0007](0007-containerized-execution-and-reproducibility.md) | Containerized execution and reproducibility | Accepted |

## Outstanding decisions

The initial records deliberately excluded choices that required additional source evidence or implementation measurements. The list below records the questions outstanding at the original design milestone, rather than a live register of unresolved implementation tasks.

Outstanding decisions include:

- Selection of the pilot territory.
- Institutional data source and dataset versions.
- Canonical chronological representation.
- Spatial reference and geometry representation.
- Reference and production routing algorithms.
- Graph storage and transfer representation.
- Numerical aggregation and dominance comparison policy.
- Physical analytical storage formats.
- External geospatial and optimisation dependencies.
- Candidate search performance and resource thresholds.

These questions shall be examined during source investigation and subsequent implementation.

The subsequent source investigation selected Matsumoto as the pilot territory, and the Phase 3.1.B work has independently cross-validated scheduled-trip ingestion from two retained GTFS archives. See the [source investigation](../research/source-investigation.md) and [GTFS ingestion validation](../research/gtfs-ingestion-validation.md). These advances are not evidence that every outstanding architectural question has been resolved.

A technology is not considered selected merely because it has been identified as a candidate. A list of promising libraries is an inventory of possibilities, not an architecture.

## Decision maintenance

New records shall use stable sequential identifiers.

A material change to an accepted decision shall preserve
the previous rationale and identify the replacement
decision or documented amendment.

Historical records shall not be silently rewritten to
suggest that the original decision never existed.

Relevant requirements, assumptions and validation evidence
should be linked when available.
