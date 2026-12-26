# Problem Definition

## Research question

The general research question is concerned with maintaining
equitable access to essential services in ageing and shrinking
Japanese rural communities under transport resource constraints.

The initial proof of concept addresses a more restricted question:

To what extent can a limited reallocation of scheduled public
transport services improve access to healthcare facilities in a
rural Japanese territory, and what trade-offs emerge between
population-weighted accessibility and territorial equity?

The study does not seek to estimate the full economic or social
consequences of a transport policy.

## Analytical purpose

The system will evaluate the accessibility provided by a reference
transport configuration and compare it with a restricted set of
hypothetical interventions.

The principal outcome will concern the time required to reach
eligible destinations under explicitly defined spatial, temporal
and transport assumptions.

Population coverage and the distribution of access times will be
examined alongside aggregate accessibility indicators.

The analytical objectives are informed by the initial
[literature review](literature-review.md).

## Study territory and network extent

The preferred initial study area is a municipality or a limited
functional transport area in rural Japan.

The territory will be selected through a documented comparison
of demographic characteristics, transport data availability,
destination information and analytical feasibility.

The administrative study boundary will not necessarily define
the boundary of the routing network.

Residents may reach relevant healthcare facilities outside their
municipality, and routes may cross administrative boundaries.

Excluding such connections without justification could create
artificial accessibility deficits near the study boundary.

The final network extent will therefore be established after
the source investigation.

## Residential origins and population

The proposed analysis will represent the residential population
through geographical units with documented population counts.

Each populated unit will be associated with one or more
representative routing origins.

A representative geographical point does not establish the
actual residential location of every inhabitant.

The spatial resolution, population reference date and method
used to associate population with network origins remain subject
to data availability and sensitivity analysis.

Unpopulated geographical units will not contribute to
population-weighted accessibility indicators.

Population totals must be reconciled with the selected study
boundary, and overlapping demographic groups must not be added
together as though they were mutually exclusive.

The analysis will examine the population aged 65 and over
separately where reliable demographic data permit.

Age will not be treated as a direct observation of disability,
car availability, healthcare demand or individual transport need.

## Essential-service destinations

Healthcare is the preferred initial service category.

The candidate destination set consists of hospitals providing
a sufficiently comparable and documented service category.

Eligibility rules must be established before the accessibility
calculations are performed.

Specialised institutions, clinics and general hospitals must
not be treated as interchangeable without justification.

The destination inventory will include facilities outside the
study boundary where their inclusion is necessary to represent
the accessibility available to residents.

Geographical access to a facility does not establish that the
required treatment is available, appropriate or obtainable.

## Transport modes

The initial analytical network will represent walking and
scheduled public transport.

Walking-only journeys will be admissible where an eligible
destination can be reached without boarding a vehicle.

Walking speed, distance limits, transfers and other routing
constraints must be stated explicitly.

Private vehicles, demand-responsive transport, specialised
patient transport and emergency medical transport are outside
the preferred initial scope.

These exclusions restrict the interpretation of the results
to the transport modes actually represented by the model.

## Temporal reference

Accessibility depends on the date and time at which a journey
may begin.

The analysis will use a documented service date and a defined
set of departure times.

Departure-time sampling will describe the transport opportunities
available during the selected period rather than observed
passenger departure behaviour.

The baseline and intervention scenarios must be evaluated using
the same temporal reference.

The final sampling resolution, service date, waiting assumptions
and journey horizon will be established during mathematical
formalisation and source investigation.

## Candidate primary accessibility measure

Let i denote a residential origin, j an eligible healthcare
destination, tau a departure time and x a transport configuration.

The proposed primary accessibility quantity is the shortest
admissible elapsed time between the origin and an eligible
destination.

Destination selection will be based on the calculated access
time rather than geographical distance alone.

The measure will include the relevant walking, waiting,
in-vehicle and transfer components represented by the network.

The primary measure describes scheduled outward accessibility.

Its mathematical definition and admissibility conditions will
be established in the mathematical framework before
implementation.

## Return journey feasibility

An outward journey does not establish that the resident can
undertake the intended activity and return home within a
reasonable period.

Where the timetable data permit, the analysis should include a
separate return journey diagnostic.

This diagnostic will use an explicit hypothetical activity
duration and return time horizon.

The duration of an activity is a scenario assumption, not an
observation of consultation duration.

Facility opening hours may be incorporated if sufficiently
reliable and compatible information is available.

The diagnostic will not establish whether a medical appointment
can actually be obtained.

## Accessibility outcome states

The analytical model must distinguish the following situations:

- An admissible journey has been identified.
- No admissible journey has been identified within the defined
  search horizon and the usable network model.
- The available information is insufficient to evaluate the
  journey reliably.
- The origin, destination or requested transport mode falls
  outside the study scope.

A journey that cannot be identified within the model must not
automatically be interpreted as impossible in reality.

In particular, missing transport data must not be interpreted
as evidence that a transport service does not exist.

The population associated with each outcome must remain
identifiable when indicators are aggregated.

The mathematical treatment of these outcomes will be established
before the optimisation objectives are implemented.

## Baseline and comparison

The baseline will represent a documented scheduled transport
configuration for a defined reference period.

The validation of the baseline will require source checks,
network continuity tests and verification of timetable
interpretation.

Intervention scenarios will be compared with the same baseline
while initially holding the population distribution, destination
inventory, walking network and analytical parameters constant.

Differences between scenario outputs describe estimated effects
within the model. They do not establish causal changes in
observed travel behaviour or healthcare outcomes.

## Candidate interventions

The preferred intervention scope concerns limited changes to
the timing or allocation of existing scheduled services.

The intervention model must distinguish a hypothetical
mathematical configuration from a demonstrably operable timetable.

Candidate constraints include service duration, vehicle
availability, trip continuity and the preservation of required
baseline services.

The final constraint set and decision variables will be
established in the subsequent design stages.

A scenario will not be described as resource-neutral solely
because its scheduled trip count remains unchanged.

## Resource constraints

The initial optimisation will compare interventions under an
explicitly defined resource envelope.

Scheduled vehicle time is a candidate operational proxy.

This proxy does not by itself account for repositioning,
driver schedules, vehicle availability or financial costs.

Observed economic costs and hypothetical resource proxies
must remain distinct throughout the analysis.

The project will not claim compliance with an actual municipal
budget unless sufficient financial information is available
and has been validated.

## Interpretation and boundaries

The initial proof of concept will assess potential accessibility
under documented transport configurations and model assumptions.

It will not estimate actual healthcare attendance, passenger
demand, changes in population, medical outcomes or the full
economic welfare effects of transport interventions.

The comparison of optimisation objectives should reveal
trade-offs rather than conceal them through an arbitrary
aggregation of incompatible criteria.

Recommendations must remain conditional on the assumptions,
constraints and limitations of the analytical model.

## Open scientific and engineering decisions

The following decisions must be resolved through subsequent
formalisation or data investigation:

- Pilot territory and routing network extent.
- Population source, spatial resolution and representative origins.
- Healthcare facility eligibility rules.
- Transport source coverage and reference service date.
- Walking assumptions and transfer admissibility.
- Departure-time sampling and journey horizon.
- Treatment of inaccessible and insufficiently documented origins.
- Return journey diagnostic and hypothetical activity duration.
- Definition of efficiency and equity indicators.
- Intervention variables and operational constraints.
- Resource proxy and its limitations.
- Sensitivity analysis and independent validation procedures.

These unresolved decisions are explicit limitations of the
current problem definition and must not be fixed arbitrarily
during software implementation.
