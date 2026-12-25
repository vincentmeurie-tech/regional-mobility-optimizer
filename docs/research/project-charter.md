# Project Charter

## Research motivation

Regional Mobility Optimizer is an independent research and software
engineering project concerned with access to essential services in
Japanese communities facing population ageing, demographic decline
and constraints on local transport resources.

The project investigates how the spatial distribution of residents,
essential services and scheduled public transport affects accessibility.
Its purpose is to compare possible interventions rather than to
produce individual travel recommendations.

## Research question

How can Japan maintain equitable access to essential services in
aging and shrinking rural communities while facing limited public
transport resources?

This question establishes the research direction. The proof of concept
will address a narrower and explicitly measurable problem.

## Proposed proof of concept

The initial study will examine a geographically limited Japanese
territory using documented and legally reusable data.

The preferred initial service category is healthcare. The proposed
transport model combines walking and scheduled public transport,
subject to the availability and quality of the relevant data.

The study will compare baseline accessibility with a limited set of
hypothetical transport interventions. Candidate interventions will
primarily concern the allocation or scheduling of existing services.

The pilot territory, spatial resolution, facility definition,
departure windows and intervention constraints remain subject to
scientific review and data investigation.

## Efficiency and equity

Two initial optimization objectives will be investigated: minimizing
population-weighted access times and minimizing the access time of
the most disadvantaged spatial unit.

These objectives represent different interpretations of accessibility.
An improvement in aggregate travel time does not necessarily imply
an improvement for residents of poorly served areas.

The treatment of inaccessible locations, demographic differences
and operational constraints must be formalized before the results
can be interpreted.

## Scientific boundaries

The model will distinguish observed data from assumptions and
hypothetical scenarios.

Scheduled accessibility must not be interpreted as observed travel
behaviour, actual service reliability or realized healthcare access.

Healthcare facility availability does not establish that a resident
can obtain an appointment or receive appropriate treatment.

Operational cost proxies must not be presented as observed
expenditure or verified municipal budgets.

The proof of concept will not constitute a validated operational
decision system for public authorities.

## Data requirements

The project will investigate Japanese institutional and open data.
Source availability, licensing, coverage, temporal compatibility
and methodological limitations must be assessed before adoption.

Data acquisition and processing must be reproducible. Source versions,
transformations and validation results must be documented.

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
Japan HeatShield within the proposed Data for Japan programme.

Any reuse of existing code, data or analytical results must be
explicitly documented.

The repository will remain private until applicable intellectual
property, confidentiality and publication conditions have been
reviewed. Participation in external evaluation programmes is not
assumed or established.

Public communication will follow verified research and engineering
results rather than precede them.
