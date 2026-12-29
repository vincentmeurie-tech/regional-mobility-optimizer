# ADR-0004: Comparable Multi-Objective Evaluation

## Status

Accepted.

## Context

A scenario may improve a conditional average travel duration while causing previously served origins to become inaccessible. A shorter average journey for those who remain served is little consolation to those who have lost their service.

A population-weighted mean may also improve while
the most disadvantaged residential location
experiences a deterioration.

Comparisons become misleading when scenario-specific missing information silently changes the evaluated population or temporal denominator. An indicator can improve merely because the observations that made it look unfavourable have disappeared from the calculation.

The research question requires explicit examination
of accessibility, efficiency and territorial equity.

## Decision

Establish a fixed common evaluation support from
the documented reference evaluation before direct
scenario comparison.

Retain determined unreachable observations within
that support according to the mathematical framework.

Require compatible evaluation contexts for the
comparison of objective vectors.

Use the initial three-objective comparison:

- Unreachable population-weighted temporal share.
- Population-weighted horizon-bounded accessibility cost.
- Maximum origin-level temporal mean bounded cost.

Use Pareto dominance to identify non-dominated
alternatives without introducing an unjustified
weighted scalar objective.

Retain full in-scope coverage information, baseline
differences, gross coverage transitions and local
deterioration separately.

## Alternatives considered

Comparing conditional travel-time means alone would
simplify the optimisation objective.

However, the evaluated reachable population could
change between configurations.

A weighted scalar objective could produce a single
ranking but would impose equivalences between
coverage, efficiency and equity that have not yet
been justified.

Scenario-specific support could retain additional
observations for individual configurations but
would weaken direct comparability.

## Consequences

The experiment must retain the common-support
definition and its associated denominator.

Candidate scenarios with unresolved relevant
observations cannot silently redefine that support.

Optimisation may identify several non-dominated
alternatives rather than a unique preferred
configuration.

Excluded populations and source limitations remain
important to the interpretation of results.

A Pareto classification is relative to the adopted
objectives, constraints and explored candidate space.

It does not establish a social preference or operationally desirable intervention. Pareto dominance identifies a mathematical relationship between alternatives under specified assumptions; it does not relieve a public authority of the responsibility to choose between them.

## Reconsideration conditions

Additional objectives, minimum-coverage constraints
or explicit preference structures may be introduced
through documented scientific or policy assumptions.

Changes to the comparison context must not result
in unqualified comparisons with incompatible
previous experiments.

## Related documentation

- [Mathematical framework](../research/mathematical-framework.md).
- [Data contracts](../data-contracts.md): DC-009, DC-011,
  DC-012.
- [Software requirements](../requirements.md): FR-014,
  FR-015, FR-017, FR-022, FR-023.
