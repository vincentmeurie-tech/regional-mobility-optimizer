# Phase 1 Design Review

## Purpose

This review examines whether the initial scientific
framework and software design provide a coherent basis
for investigating Japanese institutional transport,
population and healthcare data.

This is a historical review of the Phase 1 design, before the subsequent source investigation and implementation work. Its subject is the documented design rather than a completed analytical implementation.

The review does not constitute external scientific peer
review, empirical model validation or operational approval.

## Review scope

The reviewed design comprises:

- [Project charter](research/project-charter.md).
- [Literature review](research/literature-review.md).
- [Problem definition](research/problem-definition.md).
- [Study design](research/study-design.md).
- [Mathematical framework](research/mathematical-framework.md).
- [Software requirements](requirements.md).
- [Software architecture](architecture.md).
- [Domain model](domain-model.md).
- [Analytical data contracts](data-contracts.md).
- [Architecture decision records](adr/README.md).
- [Validation strategy](validation-strategy.md).

The review considers the consistency of these documents,
the limitations of the proposed analytical experiment
and the dependencies that must be resolved through
source investigation.

## Research question and analytical scope

The project investigates accessibility to essential
services in Japanese communities affected by demographic
change and constrained public transport resources.

The initial analytical problem is narrower than the
general research question.

It concerns scheduled outward accessibility to an eligible
category of healthcare facilities under existing and
hypothetically modified transport configurations.

This restriction makes an initial quantitative comparison
possible without claiming to represent all determinants
of healthcare access or transport disadvantage.

The principal outcome is an elapsed journey duration
under documented model assumptions.

Facility capacity, actual treatment availability,
individual medical needs, observed passenger behaviour
and transport reliability are not represented fully.

The proposed scope is therefore suitable for further
investigation as a restricted accessibility experiment,
not as a complete transport or healthcare planning model.

## Literature and scientific positioning

The initial literature review establishes conceptual
connections between accessibility, temporal transport
opportunities, distributive equity and rural timetable
planning in Japan.

Existing research already addresses several of the
scientific problems investigated by the project.

The project consequently makes no claim to have introduced these research subjects or optimisation criteria. Rediscovering an established question in a different programming language would be a rather modest scientific contribution.

Its intended contribution concerns independent,
reproducible implementation and empirical investigation
under explicitly documented assumptions.

The literature review is selective rather than systematic.

Further methodological examination will be required
before final algorithm selection and empirical
interpretation.

## Mathematical consistency

The mathematical framework separates transport
representation, journey admissibility, earliest
arrival calculation, accessibility aggregation and
candidate scenario comparison.

Scheduled accessibility depends on both departure
location and requested departure time.

The distinction between physical stops, trip instances
and scheduled events is maintained wherever it affects
journey admissibility.

Population weights and temporal sampling weights
describe the declared analytical distribution rather
than observed passenger demand.

The proposed efficiency and territorial equity
objectives are defined over a fixed comparison
support.

The maximum origin-level temporal mean is not
equivalent to the maximum individual departure-time
cost.

Both quantities require distinct interpretation.

The framework provides a coherent initial definition
of these relationships.

A proof and numerical verification of the adopted
routing representation remain necessary once the
implementation is selected.

## Accessibility outcome semantics

The mathematical framework, domain model and data
contracts distinguish four scientific outcome categories:

- Reachable.
- UnreachableWithinHorizon.
- InsufficientData.
- OutsideScope.

A determined reachable duration may be zero.

An absent admissible journey within a usable model
is distinct from a journey that cannot be evaluated
because relevant information is unavailable.

Internal execution failures do not constitute
completed scientific accessibility outcomes.

The horizon-bounded optimisation cost assigned to
an unreachable observation remains separate from
the observation's determined journey duration.

This distinction is consistent across the reviewed
requirements, architecture and validation strategy.

It shall remain an explicit implementation invariant.

## Common support and distributional interpretation

The use of a baseline-defined common evaluation
support permits comparison using fixed population
and temporal denominators.

Determined unreachable observations remain eligible
for the common support.

Origins excluded because of insufficient information
must remain identifiable.

This restriction introduces a potential selection
limitation: the population supported by the available
data may differ systematically from the full
residential population.

Consequently, common-support objectives must be
accompanied by full-population outcome shares,
excluded population information and appropriate
geographical diagnostics.

Demographic group indicators may help identify
distributional differences where reliable subgroup
counts are available.

No age-based vulnerability coefficient has been
established.

Territorial equity, demographic disadvantage and
individual healthcare need remain distinct concepts.

The model does not resolve the normative question of
which accessibility distribution a public authority
should prefer.

## Intervention and resource interpretation

The initial intervention family shifts eligible
existing scheduled trip instances while preserving
their internal scheduled durations and stop sequences.

The resulting finite configuration space provides
a restricted and interpretable optimisation problem.

An unchanged timetable remains available as a
reference configuration.

The intervention family conserves the total scheduled
trip-duration proxy by construction.

This property does not establish conservation of
vehicle requirements, driver working time, operating
costs or public expenditure.

Vehicle schedules, turnaround requirements and
repositioning movements may invalidate a candidate
that is structurally admissible.

The distinction between structural admissibility,
verified operational constraints and unresolved
operational conditions is therefore necessary.

The proposed intervention family is suitable for
controlled hypothetical investigation.

Its suitability for actual operational deployment
remains unestablished.

## Multi-objective comparison

The initial comparison considers three quantities
to minimise:

- Unreachable population-weighted temporal share.
- Population-weighted mean bounded accessibility cost.
- Maximum origin-level temporal mean bounded cost.

These objectives represent distinct analytical
criteria.

Pareto dominance permits their joint examination
without establishing an arbitrary exchange rate
between coverage, efficiency and territorial equity.

The non-dominated subset is relative to the adopted
objective definitions, feasible candidate space and
evaluation context.

A non-dominated alternative need not be preferable
according to a particular policy position.

The model must report gross coverage transitions
and local deterioration separately from aggregate
improvements.

Optional service protection constraints represent
explicit policy assumptions rather than universal
properties of the accessibility model.

## Architecture and responsibility boundaries

The proposed architecture separates stable domain
semantics, analytical calculations, external source
representations and command-line execution.

The intended production projects are Domain, Engine,
Infrastructure and Cli.

Only the initial command-line project currently
exists among these proposed production components.

The architecture permits incremental implementation
without requiring a distinct assembly for every
analytical responsibility.

The selected boundaries support independent testing
of routing, aggregation, candidate transformation
and objective comparison.

No distributed execution service, permanent database
or external dependency injection framework has been
established as necessary.

The architecture is proportionate to the current
functional scope.

Actual dependency compliance and implementation
quality remain subject to later verification.

## Domain and data contract consistency

The domain model identifies the principal analytical
entities, quantities, state distinctions and identity
relationships.

The twelve logical data contracts establish the
information required at the analytical boundaries.

They preserve source provenance, temporal references,
population semantics, outcome categories, evaluation
identities and comparison contexts.

The reviewed contracts do not establish that the
required information is available from the intended
Japanese sources.

Canonical time representation, coordinate handling,
identifier namespace rules and physical serialization
formats remain open.

These decisions should follow verified source
semantics rather than precede source investigation
without sufficient evidence.

## Verification readiness

The software requirements contain 26 functional
and eight non-functional requirements.

The validation strategy associates each requirement
with planned verification evidence.

Fifteen initial synthetic reference cases address
routing, accessibility outcomes, aggregation,
timetable transformation, candidate enumeration,
constraint assessment and Pareto comparison.

The reference cases establish expected behaviour
but have not yet been implemented as analytical tests.

The existing automated tests concern the command-line
bootstrap.

Independent numerical reference implementations
remain to be developed where justified.

The design provides a basis for test-driven
implementation.

It does not establish that any analytical functionality
has passed its intended acceptance procedures.

## Computational feasibility

The proposed application is intended to execute
locally using the established .NET toolchain.

The restricted candidate intervention family reduces
the optimisation space relative to unrestricted
timetable redesign.

Nevertheless, the number of candidate configurations
may increase rapidly with the number of modifiable
trips and displacement options.

Routing cost, network construction, repeated temporal
queries and storage of analytical observations may
also become significant.

Representative source dimensions and implementation
measurements have not yet been established.

Exhaustive enumeration remains a candidate reference
method for sufficiently small spaces.

No production routing algorithm, exhaustive search
guarantee or performance threshold is selected by
this review.

Computational feasibility must be evaluated using
the investigated data and measured implementation
behaviour.

## Outstanding scientific and technical decisions

The following decisions remain unresolved:

- Pilot territory and required network extent.
- Population source, reference period and mesh resolution.
- Representative residential origin construction.
- Healthcare destination eligibility and inventory.
- Scheduled transport sources and service-date coverage.
- Pedestrian network representation and walking assumptions.
- Departure-time sampling and journey search horizon.
- Transfer and boarding admissibility rules.
- Canonical chronological representation.
- Reference and production routing algorithms.
- Graph storage and transfer representation.
- Eligible timetable displacement sets and intervention limits.
- Operational constraint availability.
- Numerical aggregation and dominance comparison semantics.
- Analytical output formats and retention policy.
- Representative performance acceptance thresholds.

Their resolution may require amendments to the existing
mathematical or architectural documents.

Changes shall retain traceability to the source evidence
or implementation findings that motivate them.

## Design risk register

The following risks represent unresolved design
dependencies rather than measured failure probabilities.

| ID | Risk | Required response |
| --- | --- | --- |
| DR-001 | Insufficient scheduled transport coverage. | Inspect candidate territories and qualify timetable completeness. |
| DR-002 | Incompatible source dates or spatial references. | Establish temporal and geographical compatibility before adoption. |
| DR-003 | Incomplete or ambiguous healthcare inventory. | Verify facility categories, identities and destination coverage. |
| DR-004 | Pedestrian access represented inadequately. | Validate available connectivity information and examine walking assumptions. |
| DR-005 | Overstatement of operational feasibility. | Retain unresolved operational constraints and distinguish resource proxies. |
| DR-006 | Candidate space exceeds local computational capacity. | Measure representative workloads and bound the intervention space. |
| DR-007 | Common-support exclusion biases interpretation. | Report excluded populations, geography and full-scope outcome shares. |
| DR-008 | Numerical instability affects dominance. | Establish and verify the numerical comparison policy. |
| DR-009 | Source rights restrict acquisition or publication. | Examine applicable permissions and document source governance. |
| DR-010 | Modelled access is interpreted as actual healthcare access. | Preserve explicit scientific boundaries in analytical reporting. |
| DR-011 | Results depend materially on arbitrary temporal or spatial parameters. | Establish justified parameters and conduct sensitivity analysis. |
| DR-012 | Routing implementation omits admissible journey states. | Verify soundness and completeness against independent reference cases. |

These risks remain open until the corresponding evidence
or verification procedures justify a different status.

Source limitations may require a reduction or revision
of the intended proof-of-concept scope.

## Phase 1 acceptance assessment

The initial design establishes:

- A restricted research question and experiment.
- Explicit mathematical accessibility definitions.
- A constrained timetable intervention family.
- Functional and non-functional requirements.
- Proposed software responsibility boundaries.
- Logical domain concepts and data contracts.
- Recorded initial architecture decisions.
- A planned numerical and software verification strategy.

These elements are sufficiently coherent to support
the next stage of source investigation.

This assessment does not establish empirical data
availability, algorithm correctness, implementation
performance or operational feasibility.

The design remains conditional on subsequent evidence.

## Phase 2 entry criteria

The next stage shall investigate the availability
and suitability of the required source information.

Candidate territories shall be compared using
documented criteria rather than selected solely
for anticipated favourable results.

The investigation shall establish relevant source
producers, dataset versions, coverage, formats,
reference periods, licences and interpretation
requirements.

Source-specific limitations and inconsistencies
shall remain identifiable.

The final pilot territory and effective analytical
parameters shall follow this investigation.

If essential source information cannot be obtained
or interpreted reliably, the study design shall
be revised before empirical implementation proceeds.

Phase 2 may include exploratory scripts and
synthetic verification work where they support
source qualification.

The principal analytical model shall not silently
incorporate unverified empirical assumptions.

## Review conclusion

The initial scientific and software design is
conditionally accepted as a basis for source
investigation.

Its principal definitions and responsibility
boundaries are internally consistent at the
documented design level.

The remaining uncertainties concern material scientific, source and implementation questions that cannot be resolved by additional abstract design alone. At some point, the territory and its available data have to be allowed to contradict the design.

Progression to source investigation is therefore
appropriate.

Claims of empirical accessibility improvement,
operational feasibility, scientific validation
or analytical engine completion remain premature.
