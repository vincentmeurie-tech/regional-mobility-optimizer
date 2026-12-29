# Validation Strategy

## Purpose

Regional Mobility Optimizer combines scheduled transport
routing, population-weighted accessibility measurement and
multi-objective timetable comparison.

Successful software execution does not establish that the calculated quantities are mathematically correct or that the underlying model adequately represents the territory. Computers are quite capable of producing precise answers to poorly specified questions.

This strategy establishes verification procedures for the
[software requirements](requirements.md) and the analytical
definitions in the
[mathematical framework](research/mathematical-framework.md).

It defines planned verification evidence. No analytical
test described here is considered implemented or passed
solely because it appears in this document.

## Verification and validation boundaries

Software verification examines whether the implementation
satisfies its specified behaviour.

Numerical verification examines whether the calculated
results agree with independently established mathematical
solutions.

Source qualification examines whether external information
is sufficiently complete, compatible and interpretable for
the intended analytical use.

Scientific validation examines whether the assumptions and
representations are suitable for the research question,
within explicitly documented limitations.

These activities provide different forms of evidence.

Correct computation within an incomplete transport model does not establish accessibility in the real territory. An impeccable calculation on an incomplete network can still give a thoroughly misleading account of the territory.

Likewise, reliable institutional source records do not
establish the correctness of a routing implementation.

## Existing verification baseline

The original verification baseline consisted of the initial command-line application and automated verification of its supported help and argument-validation behaviour.

The established continuous integration workflow restores,
builds and tests the solution in Windows and Linux
environments.

The initial verification baseline contains seven unit-test
cases and seven command-line functional cases.

Those original checks concerned the application bootstrap, not transport routing, accessibility aggregation or timetable optimisation.

Existing checks shall remain operational as analytical functionality is introduced.

The Phase 3.1.B local consolidation subsequently verified 190 C# tests, 13 Python tests and seven CLI functional tests. Independent GTFS ingestion comparisons reproduced four feed-date cases, covering 1,217 dated trip instances and 30,017 dated stop occurrences, without detected divergence. See the [GTFS ingestion validation report](research/gtfs-ingestion-validation.md). These results establish evidence for the tested ingestion behaviour, not empirical accessibility, routing correctness or operational feasibility.

## Verification levels

### Domain unit tests

Domain tests shall verify construction requirements,
identity semantics, conditional fields and the preservation
of established invariants.

Invalid values must be rejected at the appropriate
construction or validation boundary.

Relevant cases include invalid identifiers, negative
durations, invalid population counts, inconsistent
accessibility states and incompatible objective values.

Default value-type construction, nullable values and
mutable collection ownership shall be examined where
these language mechanisms affect domain validity.

### Analytical unit tests

Analytical components shall be exercised using small
synthetic inputs with independently established results.

Routing, aggregation, timetable transformation, constraint
evaluation and dominance comparison should be verified
separately before complete experiment execution.

Tests shall cover both ordinary behaviour and relevant
boundary conditions.

### Integration tests

Integration tests shall verify the relationships between
source acquisition, domain validation, transport
representation, analytical execution and result production.

Synthetic fixtures shall exercise the complete path from
documented input representations to identifiable output
records.

A correctly parsed record shall not be assumed to satisfy
all collection-level or scientific requirements.

Integration tests shall therefore include invalid references,
duplicate identities, incomplete collections and incompatible
configuration information.

### Functional and end-to-end tests

Functional tests shall verify the externally observable
behaviour of the command-line application.

As analytical commands are introduced, these tests shall
examine successful execution, invalid configuration,
unsupported input, failed analysis and output completeness.

A small end-to-end reference experiment shall verify the
combined behaviour of candidate generation, routing,
aggregation and Pareto classification.

### Independent numerical verification

Selected analytical results shall be checked against
reference solutions established independently of the
principal implementation.

Hand-calculated examples are appropriate for small,
transparent reference cases.

A separate Python reference implementation may be used
where the number of calculations makes manual verification
impractical.

The reference procedure shall not merely invoke the same
C# implementation or reproduce its internal structure.

Where feasible, it should use a deliberately simpler or
different solution method.

An explicit finite event representation and a small-scale
path enumeration procedure are candidate routing references.

Expected results and reference inputs shall remain
inspectable and reproducible.

## Synthetic reference cases

The following cases establish initial verification targets.

Their numerical assumptions are synthetic test parameters.
They do not constitute recommended values for the empirical
Japanese study.

### RC-001: Static shortest path

Consider a directed weighted graph with the following
edges, expressed in minutes.

| From | To | Duration |
| --- | --- | ---: |
| O | A | 10 |
| O | B | 3 |
| B | A | 2 |
| A | H | 4 |
| B | H | 12 |

The expected shortest path from O to H is O, B, A, H.

Its total duration is 9 minutes.

The shortest distances from O to A and B are respectively
5 and 3 minutes.

The case also exercises the discovery of a better path to
a vertex that already has a tentative distance.

If a priority queue permits duplicate tentative entries,
obsolete entries must not corrupt the final result.

This graph verifies elementary shortest-path behaviour.
It does not establish correctness for scheduled transit.

### RC-002: Scheduled transfers

Consider a requested residential departure at 08:00 and
an initial walking duration of seven minutes to stop A.

The synthetic timetable contains the following trips.

| Trip | Boarding stop | Departure | Alighting stop | Arrival |
| --- | --- | --- | --- | --- |
| 1 | A | 08:10 | B | 08:25 |
| 2 | A | 08:20 | B | 08:30 |
| 3 | B | 08:27 | H | 08:42 |
| 4 | B | 08:35 | H | 08:50 |
| 5 | A | 08:15 | H | 08:55 |

Final walking from stop H to the eligible destination
requires five minutes.

With a minimum transfer duration of three minutes,
Trip 1 cannot connect to Trip 3.

Trips 1 and 2 can each connect to Trip 4.

The earliest destination arrival is 08:55, corresponding
to an elapsed duration of 55 minutes.

The direct Trip 5 provides an arrival at 09:00.

Reducing the minimum transfer duration to two minutes
makes the connection from Trip 1 to Trip 3 admissible.

The earliest destination arrival then becomes 08:47,
corresponding to an elapsed duration of 47 minutes.

The verification must accept either optimal path where
several admissible paths share the same earliest arrival.

A transfer must not be accepted solely because the
connecting trip departs after the first trip arrives.

### RC-003: Departure and arrival ordering

A traveller reaches a stop at 08:00.

One service departs at 08:05 and arrives at 08:45.

Another departs at 08:10 and arrives at 08:30.

Both services reach the same eligible destination stop
and have identical egress assumptions.

The later departure provides the earliest arrival.

This case prevents a routing implementation from treating
the first available departure as necessarily optimal.

### RC-004: Chronological boundaries

A journey begins at 23:50 on a reference calendar date
and ends at 00:20 on the following calendar date.

Its elapsed duration is 30 minutes.

The corresponding scheduled representation shall preserve
the adopted service-day semantics.

The precise source-to-domain time conversion will require
separate fixtures once the source formats are established.

For a synthetic transfer requiring three minutes,
departures two minutes after arrival must be rejected.

Departures exactly three minutes after arrival must be
accepted when all other conditions hold.

### RC-005: Accessibility outcome classification

For a strictly positive journey horizon H, verify:

- Reachable with zero elapsed duration.
- Reachable with elapsed duration exactly H.
- Rejection of a negative reachable duration.
- Rejection of a reachable duration greater than H.
- Rejection of a reachable result without a duration.
- UnreachableWithinHorizon without a determined duration.
- InsufficientData without a fabricated duration.
- OutsideScope outside the in-scope denominator.

Additional cases shall verify that invalid source records
and interrupted execution do not automatically become
completed unreachable observations.

The assignment of a bounded analytical cost to an
unreachable result must not alter that result.

### RC-006: Conditional mean and coverage

Consider two equally populated residential origins,
each representing 100 residents.

The journey horizon is 120 minutes and there is one
departure-time sample.

The reference travel durations are 20 and 80 minutes.

The reference conditional mean and mean bounded
accessibility cost are both 50 minutes.

The reference reachable share is one.

In a candidate configuration, the first origin remains
reachable in 20 minutes and the second becomes unreachable
within the horizon.

The candidate conditional mean is 20 minutes.

Its reachable share is 0.5.

Its mean bounded accessibility cost is 70 minutes.

The decrease in the conditional mean must not be
interpreted as an improvement in overall accessibility.

### RC-007: Coverage under insufficient information

Consider three origins representing respectively
60, 30 and 10 residents.

At one sampled departure time, the first origin is
reachable in 20 minutes, the second is unreachable
within the horizon and the third has insufficient data.

The expected outcome shares are:

- Reachable: 0.6.
- Unreachable: 0.3.
- Insufficient data: 0.1.

At a threshold of 30 minutes, confirmed coverage is 0.6.

The conservative identification bounds are 0.6 and 0.7.

These bounds are not statistical confidence intervals.

The third origin must not be treated as confirmed
unreachable merely because its accessibility is unresolved.

### RC-008: Weighted temporal aggregation

Consider two origins representing 80 and 20 residents.

Two departure-time samples have weights 0.25 and 0.75.

All observations are reachable and the journey horizon
is at least 60 minutes.

| Origin | Sample 1 | Sample 2 |
| --- | ---: | ---: |
| A | 20 | 40 |
| B | 60 | 20 |

The origin-level temporal means are:

- Origin A: 35 minutes.
- Origin B: 30 minutes.

The population-weighted efficiency objective is 34 minutes.

The territorial equity objective is 35 minutes.

The unreachable share is zero.

This case verifies that population and temporal weights
are applied at their correct analytical levels.

### RC-009: Fixed common support

Consider three origins representing 50, 30 and
20 residents, evaluated at one departure time.

The first origin is reachable in the reference scenario.

The second is determined unreachable within the horizon.

The third has insufficient information.

Under the specified baseline support rule, the first
and second origins form the common support.

Its population denominator is 80.

The second origin shall not be excluded because it
has an unfavourable accessibility outcome.

If a candidate introduces insufficient information for
the first origin, it shall not redefine the comparison
denominator to 30.

The candidate cannot participate in direct objective
comparison until its relevant outcome is resolved.

Full-population reporting must retain the origin excluded
from the common support.

### RC-010: Gross coverage transitions

Consider two equally populated origins and a single
departure-time sample.

The first origin is reachable in the reference scenario
and unreachable in the candidate.

The second exhibits the opposite transition.

Both scenarios have a reachable share of 0.5.

The gross coverage gain and gross coverage loss are
each equal to 0.5.

The net coverage change is zero.

An unchanged aggregate coverage rate therefore does
not establish preservation of previously reachable
observations.

### RC-011: Candidate enumeration

Consider 20 independently modifiable trip instances.

Each trip has five distinct displacement options,
including zero.

Without an intervention extent constraint, the raw
configuration count is 95,367,431,640,625.

With at most one modified trip, the expected
configuration count is 81.

With at most two modified trips, the expected count
is 3,121.

The constrained enumeration shall produce exactly
these counts before applying any additional feasibility
constraints.

The unchanged reference configuration shall occur once.

Duplicate effective displacement vectors shall not
be counted as distinct interventions.

The unrestricted space is a cardinality verification
case, not an instruction to materialise every candidate.

### RC-012: Timetable transformation

Consider a scheduled trip with the following events.

| Stop | Arrival | Departure |
| --- | --- | --- |
| A | 08:00 | 08:00 |
| B | 08:15 | 08:17 |
| C | 08:30 | 08:30 |

Apply a uniform positive displacement of five minutes.

The expected effective departure from A is 08:05.

The effective arrival and departure at B are respectively
08:20 and 08:22.

The effective arrival at C is 08:35.

The initial and modified trip durations are both
30 minutes.

Scheduled running durations and the two-minute
intermediate dwell remain unchanged.

The reference trip record must remain unchanged.

A separate negative-displacement case shall verify that
the same preservation properties hold.

The transformation alone shall not establish vehicle
or driver feasibility.

### RC-013: Operational feasibility distinction

Consider two trips assigned to the same vehicle.

The first ends at 09:00 and the second initially
begins at 09:15.

The required turnaround duration is ten minutes.

Advancing the second trip by ten minutes produces
a departure at 09:05.

The effective schedule violates the specified sequencing
condition, even though its internal trip duration
remains unchanged.

If vehicle assignment information is unavailable,
the same structural intervention must not be described
as operationally verified.

Confirmed constraint violation and unavailable
operational evidence shall remain distinct.

### RC-014: Pareto dominance

Consider the following synthetic objective vectors
within a common comparison context.

Coverage is displayed for readability. The optimisation
objective is the corresponding unreachable share, which
is to be minimised.

| Scenario | Coverage | Efficiency cost | Equity cost |
| --- | ---: | ---: | ---: |
| Reference | 90% | 48 | 110 |
| A | 90% | 38 | 95 |
| B | 90% | 42 | 80 |
| C | 95% | 40 | 85 |
| D | 85% | 35 | 90 |
| E | 90% | 45 | 100 |

The cost quantities are expressed in minutes.

The expected non-dominated subset is A, B, C and D.

Scenarios A, B, C and E dominate the reference.

Scenario D does not dominate the reference because
its coverage is lower.

Scenario E is dominated by Scenario A.

Neither Scenario B nor Scenario C dominates the other.

Imposing a minimum coverage constraint of 90 percent
excludes Scenario D.

The resulting non-dominated subset is A, B and C.

Distinct scenarios with identical valid objective
vectors shall remain identifiable.

These vectors form a comparison-level fixture. They do
not represent measured or simulated Japanese timetables.

### RC-015: Incompatible and incomplete evaluations

Dominance comparison shall reject incompatible
evaluation contexts.

A candidate with an incomplete common-support evaluation
shall not receive a valid objective vector.

Non-finite objective values and values outside the
specified domain bounds shall be rejected.

A partial search shall report non-dominance relative
to the successfully evaluated candidate subset.

Unresolved evaluations shall not be silently treated
as proven infeasible configurations.

The reference scenario shall remain identifiable
whether or not it belongs to the non-dominated subset.

## Additional routing verification

The selected routing implementation will require further
reference cases covering:

- Walking-only journeys.
- Multiple eligible destinations.
- Disconnected pedestrian or scheduled networks.
- Repeated visits to the same physical stop.
- Boarding and alighting restrictions.
- Same-vehicle continuation without a new boarding.
- Zero-duration movements and equal-time events.
- Journeys ending exactly at the search horizon.
- Direction-specific pedestrian connectivity.
- Transfers affected by timetable displacement.

The fixture definitions must follow the final adopted
representation and journey admissibility rules.

Diagnostic path witnesses should be retained for selected
cases so that the reported duration can be verified from
the underlying sequence of movements.

## Metamorphic verification

Some analytical properties can be tested without
establishing a complete independent solution for every
generated input.

Under unchanged journey assumptions, adding an admissible
movement without removing or restricting any existing
journey cannot worsen an earliest arrival result.

A uniform translation of all relevant event times,
departure requests and absolute temporal constraints
shall preserve elapsed-duration results when the
applicable service and calendar semantics are unchanged.

A zero-displacement intervention shall reproduce the
reference timetable and analytical results.

Reordering input records shall not change analytical
results where their order has no declared meaning.

Strict Pareto dominance must be irreflexive, asymmetric
and transitive under the adopted exact comparison
semantics.

These properties shall be applied only when their
mathematical preconditions are satisfied.

In particular, a timetable displacement may remove
connections while creating others. It is not equivalent
to adding admissible movements to an unchanged network.

## Numerical verification policy

Synthetic reference cases should use exactly representable
values where practical.

Chronological boundary conditions shall be verified at
the adopted internal time precision.

A numerical acceptance tolerance may be necessary for
weighted aggregation involving finite-precision arithmetic.

The relevant representation, tolerance and rationale
must be documented before numerical tests use them.

A tolerance used to verify an approximate calculation
does not automatically define a valid Pareto comparison
relation.

Introducing approximate equality into component-wise
dominance may alter its mathematical properties.

The objective comparison policy shall therefore be
verified separately.

Presentation rounding shall not determine whether an
analytical calculation or dominance test passes.

## Source qualification

Empirical input qualification shall establish the relevant
source producer, version, licence, reference period,
format, units and interpretation.

Source investigations shall examine:

- Expected and observed geographical coverage.
- Expected and observed service-period coverage.
- Identifier uniqueness and referential integrity.
- Missing, suppressed and invalid values.
- Population conservation and allocation.
- Timetable chronology and source-specific defaults.
- Coordinate compatibility and spatial associations.
- Transformation provenance and content integrity.

A syntactically valid collection may remain incomplete.

A matching content hash establishes content identity,
not the scientific suitability of the source.

Source-specific acceptance thresholds shall be justified
after inspection of the available institutional data.

No arbitrary universal missing-value threshold is
established at this stage.

## Independent aggregate reconstruction

Reported accessibility indicators and objective vectors
shall be independently reconstructible from the effective
configuration, evaluation records and associated weights.

The reconstruction procedure shall verify denominators,
outcome classification, bounded cost assignments,
coverage transitions and objective calculations.

Where practical, an independent reference script shall
read the recorded analytical outputs rather than call
the production aggregation component.

Reconstruction shall also verify that reported
non-dominated scenarios correspond to the retained
objective vectors and comparison context.

Agreement with the reported outputs does not establish
the empirical validity of the underlying transport model.

## Reproducibility and sensitivity verification

Repeated experiments using equivalent inputs shall
produce equivalent analytical results under the
documented numerical policy.

Software revisions, source snapshots, effective parameters
and comparison contexts shall remain identifiable.

Sensitivity experiments shall verify that a documented
parameter change does not silently alter unrelated
analytical assumptions.

Relevant assumptions include walking speed, transfer
duration, temporal sampling, spatial representation,
journey horizon and candidate intervention constraints.

Sensitivity results shall be interpreted separately
from independent numerical correctness checks.

## Performance verification

Performance shall be measured using Release builds
under documented execution conditions.

Measurements should identify:

- Software revision and runtime configuration.
- Machine and operating-system characteristics.
- Numbers of origins and departure-time samples.
- Transport stops, trips and scheduled events.
- Number of generated and evaluated candidates.
- Elapsed execution time.
- Relevant process memory measures.
- Repeated measurements where appropriate.

Synthetic scaling experiments may help identify
algorithmic or storage limitations.

Representative empirical input sizes must be examined
before meaningful performance acceptance thresholds
are established.

No execution-time or memory-performance guarantee
is established by this strategy.

## Failure and partial-output verification

An analytical failure must remain distinguishable
from a completed scientific outcome.

Tests shall examine invalid configuration, unsupported
source information, interrupted execution and incomplete
result collections.

Candidate failures must not silently become established
operational infeasibility.

Partial outputs shall not be reported as completed
analytical artefacts solely because their files exist.

The eventual persistence mechanism shall support
verification of output completeness and execution status.

## Test organisation

The existing unit-test project shall be retained.

New tests should be organised by analytical
responsibility and verified behaviour.

Additional integration-test or reference-tool boundaries
may be introduced when the relevant functionality
requires them.

Independent reference procedures should remain
separately identifiable from production code.

Test fixtures shall be synthetic or derived from
sources whose use and redistribution conditions have
been established.

Empirical source files with unresolved redistribution
conditions must not be committed as public fixtures.

Test coverage percentages may provide useful engineering
information but cannot replace verification of
scientific invariants and reference solutions.

## Functional requirement traceability

The following table identifies planned verification
evidence for the initial functional requirements.

The listed procedures are not evidence of implementation
or successful execution.

| Requirement | Planned verification evidence |
| --- | --- |
| FR-001 | Configuration loading and effective configuration reconstruction. |
| FR-002 | Rejection of invalid parameter and constraint combinations. |
| FR-003 | Source provenance and content integrity verification. |
| FR-004 | Population, destination and subgroup validation fixtures. |
| FR-005 | Timetable chronology, reference and coverage validation. |
| FR-006 | Directional walking connectivity and duration reference cases. |
| FR-007 | Repeated stop occurrences and scheduled event representation. |
| FR-008 | RC-004 and source-specific chronological conversion fixtures. |
| FR-009 | RC-002, RC-004 and boarding restriction reference cases. |
| FR-010 | RC-001 through RC-004, walking-only and alternative-destination cases. |
| FR-011 | RC-005 and failure classification verification. |
| FR-012 | Expected observation-key completeness and temporal-weight fixtures. |
| FR-013 | RC-006 and RC-007, including coverage bounds. |
| FR-014 | RC-009 and fixed-support identity verification. |
| FR-015 | RC-006, RC-008 and independent objective reconstruction. |
| FR-016 | Origin-level and subgroup aggregation reference fixtures. |
| FR-017 | RC-010 and local deterioration verification. |
| FR-018 | RC-011 and duplicate candidate detection. |
| FR-019 | RC-011 and RC-012, including baseline preservation. |
| FR-020 | RC-013 and unresolved operational evidence cases. |
| FR-021 | Modified-timetable routing and lost-connection reference cases. |
| FR-022 | RC-015 and evaluation-context compatibility checks. |
| FR-023 | RC-014 and dominance property verification. |
| FR-024 | RC-011, RC-014 and RC-015, including partial-search reporting. |
| FR-025 | Output completeness and independent aggregate reconstruction. |
| FR-026 | Controlled sensitivity experiments and limitation reporting. |

## Non-functional requirement traceability

| Requirement | Planned verification evidence |
| --- | --- |
| NFR-001 | Local execution with previously acquired validated inputs. |
| NFR-002 | Repeated experiments with traceable equivalent configurations. |
| NFR-003 | Duration, denominator, arithmetic and comparison boundary cases. |
| NFR-004 | Project dependency inspection and independent component tests. |
| NFR-005 | Documented Release-build resource measurements. |
| NFR-006 | Failure classification and partial-output verification. |
| NFR-007 | Windows and Linux continuous integration results. |
| NFR-008 | Source licence and redistribution review. |

## Continuous integration

The existing continuous integration workflow shall
remain the initial automated verification boundary.

Analytical unit tests and suitable deterministic
integration tests shall be added as their corresponding
functionality is implemented.

Routine test execution should not depend on the
availability of external institutional websites.

Large empirical experiments and resource measurements
may require separately documented execution procedures.

Successful continuous integration does not replace
source qualification, independent numerical verification
or scientific review.

## Scientific acceptance

An empirical experiment requires verified implementation
behaviour, qualified source information and documented
analytical assumptions.

The acceptance process shall examine whether estimated
accessibility is sensitive to data coverage, spatial
representation and temporal assumptions.

Operational feasibility and actual healthcare access
must remain distinct from modelled scheduled accessibility.

A favourable optimisation result does not establish that the corresponding intervention is deployable or socially preferable. A candidate timetable that performs well on paper does not acquire a vehicle, a driver or an operating budget by mathematical necessity.

The scientific limitations of the proof of concept
shall accompany its reported results.

## Validation strategy acceptance

This strategy establishes planned reference cases,
verification boundaries and requirement traceability.

Additional source-specific and algorithm-specific
procedures will be required as the implementation
and empirical inputs become established.

The numerical reference cases shall be reviewed
before being translated into executable tests.

Acceptance of this document does not establish that
the analytical engine has been implemented, tested,
scientifically validated or empirically evaluated.
