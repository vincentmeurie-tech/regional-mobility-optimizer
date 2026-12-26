# Mathematical Framework

## Purpose

This document formalises the analytical problem established in the
[problem definition](problem-definition.md) and
[study design](study-design.md).

The initial framework concerns the representation of walking
and scheduled public transport, the admissibility of journeys
and the computation of earliest arrival times.

Accessibility aggregation and intervention optimisation will
be formalised in subsequent sections before implementation.

## Notation

| Symbol | Definition |
| --- | --- |
| I | Set of residential origins |
| J | Set of eligible service destinations |
| S | Set of public transport stops |
| R | Set of scheduled trip instances |
| X | Set of candidate transport configurations |
| x0 | Reference transport configuration |
| p_i | Population represented by origin i |
| tau | Requested departure time |
| H | Maximum admissible journey duration |
| G_W | Directed pedestrian network |

Sets and numerical parameters must refer to a documented
analytical configuration.

The spatial, demographic and temporal definitions will be
established using validated source information.

## Static directed weighted graphs

A static directed weighted graph is represented by

$$
G = (V, E, w),
$$

where V is a finite set of vertices, E is a set of directed
arcs and w assigns a non-negative weight to each arc.

Distinct arcs may connect the same pair of vertices if they
represent different admissible movements.

For a directed path P, its total weight is

$$
L(P) = \sum_{e \in P} w(e).
$$

The shortest-path distance between vertices u and v is

$$
d(u,v) = \inf_{P \in \mathcal{P}(u,v)} L(P),
$$

where the infimum of an empty path set is defined as positive
infinity.

The mathematical use of infinity does not imply that missing
source data should be encoded as an infinite travel duration.

For finite graphs with non-negative weights, Dijkstra's
shortest-path algorithm provides a reference method [1].

## Pedestrian network

The pedestrian network is represented by

$$
G_W = (V_W, E_W, w_W).
$$

Vertices represent relevant network locations and directed
arcs represent admissible walking movements.

An initial candidate weighting is

$$
w_W(e) = \frac{\ell_e}{v_e},
$$

where the segment length is expressed in metres and the
walking speed in metres per second.

The resulting weight is a duration in seconds.

Segment lengths must be finite and non-negative, and walking
speeds must be finite and strictly positive.

Direction-specific restrictions must be preserved where
represented by the source data.

The pedestrian graph does not establish that all modelled
segments are physically usable by every resident.

Residential origins, transport stops and eligible destinations
will be connected to the pedestrian representation using
documented spatial association rules.

Walking-only journeys remain admissible.

## Scheduled transport representation

A scheduled trip instance consists of an ordered sequence
of stop occurrences on a documented service date.

Each occurrence has a stop identifier, an arrival time and
a departure time.

For a trip r with k stop occurrences, the sequence is

$$
r = ((s_i, a_i, d_i))_{i=1}^{k}.
$$

Identifiers must distinguish trip instances and stop
occurrences even when a physical stop is visited more than
once during a trip.

For each occurrence with both times defined,

$$
a_i \leq d_i.
$$

For consecutive occurrences,

$$
d_i \leq a_{i+1}.
$$

Missing times must not be interpreted as zero.

Source-specific rules for absent terminal times and permitted
interpolations must be handled through explicit validation.

The model will distinguish physical stops, routes, scheduled
trip instances and arrival or departure events.

Passenger boarding and alighting restrictions must be
preserved where supported by the source.

## Time representation

All events participating in the same journey must share a
consistent chronological time reference.

The canonical representation must preserve service dates
and permit journeys that cross midnight.

Source-specific timetable conventions will be interpreted
during acquisition and normalisation.

The internal time representation, precision and rounding
rules must be selected without changing the order of events
or silently creating admissible transfers.

Departure-time sampling for accessibility evaluation is
distinct from the internal precision of timetable events.

## Admissible boarding and transfers

A traveller may board a scheduled departure only after
reaching its boarding location and satisfying applicable
boarding conditions.

Let a denote the arrival time at a location, d the intended
departure time and delta a required transfer duration.

A necessary temporal condition for a transfer is

$$
d \geq a + \delta.
$$

The transfer duration may incorporate walking and additional
connection requirements according to the documented model.

Components already included in the transfer duration must
not be counted a second time.

Journeys continuing on the same vehicle or an explicitly
permitted through service must be distinguished from
journeys requiring a new boarding.

Additional walking, boarding or transfer restrictions
must be enforced if included in the analytical configuration.

## Time-dependent representation

A time-dependent graph associates a travel duration function
with an arc:

$$
w_e(t) \geq 0.
$$

The corresponding earliest arrival function is

$$
F_e(t) = t + w_e(t).
$$

For a path of successive admissible movements, arrival times
are calculated recursively:

$$
t_{k+1} = F_{e_k}(t_k).
$$

The FIFO condition is

$$
t_1 \leq t_2
\Rightarrow
F_e(t_1) \leq F_e(t_2).
$$

Where unrestricted waiting is admissible and the traveller's
state is otherwise identical, an earlier arrival at a
location cannot reduce the available future departure options.

For a set of scheduled connections C_e, a candidate earliest
arrival function is

$$
F_e(t) =
\min \{ a_c : c \in C_e,\ d_c \geq t \},
$$

subject to the applicable boarding and transfer conditions.

An empty feasible connection set returns no admissible arrival.

Selecting the first available departure is not equivalent to
selecting the earliest possible arrival when trip durations
differ.

A time-dependent routing algorithm must be justified against
its required FIFO and state representation assumptions.

## Time-expanded representation

An alternative representation constructs a finite directed
graph of scheduled events for the analysis horizon.

Distinct event states can represent boarding, vehicle
departure, vehicle arrival, alighting and readiness for
a subsequent departure.

The graph contains arcs representing admissible actions,
including riding a vehicle, remaining aboard, walking
between relevant locations, waiting and boarding.

For chronological event vertices u and v with timestamps
t(u) and t(v), an event arc has weight

$$
w(u,v) = t(v) - t(u) \geq 0.
$$

Event arcs must be created only where the corresponding
movement or transition is admissible.

A waiting mechanism must not allow a traveller to bypass
required transfer durations or boarding restrictions.

The representation must preserve distinct vehicle states
where these affect subsequent journey feasibility.

Zero-duration arcs may occur, so acyclicity must not be
assumed solely from non-decreasing event times.

## Reference construction

A candidate reference construction uses explicit scheduled
arrival and departure events.

A departure-time-specific origin is connected to admissible
initial boarding events through access walking and waiting.

Vehicle movements connect successive scheduled events
within a trip.

Transfers connect eligible arrival events to subsequent
departures after all applicable connection requirements
have been satisfied.

Eligible alighting events are connected to destinations
through admissible final walking movements.

Walking-only paths from the origin to destinations are
also included.

The final destination transition must account for egress
walking rather than treating arrival at the nearest stop
as arrival at the facility.

With a fixed departure time, the total path weight must
represent elapsed time from the residential origin to the
destination.

This construction is a candidate correctness reference,
not a final commitment to a specific production algorithm.

Explicit enumeration of every possible arrival-to-departure
transfer may create a quadratic number of transfer arcs at
busy stops.

Any compression or pruning strategy must preserve the
admissibility and earliest arrival properties of the
reference construction.

## Earliest arrival problem

Let P_ij(tau, x, H) denote the admissible journeys from
residential origin i to destination j, departing no earlier
than tau and completing within the defined journey horizon,
under transport configuration x.

The elapsed duration of a journey P is

$$
T(P) = A(P) - \tau,
$$

where A(P) denotes its arrival time at the destination.

The earliest admissible arrival is

$$
A_{ij}^{*}(\tau,x,H) =
\inf_{P \in P_{ij}(\tau,x,H)} A(P).
$$

For sufficiently documented inputs, the candidate outward
accessibility measure is

$$
t_i(\tau,x,H) =
\min_{j \in J}
\left(A_{ij}^{*}(\tau,x,H)-\tau\right).
$$

The minimum concerns eligible service destinations, not
arbitrarily selected facilities.

Journeys are constrained by the complete analytical
configuration, including walking and transfer assumptions.

If the model introduces a cumulative walking budget or a
limit on the number of transfers, the routing state and
dominance rules must represent those additional constraints.

A single minimum travel-time label per physical location
may otherwise be insufficient.

## Accessibility outcome interpretation

A finite earliest arrival result identifies an admissible
journey within the model and the defined search horizon.

The absence of such a journey may be represented
mathematically by positive infinity when the relevant
modelled search space is usable.

An incomplete or invalid source representation instead
produces an insufficient-data outcome.

Out-of-scope requests must remain distinct from both
unreachable and insufficient-data outcomes.

An algorithmically optimal journey under the model is
not necessarily a feasible journey in actual operating
conditions.

These outcome categories will remain distinguishable in
the software and subsequent statistical aggregation.

## Return journey diagnostic

A complementary diagnostic should examine whether an
admissible return journey exists following a hypothetical
activity duration at an eligible destination.

The outward and return journeys must use compatible
chronological references.

The earliest outward arrival alone does not establish
round-trip feasibility.

If several destinations are eligible, examining only the
earliest outward destination may omit feasible alternatives.

The scope of the return diagnostic and the treatment of
facility opening hours will be specified separately.

## Correctness requirements

The reference routing representation must satisfy two
properties relative to the adopted analytical model.

First, every reported journey must correspond to a sequence
of admissible movements with consistent chronology.

Second, every admissible journey relevant to the stated
optimisation problem must be representable, unless a
documented pruning rule guarantees that an optimal solution
remains available.

Under these conditions, and when graph weights reproduce
elapsed time, a minimum-weight path yields an earliest
admissible arrival.

These properties must be examined through mathematical
arguments and synthetic reference tests before empirical
results are interpreted.

## Candidate routing algorithms

The initial algorithm investigation will consider:

- Dijkstra on a static time-expanded representation [1, 2].
- Time-dependent shortest-path methods subject to valid
  FIFO and state assumptions [2].
- Connection Scan Algorithm for scheduled transit [3].
- Round-Based Public Transit Routing, including RAPTOR,
  where transfer-related criteria become necessary [4].

The selection will consider correctness, model complexity,
memory requirements, data structures, query repetition
and the cost of evaluating modified timetables.

A method will not be selected solely because it performs
well in an unrelated large metropolitan network.

An explicit reference model may be retained for independent
verification even if a more efficient production algorithm
is selected later.

## Preliminary complexity considerations

For a static graph with V vertices and E arcs, an adjacency
list representation requires storage proportional to
V + E.

A standard indexed binary-heap implementation of Dijkstra
has a worst-case running time of order

$$
O((V+E)\log V).
$$

An implementation using duplicate queue entries and lazy
deletion requires a separate complexity assessment.

The number of scheduled events may grow with the number
of trip stop occurrences and the selected service period.

The number of routing evaluations will depend on the number
of origins, sampled departure times and transport scenarios.

Consequently, a routing algorithm that is adequate for an
individual query may be insufficient for a complete
accessibility analysis.

No runtime or memory performance claim is established
before measurements using representative inputs.

## Remaining formalisation

The next stages will define:

- Temporal accessibility aggregation.
- Coverage and population-weighted indicators.
- Distributional and equity indicators.
- Treatment of unresolved accessibility outcomes.
- Intervention decision variables.
- Resource constraints.
- Multi-objective optimisation and sensitivity analysis.

These definitions must be consistent with the journey
admissibility rules established above.

## References

[1] Dijkstra, E. W. (1959). A note on two problems in connexion
with graphs. Numerische Mathematik, 1, 269-271.
https://doi.org/10.1007/BF01386390

[2] Pyrga, E., Schulz, F., Wagner, D., and Zaroliagis, C. (2008).
Efficient models for timetable information in public
transportation systems. Journal of Experimental Algorithmics,
12, Article 2.4.
https://doi.org/10.1145/1227161.1227166

[3] Dibbelt, J., Pajor, T., Strasser, B., and Wagner, D. (2018).
Connection scan algorithm. Journal of Experimental Algorithmics,
23, Article 1.7.
https://doi.org/10.1145/3274661

[4] Delling, D., Pajor, T., and Werneck, R. F. (2012).
Round-based public transit routing. Proceedings of the
Fourteenth Workshop on Algorithm Engineering and Experiments,
130-140.
https://doi.org/10.1137/1.9781611972924.13

The references motivate the candidate routing approaches.
Their detailed algorithmic requirements and applicability
to the final model must be examined before implementation.
