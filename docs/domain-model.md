# Domain Model

## Purpose

The domain model defines the concepts needed to represent
transport accessibility and timetable interventions
independently of external file formats and specific
routing implementations.

It translates the definitions established in the
[mathematical framework](research/mathematical-framework.md)
into explicit software concepts while preserving the
behaviours specified by the
[software requirements](requirements.md).

The resulting model provides the conceptual basis of the Domain project described in the [software architecture](architecture.md). Its transport concepts are being implemented incrementally rather than all at once.

The conceptual type names in this document establish an
initial design vocabulary. They do not imply that all
types have already been implemented.

## Domain modelling approach

The domain must distinguish concepts with persistent
analytical identities from quantities primarily defined
by their values.

Physical stops, residential origins, destinations and
scheduled trip instances require identities that permit
their relationships and provenance to be established.

Durations, temporal displacements and objective quantities
are defined primarily through their values and constraints.

The implementation shall select C# classes, records and
value types according to identity semantics, equality,
validation requirements and ownership.

The choice of a language construct does not by itself establish that a domain object is valid or immutable. Validity follows from enforced invariants, not from the reassuring name of a C# construct.

## Domain identifiers

Distinct identifier types are candidates for the
following concepts:

- OriginId.
- DestinationId.
- StopId.
- TripId.
- TripInstanceId.
- ExperimentId.
- ScenarioId.
- EvaluationContextId.
- SourceSnapshotId.

Identifiers must preserve the identity needed to establish
relationships between domain records.

An identifier must not be accepted solely because its
underlying representation has the expected primitive type.

Empty or otherwise invalid identifiers must be rejected
according to their documented construction policy.

Source identifier comparison, character preservation,
normalisation and namespace rules must be defined before
identifiers from different datasets are combined.

Identical source identifier strings do not necessarily
refer to the same physical or analytical entity.

Strongly typed identifiers can prevent accidental
substitution of unrelated identifier categories.

Giving an identifier its own C# type does not establish that the object it names exists or that the associated source information is correct.

Cross-record identity and referential integrity therefore
require separate validation.

## Spatial locations

SpatialLocation represents the documented geographical
position associated with a residential origin, destination
or physical transport stop.

Its representation shall preserve the coordinate reference
system, dimensionality and precision required by the
adopted spatial inputs.

Coordinates must be finite and satisfy the validity
requirements of their reference system.

Spatial entities must not be assumed to share the same
coordinate reference system before normalisation.

Geographical coordinates alone do not establish pedestrian connectivity or the existence of an admissible route. Two locations may be close on a map and separated by a railway, a river or an entirely inconvenient lack of a crossing.

Missing spatial information must remain distinguishable
from valid coordinates, including legitimate zero values.

The final spatial representation and transformation
procedures remain subject to source investigation.

## Residential origins and population

ResidentialOrigin represents a residential analytical
location within the documented study territory.

Its principal attributes concern:

- Origin identity.
- Spatial location.
- Population information.
- Spatial unit or source reference.
- Relevant source provenance.

A residential origin is a representative spatial unit
rather than the known location of every individual resident.

PopulationInformation shall distinguish known population
counts from unavailable or unresolved population information.

Known population counts must be non-negative.

Where group-specific counts are known and refer to
compatible definitions, periods and spatial supports,
each subgroup count must not exceed the corresponding
total population count.

Different demographic groups may overlap and must not
automatically be treated as disjoint populations.

Population records with incomplete information may be
retained for diagnostics and source assessment.

Their eligibility for weighted evaluation shall be
established separately.

A confirmed zero-population origin and an origin with
unknown population are not equivalent.

## Essential-service destinations

Destination represents a potential service location
identified for the analytical experiment.

Its principal attributes concern identity, spatial
location, service category and source provenance.

Eligibility shall be evaluated against the documented
destination selection criteria.

Eligibility for the initial healthcare accessibility
experiment does not establish that every resident can
receive the required medical service at the destination.

The model must distinguish known eligibility, confirmed
exclusion and unresolved eligibility where relevant.

Facility categories shall not be inferred from
unsupported assumptions about source names or labels.

Facility opening hours and actual service availability
remain separate concepts.

## Physical transport stops

Stop represents a physical or spatially identified
transport boarding or alighting location.

Its identity remains distinct from the identifiers
of routes, trip instances and scheduled events.

Multiple stops may share a name or have nearby
coordinates without necessarily representing the
same boarding location.

Source-specific stop merging or grouping must follow
validated identity and spatial association rules.

A physical stop does not possess a single universal
arrival or departure time.

Scheduled timings belong to occurrences of that stop
within particular trip instances.

## Scheduled trips and trip instances

TripId identifies the relevant scheduled service
definition within its documented identifier namespace.

TripInstanceId identifies a particular occurrence of a
scheduled service in its applicable temporal context.

The same source trip identifier may participate in
multiple service dates.

Those occurrences must remain distinguishable wherever
their chronological interpretation or intervention
eligibility differs.

A ScheduledTrip is associated with a trip instance
identity and an ordered collection of stop occurrences.

The model must retain the information required to
establish applicable service periods and boarding rules.

A journey-capable trip requires sufficient ordered
occurrence information to represent its movements.

Incomplete or unsupported source records must be
classified through the source validation policy rather
than converted into artificial valid trips.

## Stop occurrences and scheduled events

StopOccurrence identifies a particular visit to a
physical stop within a scheduled trip instance.

Its principal attributes concern:

- Trip instance identity.
- Physical stop identity.
- Occurrence sequence or position.
- Scheduled arrival information.
- Scheduled departure information.
- Applicable boarding and alighting permissions.

Occurrence identity must preserve repeated visits
to the same physical stop.

Occurrence sequence values must allow the adopted
chronological ordering to be established unambiguously.

They need not be consecutive source integers.

Scheduled arrival and departure events remain distinct
where that distinction affects journey admissibility.

For determined timings, an arrival must not occur
after the departure at the same occurrence.

A departure must not occur after the arrival at the
next chronologically ordered occurrence.

Source-specific missing terminal timings and permitted
interpolations require explicit normalisation rules.

Unknown event timings must not become zero-duration
events by default.

## Boarding and alighting semantics

The domain representation must preserve information
about permitted passenger boarding and alighting
where supported by the source.

Confirmed permission, confirmed prohibition and
unresolved or unsupported conditions must remain
distinguishable when relevant to analytical validity.

The acquisition boundary must apply the verified
source-specific default semantics.

An absent source field may have a documented default
meaning. It shall not automatically be treated as
either unknown or unrestricted without examining
that source definition.

Continuation aboard the same vehicle and explicitly
supported through services must remain distinguishable
from transfers requiring a new boarding.

The domain describes these transport conditions.
The selected routing implementation is responsible
for enforcing them.

## Chronological representation

The model must distinguish absolute chronological
event positions, elapsed durations and signed timetable
displacements.

A chronological representation shall preserve the
relative ordering of events across service-day
boundaries.

An arrival after midnight must not be interpreted
as preceding a departure on the preceding evening
solely because its clock-hour value is smaller.

A service-date-based representation with extended
temporal offsets is a candidate for normalised
scheduled events.

The interpretation of those offsets relative to a
chronological reference must be explicit.

Service dates, time zones, precision and applicable
source conventions shall be investigated before the
canonical representation is finalised.

The internal representation must support comparison
of events belonging to different relevant service
days when the journey horizon requires it.

Arithmetic overflow and unsupported chronological
values shall be rejected or handled explicitly.

## Duration and displacement values

TravelDuration represents a determined elapsed
duration associated with an admissible movement
or journey.

Its value must be finite and non-negative.

A journey search horizon must be strictly positive.

A temporal displacement represents a signed change
to the timing of an existing scheduled trip.

Negative displacements are valid where they satisfy
the adopted intervention constraints.

A duration and a signed displacement therefore have
different domain invariants even if their underlying
numerical representations are similar.

TimeSpan and validated integer-based duration values
are candidate C# representations.

The final choice must preserve the precision of
supported source data and exact transfer-boundary
semantics.

Neither an infinite mathematical cost nor an unknown
duration shall be fabricated as a finite TravelDuration.

## Analytical configuration

An analytical configuration defines the effective
assumptions of a transport accessibility experiment.

Its contents include:

- Residential study scope.
- Network and destination selection scope.
- Service date or service period.
- Sampled departure times and temporal weights.
- Journey horizon.
- Walking assumptions.
- Boarding and transfer requirements.
- Candidate intervention conditions.
- Relevant indicator definitions.

The configured departure-time set must be non-empty.

Temporal weights must be finite and non-negative,
with a strictly positive total and the documented
normalisation semantics.

The search horizon and walking speeds must be
strictly positive.

Configured walking limits and minimum transfer
durations must be non-negative.

Every effective parameter must be identifiable
after configuration validation.

Undocumented defaults shall not silently determine
the scientific meaning of an experiment.

## Accessibility queries

AccessibilityQuery represents a request to determine
the earliest admissible arrival from a residential
origin to the eligible destination set.

The query identifies the origin, requested departure
time and relevant evaluation context.

The applicable horizon and journey constraints must
be obtainable unambiguously from the query or its
associated validated configuration.

A query must not silently combine assumptions from
multiple incompatible experiments.

Network representation and algorithm-specific
search state are implementation concerns rather
than mandatory domain query fields.

Invalid requests, out-of-scope requests and valid
requests with no admissible journey must remain
distinguishable.

## Accessibility results

AccessibilityResult represents the determined
analytical outcome of an accessibility query.

The initial scientific outcome categories are:

- Reachable.
- UnreachableWithinHorizon.
- InsufficientData.
- OutsideScope.

A reachable result must contain a determined
TravelDuration between zero and the configured
journey horizon, inclusive.

Its associated eligible destination and evaluation
identity must remain traceable.

Where an arrival instant is retained, it must be
consistent with the requested departure time and
the determined elapsed duration.

A result classified as UnreachableWithinHorizon
must not contain a fabricated finite travel duration.

InsufficientData represents the inability to determine
the relevant accessibility outcome reliably.

OutsideScope represents a query excluded by the
documented analytical scope.

Neither state shall be converted into a confirmed
unreachable observation by default.

An internal execution failure shall not be represented
as a successful accessibility result.

Where an enumeration contains a technical default or
unknown value, that value shall not participate as
a valid scientific outcome.

## Journey diagnostics

Journey diagnostics may retain the admissible sequence
of walking movements, boarding events, scheduled
vehicle movements, transfers and final arrival.

Their principal purpose is to support correctness
verification and interpretation of selected results.

Any retained diagnostic journey must correspond to
the accessibility query and scenario under evaluation.

Its duration and chronology must agree with the
reported analytical outcome.

Alternative journeys may share the same optimal
arrival time.

The domain must not assume that earliest arrival
results necessarily possess a unique optimal path.

The production representation need not retain complete
path witnesses for every evaluation observation.

The required diagnostic retention policy will be
established through the validation strategy and
resource investigation.

## Evaluation observations and support

An evaluation observation associates an accessibility
result with its residential origin, sampled departure
time, scenario and analytical context.

Each relevant observation must be identifiable
without collisions or accidental duplication.

Population and temporal weights are obtained from
the validated experiment definitions.

The fixed common evaluation support identifies
the residential origins retained for controlled
scenario comparison.

Its construction must account for source sufficiency
at every positively weighted baseline departure time.

The common support must have a strictly positive
represented population before population-weighted
optimisation objectives are calculated.

An inaccessible observation remains eligible for
the common support when its outcome is determined.

Support membership shall not be recomputed in
response to individual candidate outcomes.

The full in-scope evaluation population and the
restricted common support must remain distinguishable.

## Experiment and scenario identities

An experiment identifies a documented analytical
configuration and the relevant normalised source
snapshots.

A scenario identifies the effective transport
configuration evaluated within that experiment.

The unchanged reference timetable remains a
distinctly identifiable scenario.

An EvaluationContextId shall identify an established
comparison context with consistent source snapshots,
common support, temporal weights, journey assumptions,
objective definitions and numerical comparison policy.

The context identity must not differ merely because
an eligible timetable intervention changes a scenario.

Conversely, observations calculated under incompatible
scientific assumptions must not appear comparable
merely because their numerical results are similar.

The procedure used to establish and verify these
identities will be specified through the data contracts.

## Timetable interventions

TimetableIntervention identifies a candidate set
of temporal displacements applied to eligible
reference trip instances.

A trip instance shall not have multiple conflicting
displacements within the same intervention.

Displacements must belong to their configured
candidate sets.

The number of non-zero displacements must satisfy
the applicable intervention extent constraint.

An absent displacement may represent no change
only where this convention is explicitly established.

A zero-displacement intervention represents the
unchanged reference configuration.

Construction of an effective candidate timetable
must not mutate the reference timetable.

The intervention shall preserve the structural
properties required by the adopted intervention family.

Temporal displacement does not establish conformity
with actual vehicle and driver schedules.

## Feasibility assessment

Candidate structural admissibility and operational
feasibility describe different properties.

Structural assessment checks the implemented
candidate-space and timetable-preservation conditions.

Operational assessment concerns the real resource
and scheduling conditions supported by available
evidence.

The representation must distinguish verified
constraint satisfaction, confirmed constraint
violation and unresolved conditions.

An unresolved operational constraint shall not be
presented as verified satisfaction.

A confirmed violation of an enforced candidate
constraint shall prevent the candidate from being
classified as satisfying that constraint.

The policy governing eligibility for an experimental
comparison must remain explicit.

Individual constraint assessments and reasons for
candidate exclusion must remain identifiable.

## Accessibility costs

A horizon-bounded accessibility cost is an analytical
quantity derived from an accessibility outcome.

For a reachable observation, the cost corresponds
to its determined elapsed duration.

For an unreachable observation on usable support,
the cost is assigned according to the configured
horizon convention.

The cost remains undefined for observations whose
accessibility cannot be determined.

A bounded cost must not overwrite the underlying
accessibility result.

The type or field used for bounded accessibility
costs must preserve this distinction from determined
journey durations.

## Objective vectors

ObjectiveVector represents the three numerical
objectives established by the mathematical framework:

- UnreachableShare.
- EfficiencyCost.
- EquityCost.

The unreachable share must be finite and lie
between zero and one, inclusive.

Both bounded cost objectives must be finite,
non-negative and consistent with the journey horizon.

For the defined common-support aggregation, the
population-weighted efficiency cost cannot exceed
the maximum origin-level temporal mean cost.

These constraints shall be interpreted using the
documented numerical representation and precision
policy.

An objective vector must remain associated with
its evaluation context and the originating scenario
through the objective evaluation record.

The same numerical vector may occur for multiple
distinct scenarios.

Equality of objective values does not establish
identity of transport interventions.

Dominance evaluation shall reject incompatible
comparison contexts and invalid numerical values.

## Ownership and immutability

Domain records should preserve stable analytical
meaning after construction.

Objects representing published evaluation results,
reference timetables and effective configurations
must not change silently through shared mutable
state.

Collections require particular attention.

A read-only collection interface does not by
itself establish ownership or deep immutability.

The implementation shall prevent external mutation
of collections when that mutation would violate
an established domain invariant.

Defensive copying, immutable collections and
controlled ownership are candidate techniques.

The selected approach shall balance correctness,
memory requirements and measured performance.

Internal routing workspaces may remain mutable when
their lifetime and ownership are controlled.

## C# representation considerations

Strongly typed identifiers may be represented by
validated immutable records or value types.

The equality semantics of persistent entities
must remain distinct from the value equality of
quantities and identifiers.

Records do not automatically guarantee deep
immutability or valid construction.

Exposed initialisation properties and copying
operations must not provide a path around domain
invariants.

Value types require explicit consideration of
default initialisation.

A default struct can exist without executing a
parameterised validating constructor.

A value type shall therefore be selected only when
its default state is valid or when invalid default
states are reliably detected at the relevant
construction and usage boundaries.

Nullable values shall represent absence only where
absence has a documented domain meaning.

The software shall not rely on null alone when
several scientifically distinct absence states
must be represented.

Interfaces and abstract base classes shall be
introduced only where they address actual
substitution or shared behaviour requirements.

## Validation boundaries

Local invariants should be enforced where a domain
value or entity is constructed or transformed.

Examples include non-empty identifiers, non-negative
durations and internally consistent accessibility
result states.

Cross-record invariants require the relevant
collection or experiment context.

Examples include trip-to-stop referential integrity,
compatible demographic counts, chronological
consistency across trips and common-support validity.

Source completeness and institutional semantic
interpretation require acquisition-boundary and
source-investigation evidence.

Scientific validity additionally requires independent
verification of algorithms and analytical assumptions.

No single constructor can establish all these levels
of validity.

## Conceptual relationships

The principal conceptual relationships are:

```mermaid
classDiagram
    class ResidentialOrigin {
        OriginId
        SpatialLocation
        PopulationInformation
    }
    class Destination {
        DestinationId
        SpatialLocation
        Eligibility
    }
    class Stop {
        StopId
        SpatialLocation
    }
    class ScheduledTrip {
        TripInstanceId
        ServiceDate
    }
    class StopOccurrence {
        Sequence
        Arrival
        Departure
    }
    class AccessibilityQuery {
        OriginId
        DepartureTime
        EvaluationContext
    }
    class AccessibilityResult {
        Status
        TravelDuration
        EvaluationIdentity
    }
    class TimetableIntervention {
        ScenarioId
        TripDisplacements
    }
    class ObjectiveVector {
        UnreachableShare
        EfficiencyCost
        EquityCost
    }
    ScheduledTrip "1" *-- "2..*" StopOccurrence
    StopOccurrence --> Stop
    AccessibilityQuery --> ResidentialOrigin
    AccessibilityQuery --> AccessibilityResult
    AccessibilityResult --> Destination
    TimetableIntervention --> ScheduledTrip
    ObjectiveVector ..> AccessibilityResult
```

The relationships are conceptual rather than an exact
C# inheritance or object-reference specification.

Relationships may be represented through validated
identifiers instead of direct object references.

The destination relationship of an accessibility result
is conditional on the outcome and the available
information.

## Outstanding domain decisions

The following decisions remain subject to investigation:

- Canonical source identifier namespace rules.
- Spatial coordinate and geometry representations.
- Chronological storage and temporal precision.
- Population count and weight representation.
- Exact domain construction and ownership APIs.
- Representation of unresolved source information.
- Evaluation context identity construction.
- Journey diagnostic storage.
- Numerical aggregation and comparison policy.

The source investigation may reveal information
requiring refinement of the conceptual model.

Such changes must preserve the established distinctions
between scientific quantities, model assumptions and
unavailable information.

## Domain model acceptance

The domain model establishes the initial concepts,
identity relationships and invariants needed to
implement the software requirements.

It provides a basis for detailed data contracts,
architecture decisions and reference-case tests.

This document does not establish that the described
types have been implemented.

Final type selection and implementation shall be
verified against the data sources, functional
requirements and mathematical semantics.
