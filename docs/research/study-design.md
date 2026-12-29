# Study and Intervention Design

## Purpose

The study design translates the
[problem definition](problem-definition.md)
into an initial analytical experiment.

The proof of concept will compare accessibility outcomes under
a documented reference transport configuration and a restricted
set of hypothetical timetable interventions.

The design distinguishes decisions that can be established
before source investigation from parameters that require
empirical evidence.

## Study area selection

The pilot territory was selected through a documented comparison
of candidate areas during Phase 2.

Matsumoto, Nagano Prefecture, is the selected development and
experimental territory. The rationale is documented in the
[source investigation](source-investigation.md).

The selection criteria remain applicable to the interpretation
of that decision and to subsequent transferability experiments.

The selection must consider the relevance of the demographic
context, the availability of legally reusable scheduled
transport data, the completeness of destination information
and the feasibility of constructing a routing network.

A territory must not be selected solely because its results
are expected to demonstrate substantial accessibility gains.

Selecting the place where an intervention is expected to look
most successful and subsequently presenting that success as
evidence of the intervention's general usefulness would be
a rather circular form of investigation.

Candidate territories that cannot be studied reliably must
be excluded with an explanation.

## Spatial domains

Three spatial domains will be distinguished:

- The residential study territory whose population contributes
  to the accessibility indicators.
- The transport network extent required to represent admissible
  journeys from residential origins.
- The destination inventory containing eligible essential
  service facilities.

These domains need not share the same administrative boundary.

The network and destination extent must be sufficient to avoid
excluding relevant cross-boundary journeys.

The adequacy of the selected extent will be examined through
boundary sensitivity analysis where feasible.

## Residential representation

The preferred initial population representation is a regular
geographical mesh.

A resolution of approximately one kilometre or 500 metres
will be investigated, subject to the availability and quality
of the population data.

These resolutions constitute candidate design choices rather
than confirmed source properties.

Representative routing origins will be derived from the
available geographical and demographic information.

A geographical centroid does not establish the distribution
of residents within a mesh.

A representative point has considerable computational
advantages. It has not, however, persuaded the inhabitants
of the corresponding area to reside at that particular point.

Depopulated areas, missing population values and populated
areas with missing coordinates must remain distinguishable.

Population allocation across administrative boundaries must
follow a documented method. Uniform population density within
a partially intersecting mesh must not be assumed without
justification.

Population conservation and the sensitivity of results to
spatial aggregation will be examined.

## Population groups

The initial analysis will consider the total residential
population and, where supported by the source data, the
population aged 65 and over.

The older population is a subgroup of the total population.
The two counts must not be added as independent populations.

No additional vulnerability coefficient will be assigned
solely on the basis of age in the initial comparison.

Age-specific accessibility indicators calculated using
common travel assumptions describe differences in the spatial
distribution of age groups.

They do not establish age-specific mobility capabilities.

Alternative walking assumptions may be examined through
sensitivity analysis, provided they are explicitly documented
and not interpreted as observed individual behaviour.

## Destination inventory

The initial destination inventory will concern healthcare.

A sufficiently comparable category of eligible hospitals is
preferred for the proof of concept.

The final classification must follow verified source definitions
and the documented analytical purpose.

Facility identifiers, coordinates, service classifications
and reference dates must be validated where available.

Duplicate facilities and multiple entrances must not be
counted as separate independent service opportunities without
an explicit reason.

## Reference transport configuration

The baseline will contain the documented scheduled services
that can be represented reliably within the study scope.

Walking and scheduled bus services are the preferred initial
analytical modes.

The original design allows scheduled rail to be considered
as an unchanged background network where its omission would
materially distort the accessibility assessment.

The selected initial Matsumoto scope excludes rail journeys.
Any subsequent inclusion of rail or other additional modes
must be justified by the pilot territory and data coverage.

The current restriction must remain visible when interpreting
accessibility results derived from the bus and walking model.

The baseline represents planned transport services, not
observed operational performance.

## Controlled comparison

The following elements will initially remain constant across
scenario evaluations:

- Population counts and geographical origins.
- Healthcare facility inventory and eligibility rules.
- Walking network and walking assumptions.
- Service date and departure-time sampling.
- Journey horizon and accessibility outcome definitions.
- Indicator definitions and aggregation rules.

The controlled comparison is intended to isolate the effect
of transport configuration changes within the analytical model.

Changing the timetable, the destination inventory and the
walking assumptions together might produce an interesting
difference. It would be considerably more difficult to
determine which of those changes produced it.

The controlled comparison does not establish causal effects
on observed behaviour.

## Preferred intervention family

The initial intervention family will concern limited temporal
changes to selected existing scheduled bus trips.

A candidate intervention shifts the timetable of an existing
trip by a documented time offset while preserving its route,
stop sequence and internal scheduled running times.

The admissible offset range and candidate resolution will be
established after investigation of the reference timetable.

The intervention family will not initially include automatic
creation of new routes or stops, relocation of facilities,
or unrestricted redesign of the transport network.

Changes to service frequency or allocation between routes
may be investigated subsequently if operational constraints
can be represented adequately.

## Intervention consistency

A modified trip must retain a valid ordered sequence of
arrival and departure times.

The intervention must preserve the applicable service calendar
and respect explicitly defined operational time boundaries.

A timetable modification must not be interpreted as compatible
with vehicle or driver schedules merely because the trip
duration remains unchanged.

Where relevant vehicle continuation or allocation information
is available, conflicts must be checked.

Where it is unavailable, operational feasibility must remain
unverified.

The treatment of trips extending beyond midnight must follow
the service-day semantics of the adopted data format.

Connections must be recalculated after a timetable modification
rather than assumed to remain available.

## Resource envelope

Scheduled vehicle time is an initial candidate resource proxy.

For the preferred intervention family, the number of trips
and their individual scheduled durations should remain
unchanged.

This establishes equality for a restricted scheduling proxy,
not equality of economic costs or resource requirements.

The number of scheduled vehicle-hours may remain unchanged
while the proposed arrangement becomes more difficult to
operate. A timetable can be shifted in an arithmetic operation;
the corresponding vehicles and drivers still have to be
available in the appropriate places at the appropriate times.

Vehicle repositioning, waiting time, driver duties and
vehicle availability may affect the operational consequences
of timetable changes.

The model must report which resource constraints have been
verified and which remain unsupported by the available data.

No scenario will be described as budget-neutral without
sufficient financial evidence.

## Baseline preservation

The baseline must remain available as an admissible reference
configuration.

The optimisation procedure must not require an intervention
when no candidate intervention improves the selected objective
under the applicable constraints.

There is no scientific obligation to recommend a timetable
change merely because the software has been developed to
investigate timetable changes.

Potential degradation of accessibility must be reported
separately from aggregate improvements.

Where minimum service protections are considered, the decision
to impose them and their numerical thresholds must be justified
explicitly.

## Candidate scenario evaluation

Each scenario evaluation must identify:

- The reference data and analytical configuration.
- The transport changes introduced.
- Structural validation results.
- Verified resource constraints and remaining uncertainties.
- Accessibility outcomes by origin and departure time.
- Aggregate efficiency and equity indicators.
- Population for which accessibility could not be established.

Scenario identifiers and configuration parameters must remain
traceable to the reported analytical results.

## Sensitivity requirements

The study should investigate the sensitivity of its conclusions
to selected assumptions concerning spatial representation,
walking limitations, departure-time sampling and the journey
search horizon.

The exact parameter ranges must be established through
source investigation and scientific review.

An intervention whose apparent advantage disappears under
small changes to plausible assumptions must be identified
as sensitive to those assumptions.

Sensitivity analysis will not be treated as empirical
validation of the underlying parameters.

## Design acceptance

The study design can be accepted as a basis for mathematical
formalisation when the residential population, destination
category, reference transport configuration and intervention
family are conceptually distinguishable.

The subsequent source investigation must establish whether
these concepts can be represented with usable real-world data.

Numerical parameters not yet justified by the available
evidence remain explicitly provisional.

The implementation must not silently resolve these uncertainties
by introducing undocumented default values.
