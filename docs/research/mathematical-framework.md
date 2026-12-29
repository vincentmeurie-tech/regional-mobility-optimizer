# Mathematical Framework

## Purpose

This document formalises the analytical problem established in the
[problem definition](problem-definition.md) and
[study design](study-design.md).

The initial framework concerns the representation of walking
and scheduled public transport, the admissibility of journeys
and the computation of earliest arrival times.

The objective is to represent the movements a resident may
undertake under explicit assumptions. A network drawn on a map
is only part of that representation. A scheduled connection
also requires compatible times, admissible movements and
sufficient information to establish that the journey exists.

The framework also defines temporal aggregation, population
coverage and candidate distributional accessibility indicators.
The framework defines a constrained timetable intervention
problem and a candidate multi-objective comparison procedure.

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

An empty path set and an incompletely known path set are two
different mathematical situations. Giving both the same
numerical value would achieve considerable simplicity at the
rather unfortunate expense of meaning.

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

Finding a way to reach a hospital is a useful beginning to a
healthcare journey. Finding a way home after the intended
activity is not an entirely negligible continuation of it.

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

## Departure-time sampling

Scheduled accessibility depends on the requested departure
time. A single routing query cannot characterise the
opportunities available throughout a service period.

Let the finite set of sampled departure times be

$$
\mathcal{T} = \{\tau_1,\ldots,\tau_m\},
\qquad m \geq 1.
$$

Each departure time is assigned a non-negative weight:

$$
q_k \geq 0,
\qquad
\sum_{k=1}^{m}q_k = 1.
$$

Equal weights are an initial candidate for departure times
sampled at regular intervals:

$$
q_k = \frac{1}{m}.
$$

Such weights describe the analytical sampling procedure.
They do not represent an observed probability distribution
of passenger departure times.

The same departure times and weights must be used for all
scenarios participating in a controlled comparison.

The sampling interval must remain distinct from the temporal
precision used to represent scheduled transport events.

Sensitivity to the sampling interval and departure window
must be examined where feasible.

## Population and evaluation weights

Let I denote the in-scope set of residential origins with
strictly positive and validated population counts.

Each origin i represents a population p_i.

The total represented population is

$$
P = \sum_{i \in I}p_i,
\qquad P > 0.
$$

For an origin and departure-time combination, define the
analytical weight

$$
w_{ik} = p_i q_k.
$$

Consequently,

$$
\sum_{i \in I}\sum_{k=1}^{m}w_{ik} = P.
$$

These weights represent population distributed across the
analytical departure-time samples.

They do not represent observed passenger journeys, healthcare
demand or the number of people travelling at a given time.

Origins with unknown population counts cannot be assigned
arbitrary population weights. Their exclusion and the resulting
limitations must be documented separately.

## Accessibility outcome states

Each in-scope origin and departure-time combination must
produce one of three mutually exclusive analytical outcomes:

- Reachable within the defined horizon.
- Unreachable within the defined horizon and usable model.
- Insufficient information to determine accessibility reliably.

Out-of-scope requests belong to a separate category and do not
participate in the in-scope analytical denominator.

The absence of an admissible path in a usable model may be
represented mathematically by positive infinity.

Insufficient information does not establish that the admissible
path set is empty. Such a result must remain indeterminate.

Let R(x), U(x) and M(x) denote the sets of reachable,
unreachable and insufficient-data observations for transport
configuration x.

The sets form a partition of the in-scope evaluation observations.

A reachable observation has a finite elapsed duration satisfying

$$
0 \leq t_{ik}(x) \leq H.
$$

Zero-duration results are mathematically admissible where an
origin coincides with an eligible destination.

The three outcome categories must remain identifiable during
aggregation and scenario reporting.

## Outcome shares

The population-weighted temporal share of each outcome is
defined relative to the same in-scope population denominator.

The reachable share is

$$
r(x) =
\frac{1}{P}
\sum_{(i,k)\in R(x)}p_i q_k.
$$

The unreachable share is

$$
u(x) =
\frac{1}{P}
\sum_{(i,k)\in U(x)}p_i q_k.
$$

The insufficient-data share is

$$
m(x) =
\frac{1}{P}
\sum_{(i,k)\in M(x)}p_i q_k.
$$

By construction,

$$
r(x)+u(x)+m(x)=1.
$$

These quantities describe the joint spatial and temporal
evaluation distribution.

They must not be interpreted as proportions of distinct
individuals who actually attempted a journey.

## Threshold accessibility coverage

A threshold-based indicator measures the proportion of the
analytical population and departure-time distribution for which
an eligible destination can be reached within a specified
duration.

Let theta denote a threshold satisfying

$$
0 \leq \theta \leq H.
$$

Define confirmed threshold coverage as

$$
C_\theta(x) =
\frac{1}{P}
\sum_{(i,k)\in R(x)}
p_iq_k
\mathbf{1}_{\{t_{ik}(x)\leq\theta\}}.
$$

The indicator function equals one when the threshold condition
is satisfied and zero otherwise.

Coverage is non-decreasing with respect to the threshold.

At the journey horizon,

$$
C_H(x)=r(x).
$$

The threshold values must be established through documented
analytical choices and sensitivity analysis.

A threshold used in the proof of concept must not be described
as an official accessibility standard without supporting evidence.

## Coverage under insufficient information

Confirmed threshold coverage excludes outcomes that cannot be
determined reliably.

The available information therefore supports the following bounds
on completed-model threshold coverage:

$$
C_\theta^{\mathrm{lower}}(x)=C_\theta(x),
$$

$$
C_\theta^{\mathrm{upper}}(x)=C_\theta(x)+m(x).
$$

The lower bound assumes that none of the indeterminate
observations satisfies the threshold.

The upper bound permits all indeterminate observations to
satisfy it.

These are conservative identification bounds, conditional on
the validity of the determined outcomes and population weights.

They are not statistical confidence intervals and do not quantify
all remaining model uncertainties.

The missing-information share must be reported explicitly rather
than presented as confirmed transport inaccessibility.

## Conditional mean access time

The population-weighted mean access time among reachable
observations can be calculated as

$$
\mu_R(x) =
\frac{
\sum_{(i,k)\in R(x)}p_iq_k t_{ik}(x)
}{
\sum_{(i,k)\in R(x)}p_iq_k
}.
$$

This quantity is defined only when the denominator is strictly
positive.

The indicator describes the reachable subset of the analytical
population and temporal distribution.

A reduction in the conditional mean does not necessarily
indicate an improvement in overall accessibility.

For example, consider two equally populated residential origins
with access times of 20 and 80 minutes.

Their population-weighted mean is 50 minutes.

If the second origin becomes unreachable, the conditional mean
among reachable observations decreases to 20 minutes, although
confirmed population coverage decreases from 100 percent to
50 percent.

The indicator has improved by 60 percent. Half the population
has lost confirmed access.

If the objective were merely to improve this conditional
average, one could obtain remarkably encouraging figures by
removing the least favourable observations from its denominator.

The calculation is not at fault. The error would consist in
mistaking the quantity being calculated for overall accessibility.

The conditional mean must therefore be reported alongside
coverage and outcome shares.

It must not be used as the sole optimisation criterion.

## Horizon-bounded accessibility cost

Positive infinity is appropriate for expressing the absence
of an admissible journey in an extended-real formulation.

However, if multiple scenarios contain unreachable observations,
both aggregate sums and worst-case objectives may become
infinite and cease to discriminate between those scenarios.

A candidate finite analytical cost is defined using the
journey horizon H, with H strictly positive:

$$
z_{ik}(x)=
\begin{cases}
t_{ik}(x), & (i,k)\in R(x),\\
H, & (i,k)\in U(x).
\end{cases}
$$

The cost is undefined for insufficient-data observations.

Assigning H to an unreachable observation is a modelling
convention. It does not estimate an actual journey duration.

A reachable journey lasting exactly H and an unreachable
observation receive the same bounded cost.

Consequently, coverage and bounded cost capture different
properties and must not be treated as interchangeable.

The horizon also affects the interpretation of unreachable
outcomes. Its influence on the comparison of scenarios must
be examined through sensitivity analysis.

## Population-weighted temporal aggregation

For an origin whose accessibility outcome is determined at
every positively weighted sampled departure time, define

$$
\bar{z}_i(x)=
\sum_{k:q_k>0}q_kz_{ik}(x).
$$

This quantity measures the temporal mean of the origin's
horizon-bounded accessibility costs.

It is not necessarily a mean realised travel duration,
because it may include costs assigned to unreachable outcomes.

Temporal coverage should also be retained at origin level:

$$
c_i(\theta,x)=
\sum_{k=1}^{m}q_k
\mathbf{1}_{\{(i,k)\in R(x),\ t_{ik}(x)\leq\theta\}}.
$$

The origin-level indicator describes the proportion of the
weighted departure-time samples satisfying the given threshold.

It permits the identification of origins for which accessibility
is available only during restricted periods of the service day.

## Common evaluation support

Candidate scenarios must be compared over a fixed and documented
evaluation support.

Let I_C be a subset of I established before optimisation,
containing origins for which all positively weighted baseline
departure-time outcomes can be determined.

The represented population of this common support is

$$
P_C = \sum_{i\in I_C}p_i.
$$

The candidate objective functions require P_C to be strictly
positive.

The selection of I_C must follow documented source quality and
evaluation requirements. Origins must not be excluded because
their baseline access times are long or because they are
unreachable within the search horizon.

A candidate scenario must produce determined outcomes throughout
this fixed support. A scenario that introduces unresolved results
on the support is not eligible for direct objective comparison
until those results have been resolved.

Inaccessible outcomes remain valid observations and must not
cause an origin to be removed from the common support.

The excluded population and its geographical distribution must
remain identifiable.

Coverage and missing-information indicators for the full in-scope
population must also be reported so that conclusions are not
silently generalised from the restricted evaluation support.

## Candidate population-weighted efficiency objective

The first candidate objective is to minimise the population-
weighted mean horizon-bounded accessibility cost over the
common evaluation support:

$$
F_{\mathrm{eff}}(x)=
\frac{1}{P_C}
\sum_{i\in I_C}p_i\bar{z}_i(x).
$$

Because P_C is fixed across the comparable scenarios, minimising
this mean is equivalent to minimising the corresponding
population-weighted sum.

The mean retains the unit of duration used by the bounded cost.

It must not be interpreted as an estimate of actual accumulated
passenger travel time.

An improvement in this indicator may coexist with a deterioration
of accessibility for particular residential origins.

## Candidate territorial equity objective

The second candidate objective is to minimise the largest
origin-level temporal mean accessibility cost:

$$
F_{\mathrm{eq}}(x)=
\max_{i\in I_C}\bar{z}_i(x).
$$

The objective gives particular attention to the residential
origin with the least favourable temporal mean outcome.

It does not weight that maximum by the population of the origin.

The criterion represents one possible interpretation of
territorial equity rather than a complete theory of distributive
justice.

Giving particular attention to the worst-served populated
origin is an explicit analytical and normative choice. It does
not become a universal definition of fairness simply because
a maximum can be written compactly in an equation.

A different diagnostic considers the worst individual scheduled
origin and departure-time outcome:

$$
F_{\mathrm{worst}}(x)=
\max_{\substack{i\in I_C\\k:q_k>0}}z_{ik}(x).
$$

These quantities are not equivalent.

An origin may have a favourable temporal mean while exhibiting
severe accessibility deficits during particular departure periods.

Both the spatial and temporal distributions of accessibility
should therefore remain available for examination.

## Demographic group indicators

Where reliable demographic counts are available, the coverage
and population-weighted cost indicators may also be calculated
for defined population groups.

Let p_i^(g) denote the number of residents belonging to group g
at origin i.

Group-specific denominators and population weights replace
the total-population quantities in the relevant formulas.

For the population aged 65 and over,

$$
0 \leq p_i^{(65+)} \leq p_i.
$$

A group indicator is undefined if its relevant population
denominator is zero.

Missing demographic counts must remain distinguishable from
confirmed zero counts.

Indicators calculated using common journey assumptions describe
differences in the spatial distribution of population groups.

They do not establish differences in individual mobility,
healthcare need or observed passenger behaviour.

No additional vulnerability coefficient is introduced in the
initial model solely on the basis of demographic classification.

## Distributional reporting

Aggregate objective values do not fully describe the effects
of a transport intervention.

For each origin in the common evaluation support, define the
change in mean bounded accessibility cost:

$$
\Delta_i(x)=\bar{z}_i(x)-\bar{z}_i(x_0).
$$

Negative values represent an improvement in the bounded cost
relative to the baseline. Positive values represent deterioration.

Scenario reporting should identify the distribution of these
changes, the associated population weights and transitions
between accessibility outcome states.

A population-weighted share of origins with worsening accessibility
can be defined as

$$
D(x)=
\frac{1}{P_C}
\sum_{i\in I_C}
p_i\mathbf{1}_{\{\Delta_i(x)>0\}}.
$$

This quantity concerns deterioration in origin-level mean bounded
cost. It does not capture every possible temporal deterioration
or loss of coverage.

Coverage changes and origin-level temporal outcomes must
therefore remain available separately.

## Intervention decision variables

The initial intervention family concerns the departure times
of existing scheduled bus trip instances.

Let R_M be the subset of reference trip instances eligible
for modification.

For each eligible trip r, define a signed temporal displacement
delta_r belonging to a finite set D_r:

$$
\delta_r \in D_r,
\qquad 0\in D_r.
$$

A zero displacement retains the reference timetable.

The candidate displacement sets must be established through
documented analytical and operational considerations.

They are not assumed to be identical for all trips.

A candidate intervention is represented by the vector

$$
x=(\delta_r)_{r\in R_M}.
$$

The reference configuration is

$$
x_0=(0,\ldots,0).
$$

For a stop occurrence l of a modified trip r, the arrival
and departure times become

$$
a'_{rl}=a_{rl}+\delta_r,
$$

$$
d'_{rl}=d_{rl}+\delta_r.
$$

The displacement is applied consistently to every timed
occurrence of the same trip instance.

Trip instances outside the eligible modification set remain
unchanged.

## Structural preservation

The initial intervention family preserves the stop sequence,
the number of stop occurrences, the trip identity and its
internal scheduled running and dwell durations.

For consecutive stop occurrences,

$$
a'_{r,l+1}-d'_{rl}
=
a_{r,l+1}-d_{rl}.
$$

For arrival and departure events at the same occurrence,

$$
d'_{rl}-a'_{rl}
=
d_{rl}-a_{rl}.
$$

A uniform temporal displacement therefore preserves the
internal chronological differences of the trip.

This property does not establish compatibility with other
trips assigned to the same vehicle or driver.

Applicable service dates, boarding restrictions and operating
boundaries must be preserved or explicitly validated.

Transfers, pedestrian connections to scheduled services and
eligible destination arrivals must be recalculated for each
modified network configuration.

The intervention must not be evaluated by retaining connection
opportunities from an unchanged reference timetable.

## Candidate configuration space

Before applying additional constraints, the finite candidate
configuration space is

$$
\mathcal{X}_{raw}=
\prod_{r\in R_M}D_r.
$$

Its cardinality is

$$
|\mathcal{X}_{raw}|=
\prod_{r\in R_M}|D_r|.
$$

If n independently modifiable trips each have d candidate
displacements, the raw count is d raised to the power n.

Consequently, a modest number of eligible trips can produce
a configuration space that is impractical to enumerate.

The intervention family must therefore remain proportionate
to the available data, computational resources and scientific
purpose of the initial proof of concept.

## Intervention extent constraints

A candidate restriction limits the number of modified trips:

$$
\sum_{r\in R_M}
\mathbf{1}_{\{\delta_r\neq0\}}
\leq K.
$$

Here K is a non-negative integer specifying the maximum
number of modified reference trip instances.

The value of K must be documented and justified for the
selected intervention experiment.

If n trips share d displacement options, exactly one of
which is zero, the number of configurations satisfying this
restriction before additional constraints is

$$
N(n,d,K)=
\sum_{j=0}^{\min(K,n)}
\binom{n}{j}(d-1)^j.
$$

This restriction reduces the candidate space and limits the
extent of the proposed intervention.

It is not a monetary budget constraint.

The total absolute temporal displacement may also be reported:

$$
L(x)=\sum_{r\in R_M}|\delta_r|.
$$

This quantity measures intervention magnitude in units of
duration. It does not measure operating expenditure or
passenger inconvenience.

## Scheduled service-duration proxy

Let b_r(x) and e_r(x) denote the scheduled starting and
ending times of a reference trip instance under configuration x.

Define the scheduled trip-duration total as

$$
V(x)=
\sum_{r\in R}(e_r(x)-b_r(x)).
$$

For the uniform displacement intervention family,

$$
e_r(x)-b_r(x)=e_r(x_0)-b_r(x_0).
$$

Consequently,

$$
V(x)=V(x_0).
$$

This identity establishes conservation of the scheduled
trip-duration proxy.

The proxy excludes potentially relevant repositioning time,
layovers between separate trips, vehicle preparation,
driver breaks and other resource requirements that may not
be represented in the available timetable data.

Equal values of V therefore do not establish equal operating
costs, equal fleet requirements or financial neutrality.

Moving a scheduled trip may preserve its duration while altering
the resources needed to operate it in conjunction with other
trips. The vehicle and its driver remain physical constraints,
even when the proposed timetable is exceptionally well behaved
on paper.

Observed economic costs and resource consumption must remain
distinct from such analytical proxies.

## Structural and operational feasibility

Let X_S denote the set of candidate configurations satisfying
the explicitly implemented structural and intervention
extent constraints.

These constraints may concern admissible time displacements,
trip chronology, service-period boundaries and preservation
of reference trip structure.

Operational feasibility requires additional information.

Where sufficiently reliable vehicle assignment information
is available, a necessary condition for successive trips r
and s assigned to the same vehicle is

$$
b_s(x)\geq e_r(x)+\rho_{rs},
$$

where rho_rs is the required non-negative time between
the end of trip r and the start of trip s.

This time may incorporate repositioning and required
turnaround durations.

Further conditions may concern driver duties, breaks,
vehicle capacity and other operational restrictions.

The necessary sequencing condition alone does not establish
complete operational feasibility.

Operational feasibility must remain explicitly unverified
where the required evidence is unavailable.

A candidate satisfying structural constraints must not
automatically be described as operationally deployable.

## Accessibility evaluation eligibility

Let X_C be the subset of structurally admissible candidate
configurations for which determined accessibility outcomes
can be obtained throughout the fixed common evaluation support.

The reference configuration must remain an available
comparison option.

If the reference configuration cannot be evaluated on a
non-empty common population support, the optimisation
experiment cannot proceed as specified.

Candidate configurations introducing insufficient-data
outcomes on the common support cannot participate in direct
objective comparison until those outcomes have been resolved.

The reasons for such exclusions must be recorded.

Operational uncertainty and accessibility calculation
uncertainty are distinct and must be reported separately.

## Coverage objective

On the fixed common evaluation support, define the
unreachable population-weighted temporal share:

$$
u_C(x)=
\frac{1}{P_C}
\sum_{\substack{(i,k)\in U(x)\\i\in I_C}}
p_iq_k.
$$

Because configurations in X_C contain no insufficient-data
outcomes on positively weighted common-support observations,

$$
u_C(x)=1-r_C(x),
$$

where r_C(x) is the corresponding reachable share.

Minimising u_C is equivalent to maximising confirmed
coverage within the journey horizon on this fixed support.

The use of a bounded accessibility cost does not remove
the need for a separate coverage objective.

A reachable observation with duration exactly H and an
unreachable observation receive the same bounded cost but
have different coverage outcomes.

## Coverage transitions

Aggregate coverage can remain unchanged while accessibility
is redistributed between residential origins or departure
times.

To distinguish these effects, define the gross loss of
previously reachable observations:

$$
L_R(x)=
\frac{1}{P_C}
\sum_{i\in I_C}
\sum_{k=1}^{m}
p_iq_k
\mathbf{1}_{\{
(i,k)\in R(x_0)\cap U(x)
\}}.
$$

Define the corresponding gross gain:

$$
G_R(x)=
\frac{1}{P_C}
\sum_{i\in I_C}
\sum_{k=1}^{m}
p_iq_k
\mathbf{1}_{\{
(i,k)\in U(x_0)\cap R(x)
\}}.
$$

The net change in reachable coverage on the common support is

$$
r_C(x)-r_C(x_0)=G_R(x)-L_R(x).
$$

An unchanged aggregate coverage rate therefore does not
establish preservation of accessibility for every previously
reachable observation.

Gross gains, gross losses and their spatial and temporal
distribution must remain identifiable.

## Candidate multi-objective formulation

The initial comparison considers three objectives to minimise:

$$
\mathbf{F}(x)=
\left(
u_C(x),
F_{\mathrm{eff}}(x),
F_{\mathrm{eq}}(x)
\right).
$$

These objectives concern respectively the unreachable
population-weighted temporal share, the population-weighted
mean horizon-bounded accessibility cost and the largest
origin-level temporal mean bounded cost.

All three quantities must be evaluated using a consistent
common support and analytical configuration.

No equivalence between a unit of duration and a proportion
of unreachable observations is assumed.

The initial comparison does not impose a weighted scalar
objective combining these quantities.

A scalar objective would require an explicit justification
of the units, scaling and preference structure introduced
by its coefficients.

## Pareto dominance

For comparable candidate configurations x and y, configuration
x dominates configuration y if

$$
F_j(x)\leq F_j(y)
\quad\text{for every objective }j,
$$

and

$$
F_j(x)<F_j(y)
\quad\text{for at least one objective }j.
$$

The non-dominated subset of X_C is

$$
\mathcal{P}=
\{
x\in X_C:
\nexists y\in X_C
\text{ such that }y\text{ dominates }x
\}.
$$

Configurations with identical objective vectors do not
strictly dominate one another.

Their underlying transport modifications may nevertheless
differ and must remain traceable.

The Pareto set identifies alternatives for which no considered
configuration improves one criterion without worsening at
least one other criterion.

This property is relative to the selected objectives,
constraints, evaluation support and candidate space.

It does not establish social desirability or operational
feasibility.

A Pareto frontier describes the trade-offs remaining within
the investigated mathematical problem. Selecting a preferred
alternative requires a further judgement about those trade-offs.

The frontier is an analytical result, not a substitute for
the decision process.

## Baseline comparison and optional protections

The reference configuration must remain identifiable
whether or not it belongs to the non-dominated set.

A candidate configuration may improve aggregate accessibility
while reducing accessibility for particular origins or
departure times.

Potential protective constraints include preserving
aggregate baseline coverage,

$$
r_C(x)\geq r_C(x_0),
$$

or preventing the loss of previously reachable observations,

$$
L_R(x)=0.
$$

These constraints express distinct requirements.

Preservation of aggregate coverage permits some losses
to be compensated by gains elsewhere.

Prohibiting gross coverage loss is more restrictive, but
does not by itself prevent an increase in the travel duration
of an observation that remains reachable.

Such protections may be examined as explicitly defined
alternative policy assumptions.

They are not imposed as universal requirements of the
mathematical accessibility model.

No intervention should be described as preferable solely
because it appears in the non-dominated set.

The comparison must include baseline differences, gross
coverage transitions, local deterioration and remaining
operational uncertainty.

## Candidate search strategy

For a sufficiently small finite configuration space,
exhaustive enumeration provides a candidate reference
optimisation method.

Each configuration is constructed, its applicable constraints
are checked and its accessibility outcomes are recalculated.

The resulting objective vectors are compared to identify
non-dominated configurations.

An exhaustive search can establish the non-dominated set
within the explicitly defined finite candidate space,
subject to correct constraint evaluation and objective
calculation.

It does not establish optimality over unrestricted timetable
changes.

If the candidate space cannot be fully explored, an
alternative search strategy may be investigated.

A partial search can establish non-dominance relative to
the evaluated configurations but does not establish global
non-dominance over the complete candidate space.

Search completeness and any optimality guarantees must
therefore remain explicit in the reported results.

## Preliminary optimisation complexity

Let N be the number of admissible candidate configurations
under evaluation.

Let Q be the number of required origin and departure-time
routing evaluations for each configuration, and let T_route
represent the cost of a single routing evaluation.

Under a direct evaluation procedure with no reused routing
computations, the routing component has an indicative cost

$$
O(NQ T_{\mathrm{route}}).
$$

Graph construction, source validation, candidate generation,
constraint checks and indicator aggregation introduce
additional computational costs.

A direct pairwise dominance comparison over N objective
vectors with d objective components requires at most

$$
O(dN^2)
$$

objective-component comparisons.

These expressions describe candidate computational procedures,
not measured performance.

The implementation must be evaluated using synthetic reference
cases and subsequently using representative data.

Any caching, pruning or parallel evaluation strategy must
preserve the defined scientific semantics.

## Sensitivity and robustness requirements

The comparison must examine the influence of selected
analytical assumptions where feasible.

Relevant parameters include:

- Departure-time sampling and service periods.
- Walking speeds and permitted walking distances.
- Minimum transfer requirements.
- Journey search horizons.
- Accessibility thresholds.
- Eligible timetable displacement sets.
- The maximum number of modified trip instances.
- Common-support construction.
- Optional baseline protection constraints.

Changes to the journey horizon may affect both the reachable
classification and the numerical value assigned to
unreachable observations.

Changing several assumptions simultaneously may prevent
the individual effect of each assumption from being identified.

A controlled sensitivity analysis should therefore include
documented comparisons in which relevant assumptions are
varied individually, supplemented where justified by
combined scenarios.

Candidate rankings and Pareto membership may change under
alternative analytical assumptions.

Such changes must be reported rather than concealed by the
selection of favourable parameter values.

Robustness within explored assumptions is not evidence that
the model represents actual passenger behaviour or every
operational constraint.

## Numerical and interpretation requirements

The mathematical definitions use exact comparisons.

The implementation must document its internal duration
representation, numerical precision and aggregation rules.

Near-equal floating-point objective values must not silently
produce unstable classifications of dominance.

Any numerical tolerance or rounding policy must be justified
and consistently applied.

Presentation rounding must not independently determine
the optimisation result.

Demographic group indicators require documented denominators
and sufficient group-specific population information.

Origins with missing group counts must remain identifiable
and must not be treated as containing zero group members.

The reported results must preserve distinctions between
calculated travel durations, bounded analytical costs,
resource proxies and empirical economic quantities.

## Mathematical framework acceptance

The framework defines the principal analytical quantities,
their interpretation, the candidate intervention family
and an initial multi-objective comparison procedure.

Several numerical parameters and implementation decisions
remain conditional on source qualification and scientific review.

The initial source investigation has subsequently selected
Matsumoto as the development and experimental territory.

That decision does not establish the adequacy of the spatial
representation, timetable coverage, operational constraints,
walking assumptions or intervention limits. These matters still
require appropriate evidence before the corresponding empirical
results can be interpreted.

The framework provides a basis for functional requirements,
software architecture and reference-case design.

It does not establish empirical accessibility results,
demonstrate operational feasibility or validate a transport
policy recommendation.

Its mathematical consistency must be followed by independent
implementation verification and model validation.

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
