# Project Charter

## Research motivation

Public infrastructure is frequently described through inventories:
the number of facilities, the length of a network, or the number
of services scheduled to operate.

Such inventories have their uses. They are considerably less
informative when the question is whether a particular resident can
make practical use of the infrastructure in question.

Regional Mobility Optimizer is an independent research and software
engineering project concerned with access to essential services in
Japanese communities facing population ageing, demographic decline
and constraints on local transport resources.

The investigation follows questions raised during the development
of Japan HeatShield, where the relationships between demographic
conditions, territorial characteristics and public health prompted
a broader interest in the accessibility of essential infrastructure.

The projects share a research orientation within Data for Japan,
but neither project assumes the scientific validity of the other's
results.

Regional Mobility Optimizer investigates how the spatial distribution
of residents, essential services and scheduled public transport
affects accessibility. Its purpose is to compare possible
interventions rather than produce individual travel recommendations.

## Research question

How can Japan maintain equitable access to essential services in
aging and shrinking rural communities while facing limited public
transport resources?

This question establishes the research direction. The initial proof
of concept must address a narrower and explicitly measurable problem.

One does not solve a national transport problem merely by giving
a software repository a sufficiently ambitious name.

## Proposed proof of concept

The initial experiment concerns a geographically limited Japanese
territory using documented data whose reuse conditions must be
established.

Following the Phase 2 source investigation, Matsumoto, Nagano
Prefecture, has been selected as the development and experimental
territory. The selection reflects source availability and analytical
feasibility, not an empirical finding that Matsumoto is the most
poorly served territory in Japan.

Healthcare remains the preferred initial service category. The
proposed transport model combines walking and scheduled bus services,
subject to the availability and quality of the relevant data.

The study will compare baseline accessibility with a limited set
of hypothetical transport interventions, primarily involving the
allocation or scheduling of existing services.

The pilot territory has been selected. The spatial resolution,
facility eligibility criteria, departure windows, walking
assumptions and intervention constraints remain subject to
scientific review and data investigation.

## Efficiency and equity

Two initial optimisation objectives will be investigated.

The first concerns the minimisation of population-weighted access
times. The second concerns the minimisation of the access time
of the most disadvantaged spatial unit.

These objectives represent different interpretations of accessibility.
Reducing the average travel time may constitute an improvement in
aggregate efficiency without improving conditions for those who
were already the least favourably served.

The average is an entirely legitimate mathematical construction.
It is not, however, a resident of the municipality.

The treatment of inaccessible locations, demographic differences
and operational constraints must be formalised before the results
can be interpreted.

## Scientific boundaries

The model must distinguish observed source data from assumptions
and hypothetical scenarios.

Scheduled accessibility must not be interpreted as observed travel
behaviour, actual service reliability or realised healthcare access.

Healthcare facility availability does not establish that a resident
can obtain an appointment or receive appropriate treatment.

Operational cost proxies must not be presented as observed
expenditure or verified municipal budgets.

The proof of concept will not constitute a validated operational
decision system for public authorities.

## Data requirements

The project investigates Japanese institutional and open data.
Source availability, licensing, coverage, temporal compatibility
and methodological limitations must be assessed before adoption.

A dataset does not become suitable for a scientific purpose simply
because it is available for download.

Data acquisition and processing must remain reproducible. Source
versions, transformations and validation results must be documented.

No empirical conclusion may be reported before the corresponding
data and analytical procedure have been verified.

## Engineering requirements

The principal analytical engine will be implemented in C# using .NET.

Python may support exploratory investigations and independent
validation but will not replace the primary implementation.

The software must remain locally executable without requiring
paid services. Dependencies must address identifiable technical
requirements.

The implementation must be modular, testable and proportionate
to the scope of the proof of concept.

The architecture is intended to make scientific assumptions,
input limitations and computational decisions identifiable.
Software abstraction should not become an additional source of
uncertainty in an investigation that already has quite enough.

## Acceptance criteria

The proof of concept will be considered functional when it can:

1. Acquire and validate documented real-world data.
2. Construct a usable representation of the transport network.
3. Calculate access times to a defined category of essential services.
4. Identify and quantify insufficiently served locations.
5. Simulate a documented transport intervention.
6. Compare efficiency and equity objectives under explicit constraints.
7. Reproduce the analytical results from documented inputs.
8. Verify analytical correctness using known reference cases.
9. Document assumptions, missing information and limitations.

A functioning implementation does not, by itself, establish
scientific validity or operational suitability.

## Project governance

Regional Mobility Optimizer is developed independently from
Japan HeatShield within the Data for Japan programme.

Any reuse of existing code, data or analytical results must be
explicitly documented.

The repository will remain private until applicable intellectual
property, confidentiality and publication conditions have been
reviewed. Participation in external evaluation programmes is not
assumed or established.

Public communication will follow verified research and engineering
results rather than precede them.

The objective is to communicate the work that has been accomplished,
not to create a sufficiently convincing impression that the work
must have been accomplished.
