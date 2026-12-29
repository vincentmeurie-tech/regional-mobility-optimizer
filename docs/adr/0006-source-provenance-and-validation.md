# ADR-0006: Source Provenance and Validation

## Status

Accepted.

## Context

Regional Mobility Optimizer requires demographic,
geographical, healthcare and scheduled transport
information from potentially different producers.

These sources may differ in reference periods,
identifier namespaces, coverage, encoding,
licensing and interpretation of missing information.

A syntactically valid record is not necessarily a scientifically suitable observation. A population count can be a perfectly valid integer and still refer to the wrong year, the wrong geographical unit or the wrong population.

Empirical conclusions must remain traceable to
the inputs and transformations that produced them.

## Decision

Separate source-specific acquisition and
normalisation from source-independent analytical
domain representations.

Retain documented source snapshots, acquisition
information, transformation provenance and
integrity information.

Use explicit logical data contracts to establish
record identity, information states, validation
conditions and analytical completeness.

Treat SHA-256 as the initial candidate for acquired
file integrity verification.

Retain source qualification and coverage limitations
through subsequent analytical stages.

Do not convert unavailable or invalid information
into confirmed zero values or valid scheduled
movements without verified source semantics.

Require independent reconstruction of aggregate
analytical results from their corresponding
evaluation records.

## Alternatives considered

Directly connecting each source format to the
analytical engine could simplify an initial
single-source prototype.

However, source-specific interpretation would
become coupled with routing and aggregation.

Performing validation only after aggregation could
reduce initial validation effort but would make
source errors and analytical failures difficult
to distinguish.

Retaining only final indicators would reduce storage requirements but would weaken independent verification and result traceability. The inconvenience of retaining evidence is generally preferable to the greater inconvenience of being unable to explain a published result.

## Consequences

Source adapters must perform appropriate format
and transformation validation.

Domain and cross-record invariants require
separate enforcement.

Analytical outputs require identifiable source,
configuration, scenario and evaluation references.

The retained information introduces acquisition,
validation and storage responsibilities.

The final persistence representation shall balance
reconstruction requirements and measured resource
costs.

Integrity hashes establish content identity, not institutional source correctness. A SHA-256 hash can tell us whether we have the same file. It cannot tell us whether the institution that produced it was right.

## Reconsideration conditions

Refine contracts when investigated source schemas,
coverage limitations or licensing conditions
establish additional requirements.

The retention and persistence strategy may be
changed if measured data volumes justify it,
provided independent verification and traceability
remain possible.

## Related documentation

- [Data contracts](../data-contracts.md).
- [Domain model](../domain-model.md).
- [Software requirements](../requirements.md): FR-003,
  FR-004, FR-005, FR-025, NFR-002, NFR-006, NFR-008.
