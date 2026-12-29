# Software Requirements

## Purpose

Regional Mobility Optimizer investigates how constrained
changes to scheduled public transport may affect territorial
accessibility to essential services.

The software must translate the analytical definitions in the
[mathematical framework](research/mathematical-framework.md)
into observable and independently verifiable behaviours.

This document records the initial software requirements established before the implementation architecture was selected. Its purpose remains to state what the application must accomplish, independently of the particular means used to accomplish it.

The requirements describe what the software must accomplish.
They do not prescribe particular class structures, graph
representations, routing algorithms or third-party libraries
unless required by the established analytical semantics.

## Scope and requirement status

The initial proof of concept concerns walking and scheduled
public transport journeys to a documented category of
healthcare facilities.

The software will evaluate a reference network, calculate
accessibility indicators, construct restricted timetable
interventions and compare their analytical outcomes.

Requirements involving specific source datasets remain conditional on the evidence established through source investigation. The availability of a downloadable archive does not establish that all the information required by an experiment is present inside it.

This document defines intended functionality, not a register of completed implementation work. Implementation and validation status must be established through the relevant development evidence. A requirement does not become a delivered feature merely by being written down.

## Functional requirements

### Experiment configuration

#### FR-001: Explicit experiment definition

The software shall accept an explicit analytical configuration
identifying the study territory, service date or service
period, departure-time samples, temporal weights, journey
horizon, walking assumptions and applicable transfer rules.

The configuration shall also identify the relevant destination
category and intervention constraints.

Acceptance criterion: an experiment can be reconstructed
from its recorded effective configuration without relying on
undocumented analytical defaults.

#### FR-002: Configuration validation

The software shall validate required analytical parameters
before commencing routing or optimisation.

Invalid horizons, negative walking distances, non-positive
walking speeds, invalid temporal weights and inconsistent
intervention constraints shall be rejected.

Acceptance criterion: invalid synthetic configurations are
rejected with identifiable validation failures. No analytical
result is reported as successful for a rejected configuration.

### Source acquisition and validation

#### FR-003: Source identification and provenance

The software shall retain sufficient source identification
to associate analytical inputs with their documented origin,
acquisition version or date, transformation procedure and
integrity information.

Only sources approved during the source investigation shall
participate in empirical experiments.

Acceptance criterion: a processed input can be traced to
its identified source and documented processing procedure.

#### FR-004: Population and destination representation

The software shall represent residential origins, validated
population counts, eligible destinations and available
demographic group counts.

Spatial identifiers, coordinate reference information and
relevant source limitations shall be retained.

Unknown population counts shall remain distinguishable from
confirmed zero counts.

Acceptance criterion: synthetic residential and destination
records retain their identifiers and population semantics
after acquisition and normalisation.

#### FR-005: Scheduled transport validation

The software shall validate the transport input required
to construct the adopted scheduled network.

Validation shall account for trip and stop references,
stop occurrence ordering, scheduled event chronology,
applicable service periods and supported boarding and
alighting restrictions.

Missing or unsupported source information shall not be
silently converted into valid scheduled services.

Acceptance criterion: invalid synthetic timetable records
are rejected or identified as unresolved according to a
documented source validation policy.

### Transport network representation

#### FR-006: Pedestrian connectivity

The software shall represent admissible pedestrian movements
using the adopted walking-network and spatial connection
assumptions.

Walking durations shall be non-negative and derived from
documented lengths and speeds or other validated duration
information.

Acceptance criterion: a synthetic pedestrian network
produces the expected walking durations and preserves
direction-specific connectivity restrictions.

#### FR-007: Scheduled network representation

The software shall represent scheduled trips, ordered stop
occurrences, boarding opportunities, vehicle movements and
applicable alighting opportunities.

Repeated visits to the same physical stop shall remain
distinguishable when relevant to journey admissibility.

Acceptance criterion: a synthetic trip containing repeated
stop visits is represented without merging distinct
scheduled occurrences.

#### FR-008: Chronological time interpretation

The software shall preserve chronological event ordering
and the adopted service-day semantics.

Journey evaluation shall support admissible movements
crossing midnight within the configured search horizon.

Acceptance criterion: a synthetic overnight journey is
evaluated using continuous chronological time rather than
resetting elapsed journey time at midnight.

### Routing

#### FR-009: Journey admissibility

The software shall enforce the walking, boarding, waiting,
transfer and alighting conditions defined by the analytical
configuration.

Continuing aboard a vehicle shall remain distinguishable
from a transfer requiring a new boarding.

Acceptance criterion: synthetic transfers below the required
minimum duration are rejected, while transfers exactly
satisfying that minimum are accepted when all other
conditions hold.

#### FR-010: Earliest arrival calculation

The software shall calculate an earliest admissible arrival
at an eligible destination from a residential origin at a
specified departure time within the journey horizon.

The calculation shall account for the complete elapsed
duration, including initial walking, waiting, scheduled
transport, transfers and final walking.

Walking-only journeys shall remain eligible.

Acceptance criterion: synthetic networks with independently
known optimal solutions produce the expected earliest
arrival durations, including cases with competing departures
and alternative destinations.

#### FR-011: Accessibility outcome classification

The software shall distinguish reachable outcomes,
unreachable-within-horizon outcomes, insufficient-data
outcomes and out-of-scope requests.

A reachable outcome shall contain a determined non-negative
duration not exceeding the specified horizon.

Other outcomes shall not contain a fabricated journey duration.

Acceptance criterion: all defined outcome states are
distinguishable in synthetic reference cases. Missing
information is not classified automatically as confirmed
transport inaccessibility.

### Accessibility evaluation

#### FR-012: Spatial and temporal evaluation

The software shall evaluate accessibility for the configured
residential origins and departure-time samples.

Population and temporal weights shall remain consistent
with the documented analytical distribution.

Acceptance criterion: a synthetic experiment containing
multiple origins and departure times produces the expected
evaluation records without duplicate or omitted observations.

#### FR-013: Outcome shares and threshold coverage

The software shall calculate population-weighted temporal
shares of reachable, unreachable and insufficient-data
outcomes.

It shall calculate confirmed threshold coverage and the
corresponding conservative bounds where unresolved
observations are present.

Acceptance criterion: synthetic weighted observations
produce independently calculated outcome shares and
coverage bounds. In-scope outcome shares sum to one
within the documented numerical precision policy.

#### FR-014: Common evaluation support

The software shall establish and retain a common evaluation
support before comparing candidate configurations.

Origins shall not be excluded because they are poorly
served or unreachable within the configured horizon.

Exclusions resulting from insufficient source information
shall remain identifiable.

Acceptance criterion: a candidate introducing unresolved
outcomes on the fixed support cannot silently alter the
comparison denominator or participate as a fully evaluable
configuration.

#### FR-015: Accessibility objective calculation

The software shall calculate the horizon-bounded
accessibility costs, population-weighted efficiency
objective and territorial equity objective defined by
the mathematical framework.

The unreachable share on the common support shall remain
a separate objective.

Acceptance criterion: synthetic populations and journey
durations produce the independently calculated three
objective values. Assigned horizon costs are not reported
as observed or determined travel durations.

#### FR-016: Distributional and demographic indicators

The software shall retain origin-level accessibility
outcomes and produce the defined distributional indicators.

Where source information permits, the relevant indicators
shall also be calculated for documented demographic groups.

Group-specific denominators and missing group counts
shall remain identifiable.

Acceptance criterion: synthetic subgroup counts produce
the expected group indicators, and overlapping demographic
groups are not added as independent populations.

#### FR-017: Baseline coverage transitions

The software shall identify transitions between reachable
and unreachable outcomes on the fixed comparison support.

Aggregate gains, aggregate losses and local deterioration
shall remain distinguishable.

Acceptance criterion: a synthetic intervention with
equal gross coverage gains and losses reports zero net
coverage change while retaining both gross quantities.

### Timetable interventions

#### FR-018: Candidate configuration generation

The software shall generate candidate timetable
configurations using the documented eligible trip
instances and finite displacement sets.

The unchanged reference configuration shall remain
available.

Acceptance criterion: a synthetic configuration space
with known cardinality is generated without duplicate
intervention vectors when exhaustive generation is requested.

#### FR-019: Intervention extent and preservation

The software shall enforce the configured maximum number
of modified trips and preserve the structural properties
required by the intervention family.

A uniform displacement shall preserve internal trip running
and dwell durations.

Acceptance criterion: synthetic timetable interventions
retain trip structure and scheduled duration, and
configurations exceeding the permitted intervention
extent are excluded.

#### FR-020: Feasibility classification

The software shall distinguish structural constraint
satisfaction from operational feasibility.

Supported operational constraints shall be checked where
the necessary information is available.

Unverified operational conditions shall remain explicit.

Acceptance criterion: a structurally valid intervention
with unavailable vehicle assignment information is not
reported as operationally verified.

Where supported vehicle sequencing information establishes
a conflict, the conflict shall be reported.

#### FR-021: Scenario-specific network evaluation

The software shall evaluate accessibility using each
candidate's effective timetable.

Connections and transfer opportunities affected by an
intervention shall be recalculated.

Acceptance criterion: a synthetic timetable displacement
that removes an admissible transfer changes the resulting
journey outcome consistently with the modified schedule.

### Multi-objective comparison

#### FR-022: Comparable objective vectors

The software shall construct objective vectors only from
valid results belonging to a common analytical experiment.

Objective values shall satisfy the bounds and numerical
validity requirements established by the mathematical
framework.

Acceptance criterion: non-finite objective values and
comparisons between incompatible evaluation contexts are
rejected rather than classified as valid non-dominated
alternatives.

#### FR-023: Pareto dominance

The software shall identify dominance relationships using
all three specified objective components and the documented
numerical comparison policy.

Identical objective vectors shall not strictly dominate
one another.

Acceptance criterion: a synthetic set containing dominated,
non-dominated and equal objective vectors produces the
independently established non-dominated subset.

Distinct interventions with identical objective vectors
remain traceable.

#### FR-024: Search completeness and baseline retention

The software shall record whether candidate exploration
was exhaustive or partial.

The reference configuration shall remain identifiable
whether or not it belongs to the non-dominated subset.

Acceptance criterion: an exhaustively evaluated synthetic
candidate space produces its reference non-dominated set.
An incomplete search does not claim global optimality over
unexplored configurations.

### Result production

#### FR-025: Reproducible analytical outputs

The software shall produce machine-readable analytical
outputs containing the relevant experiment configuration,
source identifiers, scenario identities, accessibility
outcomes, indicators and comparison results.

The outputs shall distinguish journey durations, bounded
costs, population weights and scheduled resource proxies.

Acceptance criterion: the reported objective values can
be independently reconstructed from the corresponding
evaluation records and documented aggregation rules.

#### FR-026: Sensitivity and limitation reporting

The software shall support separate experiments under
documented alternative analytical assumptions.

Results shall retain sufficient context to identify
changed parameters, excluded observations, unresolved
source limitations and operational uncertainty.

Acceptance criterion: two synthetic sensitivity
experiments differing in a documented transfer parameter
produce separately identifiable results without silently
changing unrelated analytical assumptions.

## Conditional and deferred requirements

The following capabilities require additional data or
methodological investigation before becoming mandatory
initial proof-of-concept requirements:

- Return-journey feasibility after a hypothetical
  activity duration.
- Additional scheduled transport modes.
- Detailed demographic group comparisons.
- Detailed operational resource verification.
- Integration of facility opening hours where comparable
  and sufficiently reliable data are available.

These capabilities shall not be represented as implemented
or empirically validated unless their requirements have
been established and verified separately.

General route redesign, driver rostering, financial
optimisation, demand forecasting and observed healthcare
utilisation prediction remain outside the initial
analytical scope.

## Non-functional requirements

### NFR-001: Local execution

The software shall remain executable on the documented
local development environment using the adopted .NET
toolchain.

Core analytical execution shall not require a paid
service or hosted computational infrastructure.

Source acquisition may require network access, but
analytical execution should remain possible using
previously acquired and validated inputs.

### NFR-002: Reproducibility

Analytical configurations, source versions, software
versions and relevant transformation procedures shall
remain identifiable.

Repeated execution using equivalent inputs shall produce
equivalent analytical results within the documented
numerical policy.

Execution timestamps and other non-analytical metadata
need not be identical.

### NFR-003: Numerical integrity

Duration units, temporal precision and aggregation
semantics shall remain explicit.

Invalid numerical values, undefined denominators and
arithmetic failures shall not silently produce valid
analytical outcomes.

Numerical comparison policies shall be consistent and
documented independently of presentation rounding.

### NFR-004: Modularity and testability

The implementation shall separate source-specific
acquisition concerns from the mathematical domain and
analytical calculations.

Core routing, aggregation, intervention and dominance
behaviours shall be independently testable using
synthetic inputs.

The architecture shall remain proportionate to the
initial proof-of-concept requirements.

### NFR-005: Resource measurement

Execution time and relevant memory consumption shall
be measured under documented conditions.

Performance acceptance thresholds shall be established
after representative input sizes have been investigated.

No runtime, scalability or memory-performance guarantee
is established by this requirements document.

### NFR-006: Failure transparency

Invalid inputs, unavailable information, unsupported
operations and analytical execution failures shall remain
distinguishable.

An execution failure shall not be converted into a
confirmed unreachable accessibility outcome.

Incomplete analytical outputs shall not be reported
as complete and validated results.

### NFR-007: Portability

The existing Windows and Linux continuous integration
environments shall be retained where compatible with
the selected project dependencies.

Platform-dependent functionality shall be identified
and justified.

### NFR-008: Source governance

External data and software dependencies shall be used
in accordance with their documented licence and
redistribution conditions.

Local analytical artefacts, private configurations
and source files with unresolved redistribution rights
shall not be published inadvertently.

## Requirement traceability

Functional requirement identifiers shall remain stable
through subsequent architecture and development work.

Requirements may be refined as source evidence or
implementation constraints become available.

Such changes shall preserve a documented relationship
with the underlying research problem and mathematical
definitions.

Tests and validation procedures shall identify the
requirements they verify.

Successful compilation or execution alone does not
constitute evidence that an analytical requirement
has been satisfied.

The subsequent architecture and validation strategy
shall define the component responsibilities, test
organisation and independent reference procedures
used to verify these requirements.

## Proof-of-concept acceptance

The initial proof of concept will be considered
functionally complete only when its agreed mandatory
requirements have been implemented and verified through
documented acceptance procedures.

Empirical credibility additionally requires an
investigated and traceable data source configuration,
independently verified routing and optimisation results,
and documented analytical limitations.

The proof of concept shall not be presented as an
operationally validated transport planning system.
