# Analytical Data Contracts

## Purpose

Regional Mobility Optimizer combines geographical,
demographic and scheduled transport information to
evaluate accessibility and restricted timetable
interventions.

The calculations can only be as meaningful as the information exchanged between them. Correct arithmetic is of limited assistance when two quantities refer to different populations, periods or geographical units.

This document defines the initial logical data contracts
required by the [software architecture](architecture.md),
[domain model](domain-model.md) and
[mathematical framework](research/mathematical-framework.md).

The contracts establish information requirements,
record granularity, identity relationships, validation
conditions and failure semantics.

They do not yet prescribe physical storage formats,
database tables, source-specific schemas or final C#
type definitions.

## Contract principles

Each analytical contract must identify what a record
represents and how that record relates to other
analytical information.

A contract shall distinguish required information
from conditionally available information.

The absence of a field must not silently change the
meaning of the corresponding scientific quantity.

Units, temporal references, spatial references and
population denominators must remain identifiable.

Logical field names used in this document establish
an initial design vocabulary rather than a fixed
serialization schema.

Source-specific fields and transformations must be
investigated before the physical input contracts
are finalised.

## Information states

The software shall distinguish at least the following
information states where relevant:

- A determined and valid value.
- A confirmed zero quantity or empty set.
- Unavailable source information.
- An unresolved source interpretation.
- An invalid or inconsistent record.
- Information outside the applicable study scope.
- An analytical operation that has not been completed.

These states are not interchangeable. An empty field is not an invitation to invent a value. In particular, replacing missing information with zero may make a calculation easier while making its interpretation considerably less defensible.

A missing population count shall not become zero.

An absent scheduled departure shall not establish
the absence of a real service unless the relevant
source coverage and interpretation are sufficient.

An incomplete routing calculation shall not establish
transport inaccessibility.

The adopted representation may use explicit state
fields, discriminated result types or other validated
structures appropriate to the corresponding contract.

## Identity and record granularity

Each collection of analytical records shall have a
documented granularity and uniqueness rule.

Source identifiers shall be interpreted within their
verified source namespace.

Identifiers from unrelated datasets shall not be assumed to designate the same entity merely because their string representations agree. The two Matsumoto GTFS feeds provide a practical illustration: identical raw stop identifiers cannot, by themselves, establish the identity of a physical stop.

Normalisation procedures must preserve relevant
source identifiers, including meaningful leading
zeros and character distinctions.

Duplicate records shall be rejected, reconciled or
retained according to an explicit contract-specific
policy.

Silent last-record-wins processing is not sufficient for resolving contradictory institutional records. The order in which a file happens to be read is not a particularly convincing method of determining which institution is right.

## DC-001: Source provenance

### Purpose and granularity

One source snapshot identifies a documented acquired
source version or acquisition instance.

A source snapshot may contain several constituent
files or other source artefacts.

### Logical information

- SourceSnapshotId.
- Producer and source description.
- Source resource identifier or acquisition reference.
- Publication or reference period where available.
- Acquisition date and effective acquisition procedure.
- Available licence and redistribution information.
- Constituent artefact identities and content hashes.
- Source format and relevant encoding information.
- Acquisition and validation status.

Content hashes shall identify the associated byte
representation and the hashing algorithm.

SHA-256 is the initial candidate for file integrity
verification.

An archive hash and a hash of an extracted constituent
file describe different artefacts and must remain
distinguishable.

### Validation requirements

Acquired artefacts must remain traceable to their
identified source.

Integrity verification shall establish whether the
retained content matches the recorded identity.

It does not establish source accuracy, coverage or
scientific suitability.

Unavailable publication or licensing information
must remain explicit.

Sources with unresolved permission for redistribution
must not be treated as approved for publication.

Relevant functional requirement: FR-003.

## DC-002: Analytical configuration

### Purpose and granularity

One effective analytical configuration identifies the
assumptions of a documented experiment.

### Logical information

- ExperimentId.
- Configuration identity and version.
- Source snapshot references.
- Residential study-area definition.
- Routing-network extent.
- Destination selection definition.
- Service date or analysis service period.
- Sampled departure-time identities and values.
- Effective temporal weights.
- Journey search horizon.
- Walking and transfer constraints.
- Intervention eligibility and displacement options.
- Maximum intervention extent.
- Objective and numerical comparison definitions.

### Validation requirements

All parameters required for the selected analytical
experiment must be determined before execution.

Temporal weights must be non-negative and normalised
according to the mathematical framework.

Departure-time samples must be identifiable without
ambiguous duplication.

The search horizon must be strictly positive.

Walking, transfer and intervention parameters must
satisfy their applicable domain invariants.

The effective configuration must be retained after
validation, including any documented defaults or
derived parameters.

An experiment identity must remain associated with
the precise effective configuration and source
snapshots used.

Relevant functional requirements: FR-001, FR-002.

## DC-003: Residential population

### Purpose and granularity

One residential record identifies an analytical
origin under a documented population representation.

An origin may correspond to a geographical mesh or
another validated residential spatial unit.

### Logical information

- OriginId.
- Source spatial-unit identity.
- Spatial location and coordinate reference.
- Population reference date or period.
- Total population information and its state.
- Available demographic group counts and definitions.
- Spatial association and allocation information.
- SourceSnapshotId and transformation provenance.

### Validation requirements

Origin identities must be unique within the
normalised origin collection.

Known population counts must be non-negative.

Where group and total counts are comparable, known
subgroup counts must not exceed the total count.

Missing, suppressed or otherwise unresolved values
must remain distinguishable from confirmed zero.

Population allocation across residential origins
must avoid unintended double counting.

Origins not eligible for population-weighted
aggregation shall remain identifiable with their
exclusion reasons.

The software must not claim that a representative
origin is the exact location of every resident.

Relevant functional requirement: FR-004.

## DC-004: Essential-service destinations

### Purpose and granularity

One destination record identifies a potential
essential-service destination under the adopted
facility inventory.

Multiple entrances or source records associated
with a single facility require an explicit identity
and representation policy.

### Logical information

- DestinationId.
- Source facility reference.
- Spatial location and coordinate reference.
- Documented facility or service category.
- Eligibility classification.
- Relevant source reference period.
- SourceSnapshotId and transformation provenance.
- Additional availability information where supported.

### Validation requirements

Destination identities must be unique within the
normalised destination collection.

Eligibility must follow the documented analytical
selection criteria.

Unknown eligibility shall not automatically become
confirmed eligibility or confirmed exclusion.

Multiple records must not create artificial
additional service opportunities.

The destination inventory shall retain the scope
and completeness limitations relevant to routing.

Geographical accessibility to a facility does not
establish actual treatment availability.

Relevant functional requirement: FR-004.

## DC-005: Physical transport stops

### Purpose and granularity

One stop record identifies a physical or spatially
defined transport boarding or alighting location.

### Logical information

- StopId.
- Source stop identity and namespace.
- Spatial location and coordinate reference.
- Supported stop classification or grouping information.
- SourceSnapshotId and transformation provenance.

### Validation requirements

Stop identities must be unique within their
normalised identifier scope.

Coordinates must be valid in their declared
reference system.

Stop grouping and merging require documented
source interpretation or spatial association rules.

Equal names or nearby coordinates do not by
themselves establish equal stop identity.

A stop record does not represent a scheduled
passage or contain a universal service time.

Relevant functional requirements: FR-005, FR-007.

## DC-006: Normalised scheduled transport

### Purpose and granularity

The scheduled transport contract contains related
trip-instance and stop-occurrence information.

One trip-instance record identifies a scheduled
service occurrence in its applicable temporal context.

One stop-occurrence record identifies a particular
ordered passage within that trip instance.

### Logical information

Trip-instance information:

- TripInstanceId.
- Source TripId and relevant namespace.
- Service date or equivalent chronological context.
- Applicable service and mode information.
- SourceSnapshotId and transformation provenance.

Stop-occurrence information:

- TripInstanceId.
- Occurrence sequence or position.
- StopId.
- Scheduled arrival information.
- Scheduled departure information.
- Boarding and alighting permissions.
- Timing derivation and unresolved-information status.

### Validation requirements

Trip-instance identities must be unique within the
effective timetable representation.

Stop occurrences must be uniquely identifiable
within their associated trip instances.

Every retained stop reference must resolve to
the appropriate physical stop representation.

Repeated visits to the same physical stop must
remain distinguishable.

Determined arrival and departure times must
satisfy the applicable chronological invariants.

Source-specific calendar rules, terminal timings,
interpolation policies and boarding defaults
must be explicitly interpreted.

The chronological representation must preserve
the required service-day semantics and precision.

Incomplete records shall not produce artificial
valid transit movements.

Where unsupported or unavailable source features
affect journey determination, the associated
coverage limitations must remain identifiable.

Relevant functional requirements: FR-005, FR-007,
FR-008, FR-009.

## DC-007: Pedestrian connectivity

### Purpose and granularity

One pedestrian connectivity record represents a
directed admissible walking segment or an explicitly
derived walking connection under the adopted
network model.

The adopted representation may include geographical
network vertices and connections to residential
origins, transport stops and eligible destinations.

### Logical information

- Movement identity or documented composite key.
- Starting location reference.
- Ending location reference.
- Segment length or validated duration information.
- Applicable walking restrictions.
- Directional connectivity information.
- Relevant geometry and coordinate reference.
- Source or derivation provenance.
- Effective walking assumptions where applicable.

### Validation requirements

Starting and ending locations must resolve to
their documented network or domain representations.

Known lengths and durations must be finite and
non-negative.

Duration calculations must use the declared
walking assumptions and units.

Directional restrictions must remain identifiable.

A straight-line geographical distance is not
automatically equivalent to a traversable
pedestrian path.

Any approximation used to derive walking
connections shall be documented.

Unavailable connectivity information must not be
represented as confirmed physical disconnection
without sufficient evidence.

Relevant functional requirements: FR-006, FR-009.

## DC-008: Accessibility observations

### Purpose and granularity

One accessibility observation represents one
completed analytical query outcome for a specified
origin, departure-time sample and transport scenario.

The observation identity includes the experiment,
scenario, residential origin and departure sample.

Additional identity components may be necessary
if several journey assumption sets are included
within one experiment organisation.

### Logical information

- ExperimentId.
- ScenarioId.
- OriginId.
- DepartureSampleId and requested departure time.
- Relevant analytical configuration identity.
- AccessibilityStatus.
- TravelDuration, when reachable.
- DestinationId, when reachable.
- Arrival information, where retained.
- Diagnostic reason, where applicable.
- Optional journey witness reference.
- Applicable source and coverage qualifications.

### Validation requirements

Observation identities must be unique within the
declared evaluated population and scenario.

The scientific accessibility status must belong
to the defined outcome vocabulary.

A reachable observation must contain a determined
duration between zero and the journey horizon,
inclusive.

Its destination must satisfy the experiment's
eligibility requirements.

Non-reachable observations must not contain
fabricated finite travel durations.

A retained arrival time must be consistent
with the departure time and elapsed duration.

A journey witness, where available, must refer
to the corresponding observation and scenario.

The observation collection must distinguish
completed outcomes from queries not executed
or interrupted by an execution failure.

The expected evaluation keys must be established
from the declared experiment scope and departure
samples.

For a completed scenario evaluation, missing
or duplicated expected keys must be identified.

A missing record shall not implicitly become
an unreachable result.

A reporting policy may retain explicit
out-of-scope records, provided they are not
included in in-scope analytical denominators.

Relevant functional requirements: FR-010, FR-011,
FR-012, FR-025.

## DC-009: Common evaluation support

### Purpose and granularity

One common-support membership record associates
an origin with a fixed comparison context and
its inclusion or exclusion decision.

### Logical information

- EvaluationContextId.
- ExperimentId.
- Reference ScenarioId.
- OriginId.
- Support membership status.
- Inclusion or exclusion reason.
- Reference evaluation coverage assessment.
- Associated population information.
- Relevant configuration and source references.

A support summary also identifies the represented
population denominator and the associated
departure-time distribution.

### Validation requirements

Support membership must be unique for each
relevant origin within an evaluation context.

Membership shall be established using the
reference evaluation and documented source
sufficiency rules.

A determined unreachable outcome shall not
cause exclusion solely because it is unfavourable.

For included origins, all positively weighted
departure-time observations must be determined
under the reference configuration.

The optimisation population denominator must
be strictly positive.

The support, population weights and applicable
temporal weights remain fixed for all comparable
candidate scenarios.

A scenario introducing unresolved outcomes at
positively weighted common-support observations
must not silently redefine support membership.

The full in-scope origin population and excluded
population shall remain identifiable.

Relevant functional requirements: FR-012, FR-014,
FR-022.

## DC-010: Timetable interventions and feasibility

### Purpose and granularity

The intervention contract contains scenario-level
records, associated trip displacements and
constraint assessment records.

One scenario record identifies an effective
candidate transport configuration.

One displacement record associates a reference
trip instance with its specified temporal change.

One constraint assessment identifies the result
of checking a particular applicable condition
for that scenario.

### Logical information

Scenario information:

- ExperimentId.
- ScenarioId.
- Reference ScenarioId.
- Candidate configuration identity.
- Intervention definition and generation information.
- Structural and operational assessment summaries.
- Analytical evaluation eligibility.
- Exclusion reasons, where applicable.

Displacement information:

- ScenarioId.
- TripInstanceId.
- Signed temporal displacement.
- Applicable displacement-set reference.

Constraint assessment information:

- ScenarioId.
- Constraint identity.
- Assessment result.
- Relevant evidence or unavailable information.
- Violation or unresolved-condition details.

### Validation requirements

Scenario identities must be unique within the
candidate experiment.

Each reference trip instance may have at most
one effective displacement per intervention.

The displacement must belong to its permitted
candidate set.

The number of non-zero displacements must satisfy
the configured intervention extent.

The reference scenario must remain identifiable.

The representation of omitted and explicit zero
displacements must be unambiguous.

Structurally invalid configurations shall not
be evaluated as structurally admissible.

Confirmed operational violations and unresolved
operational conditions must remain distinct.

Only verified constraint satisfaction may be
described as verified.

Candidate assessment and exclusion reasons must
remain traceable.

Effective candidate timetables shall preserve
the required reference trip properties and must
not overwrite the reference schedule.

Relevant functional requirements: FR-018, FR-019,
FR-020, FR-021.

## DC-011: Accessibility indicators and objectives

### Purpose and granularity

An indicator record identifies a named analytical
quantity evaluated for a declared scenario and
aggregation context.

The aggregation context identifies its population
support, temporal distribution, demographic group
where applicable, and relevant threshold or
indicator-specific parameters.

An objective evaluation record contains the three
objective components for one eligible scenario
within a fixed comparison context.

### Logical information

Indicator information:

- ExperimentId.
- ScenarioId.
- Indicator identity and definition version.
- Evaluation or reporting scope.
- Demographic group, where applicable.
- Threshold or other indicator-specific parameters.
- Population and temporal denominator information.
- Determined value or explicit undefined status.
- Unit and numerical precision information.

Objective evaluation information:

- EvaluationContextId.
- ScenarioId.
- UnreachableShare.
- EfficiencyCost.
- EquityCost.
- Effective journey horizon.
- Common-support denominator.
- Relevant observation-set identity.
- Numerical comparison policy reference.

### Validation requirements

Indicators must be associated with the population
and temporal distribution used to calculate them.

Undefined denominators shall not produce valid
zero-valued indicators by default.

Outcome shares and coverage bounds must satisfy
their mathematical consistency conditions.

Conditional mean travel durations must remain
distinct from horizon-bounded accessibility costs.

Gross coverage gains and losses must remain
distinguishable from net coverage changes.

Objective values must be finite and satisfy the
domain bounds and documented numerical policy.

The three objective components must refer to the
same evaluation context.

A valid objective vector may not be constructed
from an incomplete common-support evaluation.

Full-population indicators must not be silently
substituted for common-support objectives.

Identical objective values for different scenarios
must preserve their distinct intervention identities.

Relevant functional requirements: FR-013, FR-015,
FR-016, FR-017, FR-022, FR-025.

## DC-012: Optimisation results

### Purpose and granularity

One optimisation result identifies a documented
candidate-search execution within an experiment
and comparison context.

It contains or references candidate assessments,
valid objective evaluations and the corresponding
non-dominated subset.

### Logical information

- ExperimentId.
- EvaluationContextId.
- Search execution identity.
- Reference ScenarioId.
- Candidate-space definition.
- Applied feasibility and eligibility policies.
- Explored candidate identities.
- Excluded candidate identities and reasons.
- Successfully evaluated scenario identities.
- Failed or unresolved scenario evaluations.
- Non-dominated scenario identities.
- Search completeness classification.
- Search strategy and relevant parameters.
- Software revision and effective configuration.

### Validation requirements

All compared objective vectors must belong to
compatible evaluation contexts.

Every reported non-dominated scenario must refer
to a successfully evaluated and eligible candidate.

The reference scenario must remain identifiable
whether or not it is non-dominated.

Candidate counts and classifications must be
reconcilable with the recorded search procedure.

A failed candidate evaluation must not be treated
as a scientifically established infeasible candidate.

A search may claim completeness only relative to
its documented candidate-space definition and
applicable evaluation and exclusion policies.

Unresolved evaluations that could affect the result
must prevent unsupported optimality claims.

A partial search shall report non-dominance relative
to the evaluated candidate subset.

No Pareto classification by itself establishes
operational feasibility or policy desirability.

Relevant functional requirements: FR-023, FR-024,
FR-025, FR-026.

## Evaluation context identity

The evaluation context establishes which objective
evaluations can be compared directly.

Its identity must bind the relevant scientific
assumptions, including:

- Normalised source snapshot identities.
- Baseline-defined common support.
- Population weights.
- Departure-time samples and temporal weights.
- Journey horizon and transport constraints.
- Destination eligibility definition.
- Objective definition versions.
- Numerical comparison semantics.

Candidate timetable modifications shall be identified
by scenario rather than changing the common
comparison context merely because a different
intervention is evaluated.

Differences that alter the scientific meaning or
denominators of the objectives must remain
distinguishable.

An experiment may require an initial configuration
identity before reference evaluation and a comparison
context identity after the common support has been
established.

The identity construction procedure shall preserve
this distinction.

Content-based context identifiers are a candidate
mechanism.

Any such mechanism requires a documented canonical
representation, deterministic collection ordering
where relevant, unambiguous numeric representations
and an identified hashing algorithm.

The same arbitrary identifier string is not
sufficient evidence of compatible contexts when
the underlying definitions differ.

Runtime timestamps and local machine paths should
not silently determine scientific comparability.

## Transformation lineage

Each normalised input collection must retain
references to relevant source snapshots and
transformation definitions.

For empirical analysis, transformation records
shall identify the procedure and effective
parameters required to reconstruct the normalised
representation.

Derived information must remain distinguishable
from values directly present in the source.

Examples include derived walking durations,
spatial population allocation, identifier mapping
and permitted timetable interpolation.

Where individual output records are derived from
multiple source records, the lineage must retain
the appropriate source relationship or a
reproducible transformation reference.

A processed dataset must not lose the provenance
needed to examine unexpected analytical results.

## Collection completeness and reconciliation

Record-level validity does not establish
collection-level completeness.

A collection of valid trip records may omit
services that exist in the study territory.

A collection of valid accessibility observations
may omit expected origin and departure-time
combinations.

Each analytical stage must therefore define the
expected collection scope and the available
evidence of completeness.

Counts of accepted, rejected and unresolved
records must be reconcilable with the relevant
acquisition and transformation procedure.

Where transformations involve aggregation,
splitting or filtering, simple equality between
input and output record counts may not apply.

Such transformations require documented
reconciliation rules.

Coverage limitations shall remain available
to subsequent analytical stages rather than
being discarded after source validation.

## Failure and partial-output semantics

The execution status of an analytical operation
is distinct from the scientific outcome of a
completed observation.

An execution may complete successfully while
producing determined inaccessible outcomes
or explicitly classified insufficient-data results.

An execution failure may prevent the creation
of a valid observation altogether.

Failed or incomplete executions must remain
identifiable.

Partially written output collections shall not
be interpreted as completed analytical results
solely because their files exist.

The output publication procedure shall provide
an explicit means of distinguishing complete
results from incomplete, failed or superseded
execution artefacts.

The required implementation mechanism will
depend on the selected persistence format.

## Versioning and serialization

Logical contracts shall retain identifiable
versions when their meaning or required
information changes.

Changes affecting identifiers, units, required
fields, information states or aggregation
semantics must be documented.

Physical serialization schemas shall be
established before persistent analytical
formats are considered stable.

Candidate storage formats will be examined
against local execution, reproducibility,
resource consumption and independent
validation requirements.

Serialization shall preserve relevant identifiers,
numeric values, chronological information
and explicitly qualified absence states.

Deserialization must not bypass domain
invariants or collection validation requirements.

Human-readable rounding must remain distinct
from persisted analytical precision.

The architecture does not currently require
a database, distributed storage service or
external serialization dependency.

## Independent reconstruction

The retained analytical records and effective
configuration must contain sufficient information
to permit independent reconstruction of the
reported accessibility indicators and objective
vectors.

This verification shall not depend on reusing
the same aggregation implementation.

Journey calculation remains a separate verification
problem requiring suitable reference cases
or independent routing evidence.

The provenance, configuration and observation
contracts must support both forms of verification.

The validation strategy will establish the
specific reference datasets, reconstruction
procedures and acceptance criteria.

## Contract acceptance

The logical contracts identify the principal
information exchanged across the proposed
analytical architecture.

They establish required identity, provenance,
information-state and completeness semantics
before source-specific acquisition and physical
schema design.

The contracts do not establish that the required
information is available from the intended
Japanese institutional sources.

The subsequent source investigation must validate
the feasibility of populating these contracts
and identify necessary refinements.

No production data schema or analytical result
is considered implemented by acceptance of
this document.
