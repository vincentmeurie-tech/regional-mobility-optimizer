# Problem Definition

## Research question

The general research question concerns maintaining equitable access
to essential services in ageing and shrinking Japanese rural
communities under transport resource constraints.

The initial proof of concept addresses a more restricted question:

To what extent can a limited reallocation of scheduled public
transport services improve access to healthcare facilities in a
rural Japanese territory, and what trade-offs emerge between
population-weighted accessibility and territorial equity?

The study does not seek to estimate the full economic or social
consequences of a transport policy.

Its purpose is to isolate a measurable part of that considerably
larger problem.

## Analytical purpose

The system will evaluate the accessibility provided by a reference
transport configuration and compare it with a restricted set of
hypothetical interventions.

The principal outcome concerns the time required to reach eligible
destinations under explicitly defined spatial, temporal and
transport assumptions.

Population coverage and the distribution of access times will be
examined alongside aggregate accessibility indicators.

A transport intervention may look entirely satisfactory when viewed
through an average and rather less satisfactory when viewed from
the end of an isolated road. Both perspectives belong to the
analytical problem.

The analytical objectives are informed by the initial
[literature review](literature-review.md).

## Study territory and network extent

Following the Phase 2 source investigation, the municipality of
Matsumoto has been selected as the initial development and
experimental territory.

The selection considered demographic characteristics, transport
data availability, destination information and analytical
feasibility. It does not establish an empirical accessibility
ranking between candidate territories.

The administrative study boundary will not necessarily define
the boundary of the routing network.

A resident may reach a relevant healthcare facility outside their
municipality, and a bus does not ordinarily turn around merely
because it has encountered an administrative boundary.

Excluding such connections without justification could create
artificial accessibility deficits near the study boundary.

The final routing network extent remains subject to source coverage,
network construction and validation.

## Residential origins and population

The proposed analysis will represent the residential population
through geographical units with documented population counts.

Each populated unit will be associated with one or more
representative routing origins.

A representative geographical point does not establish the
actual residential location of every inhabitant. It is an
analytical approximation, not an address.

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

Turning 65 is a demographic event. It does not instantaneously
transform every resident into an identical transport user.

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

The distance between a resident and a hospital is a geographical
quantity. Whether that hospital can provide the required treatment
is a different question altogether.

## Transport modes

The initial analytical network will represent walking and
scheduled public transport, restricted to scheduled bus services
for the initial Matsumoto investigation.

Walking-only journeys will be admissible where an eligible
destination can be reached without boarding a vehicle.

Walking speed, distance limits, transfers and other routing
constraints must be stated explicitly.

Private vehicles, demand-responsive transport, specialised
patient transport, railway journeys, taxi services and emergency
medical transport are outside the initial model scope.

These exclusions restrict the interpretation of the results
to the transport modes actually represented by the model.

A journey absent from our model is not necessarily absent from
the transport system. Our inability to represent a service does
not cause that service to disappear.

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

The final sampling resolution, experimental service date, waiting
assumptions and journey horizon remain subject to mathematical
formalisation and source investigation.

The dates used to validate the GTFS ingestion implementation do
not, by themselves, determine the dates of the accessibility
experiment.

## Candidate primary accessibility measure

Let i denote a residential origin, j an eligible healthcare
destination, tau a departure time and x a transport configuration.

The proposed primary accessibility quantity is the shortest
admissible elapsed time between the origin and an eligible
destination.

Destination selection will be based on calculated access time
rather than geographical distance alone.

The measure will include the relevant walking, waiting,
in-vehicle and transfer components represented by the network.

The primary measure describes scheduled outward accessibility.

Its mathematical definition and admissibility conditions are
governed by the
[mathematical framework](mathematical-framework.md).

The relevant question is not simply which facility is closest
on a map, but which eligible facility can be reached in the
least admissible elapsed time.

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

A transport system may allow a resident to reach a hospital
in the morning and leave that resident with no reasonable means
of getting home after the intended activity. Reporting only the
outward travel time would present a rather incomplete account
of the service provided.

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

There is an important difference between establishing that
something does not exist and establishing that we do not know
whether it exists.

The population associated with each outcome must remain
identifiable when indicators are aggregated.

The mathematical treatment of these outcomes must be respected
when implementing the optimisation objectives.

## Baseline and comparison

The baseline will represent a documented scheduled transport
configuration for a defined reference period.

The validation of the baseline will require source checks,
network continuity tests and verification of timetable
interpretation.

Intervention scenarios will be compared with the same baseline
while initially holding the population distribution, destination
inventory, walking network and analytical parameters constant.

If several components of the experiment are changed simultaneously,
the resulting difference becomes considerably more difficult
to attribute to the timetable intervention itself.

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

The final constraint set and decision variables must be made
explicit before experimental comparisons are accepted.

A scenario will not be described as resource-neutral solely
because its scheduled trip count remains unchanged.

Two services may require different durations, different vehicles
or different operating arrangements. Counting them is not the
same as establishing the resources necessary to operate them.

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

A hypothetical resource constraint does not become a municipal
budget merely because both can be expressed numerically.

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

Improving an accessibility indicator is not necessarily equivalent
to improving the circumstances of every resident. That distinction
is part of the problem we intend to investigate, rather than a
minor qualification to be added once the calculations are complete.

## Scientific and engineering decisions

The pilot municipality has been selected. The source investigation,
mathematical framework and study design establish the current
basis of the analytical model.

The remaining experimental and implementation decisions include:

- Routing network extent.
- Population source qualification, spatial resolution and
  representative origins.
- Healthcare facility eligibility rules.
- Transport source coverage and experimental service date.
- Walking assumptions and transfer admissibility.
- Departure-time sampling and journey horizon.
- Implementation of inaccessible and insufficiently documented
  outcome states.
- Return journey diagnostic and hypothetical activity duration.
- Implementation and interpretation of efficiency and equity
  indicators.
- Intervention variables and operational constraints.
- Resource proxy and its limitations.
- Sensitivity analysis and independent validation procedures.

The normative definitions already adopted in the mathematical
framework and architecture must not be silently redefined
during software implementation.

Remaining uncertainties must be resolved through explicit
formalisation, data qualification or sensitivity analysis.

An unresolved scientific question is not a programming default.
