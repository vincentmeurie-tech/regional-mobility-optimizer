# Literature Review

## Purpose and scope

The initial research question concerns the distribution of access to
essential services in Japanese communities where public transport
resources are constrained.

A transport network may perform admirably according to its
operational indicators while providing distinctly less admirable
opportunities to some of the people it is intended to serve.

A vehicle completing its scheduled journey efficiently is one
achievement. A resident being able to reach an essential
destination is another.

The assessment of transport interventions therefore requires
indicators describing the opportunities available to residents,
rather than only the performance of vehicles or infrastructure.

This document presents an initial targeted narrative review. Its
purpose is to establish the conceptual foundations of the proof of
concept and identify relevant prior work.

It does not constitute a systematic review or establish the scientific
novelty of the project.

## Review procedure

The initial search covered English and Japanese publications on
transport accessibility, distributive equity, temporal accessibility,
rural public transport planning, and healthcare access.

Publisher records, institutional publications and J-STAGE were used
to identify relevant work. References in the Maibara case study
provided additional leads concerning Japanese timetable planning.

The review was initiated on 25 December 2026.

The references distinguish between abstract-level screening and
the examination of selected full-text sections. No study is treated
as independently replicated.

## The Japanese context

According to the Statistics Bureau of Japan, the provisional
population estimate for 1 December 2026 was 122.39 million.

The finalised estimate for 1 July 2026 placed the population aged
65 and over at 36.154 million, representing 29.5 percent of the
national population [1].

These figures establish the scale of the national demographic
context. They do not tell us where the population experiences
transport difficulties, how severe those difficulties are, or
which interventions might address them.

A national proportion is a useful starting point. Applying it
indiscriminately to every Japanese municipality would be a
rather less useful way of proceeding.

In March 2026, the Ministry of Land, Infrastructure, Transport and
Tourism reported approximately 2,500 transport gaps nationwide.
The ministry identified demographic change, the shortage of drivers
and changes in the location of essential services among the
factors affecting local public transport [2].

The institutional definition and geographical distribution of
these transport gaps require further examination before the
figure can be compared with model-derived accessibility indicators.

## Accessibility and transport performance

Geurs and van Wee [3] examine accessibility measures according
to their theoretical foundations, interpretation and information
requirements.

Their review supports the distinction between the performance of
a transport system and the opportunities that can be reached
through that system.

For Regional Mobility Optimizer, a reduction in vehicle travel
time will therefore be distinguished from an improvement in
residential access to essential services.

The initial analytical model will focus on location-based
accessibility. Individual mobility capabilities, preferences,
financial constraints and healthcare needs cannot be fully
represented through geographical information alone.

The selected indicators must balance scientific relevance,
interpretability and the limitations of available data.

## Temporal accessibility

Owen and Levinson [4] investigate public transport accessibility
using repeated departure-time calculations.

Their methodological approach illustrates why a single routing
query is insufficient to characterise a scheduled network.

A timetable that offers an excellent connection at eight in the
morning may offer very little to someone who needs to travel
three hours later. The infrastructure has not moved; the
opportunity to use it has.

For the proposed proof of concept, accessibility will be examined
over a defined set of departure times. The temporal sampling
resolution and aggregation procedure remain open design decisions.

The distribution of calculated access times will not be interpreted
as an observed distribution of passenger departure times.

The same timetable may provide substantially different opportunities
depending on when a resident needs to travel.

Scheduled travel times also describe planned service rather than
actual operational reliability.

## Equity and distributive evaluation

Pereira, Schwanen and Banister [5] examine the normative foundations
of transport equity and discuss the importance of minimum
accessibility standards and disadvantaged populations.

This literature supports examining the distribution of accessibility
alongside population-weighted aggregate indicators.

The initial project objectives will investigate total access time
weighted by population and the least favourable spatial outcomes.

Neither objective will be treated as a complete representation
of social welfare.

Demographic weighting, minimum service thresholds and the treatment
of inaccessible locations require explicit justification.

A numerical result cannot determine which distribution of
accessibility a public authority ought to consider acceptable.

Mathematics can reveal the consequences of a choice under
specified assumptions. It cannot confer democratic legitimacy
on that choice merely by expressing it to several decimal places.

## Prior Japanese research on timetable planning

Tanimoto, Maki and Kita [6] develop an accessibility measure for
rural public transport based on space-time constraints.

Their work identifies the limitations of assessing accessibility
without accounting for the possibilities of undertaking activities
under scheduled transport services.

Kishino and Kita [7] investigate the distribution of activity
opportunities as an evaluation criterion for rural bus schedules.

Kishino, Kita and Terazumi [8] propose a timetable planning method
that improves activity opportunities for a given service frequency.

Together, these studies establish that equitable accessibility
assessment and timetable optimisation in rural Japan are not new
research problems.

They also identify an important distinction between reaching a
destination and being able to undertake the intended activity
within the available time.

Regional Mobility Optimizer will investigate a more restricted
analytical problem initially. Its results must not be interpreted
as a complete representation of feasible daily activity patterns.

## Japanese case study: Maibara

Kiyohara and Yanagihara [9] compare accessibility before and after
a transport system modification in Maibara, Shiga Prefecture.

Their assessment uses geographical units of 100 metres and includes
access to commercial and medical facilities.

Walking assumptions and estimated waiting times form part of the
calculation procedure.

The authors also examine changes in facility locations separately
from changes in the transport network.

This separation is relevant to the proposed scenario design:
transport interventions should initially be compared while
holding the population and destination inventory constant.

The study reports improvements in modelled accessibility alongside
an increase in municipal financial expenditure.

These results demonstrate the importance of documenting resource
requirements as well as accessibility outcomes.

They do not establish that equivalent improvements are obtainable
under the resource constraints of the proposed proof of concept.

## Healthcare access and personal mobility

Takizawa et al. [10] describe experimental transport services
associated with a medical institution in rural Aichi Prefecture.

The study identifies the relevance of door-to-door services for
patients and families facing transport difficulties.

This constitutes a limitation of a model based exclusively on
walking and scheduled public transport.

The proposed engine will initially represent geographical and
scheduled travel opportunities. It will not establish whether an
individual can physically complete a journey, obtain an appointment
or receive the necessary medical care.

The inclusion of demand-responsive transport and specialised
patient transport remains outside the initial preferred scope.

## Implications for the proof of concept

The reviewed publications motivate an analytical framework that
represents both the spatial and temporal properties of transport.

The initial candidate measure is scheduled time to reach an
eligible essential-service destination from a residential origin,
subject to explicit walking and transport assumptions.

The final facility definition, departure window, spatial resolution
and accessibility indicators remain subject to problem formalisation
and data investigation.

Walking-only journeys should be considered where a destination
can be reached without boarding a public transport vehicle.

Inaccessible origin and departure-time combinations must be
distinguished from missing or invalid source data.

The analysis must separately examine population coverage,
travel-time distributions and the outcomes of disadvantaged
spatial units.

Where the timetable and facility information permit, return
journey feasibility should be examined separately. Arrival at
a destination alone does not demonstrate that the corresponding
activity is feasible.

The analytical scope will be restricted to documented hypothetical
interventions. Resource proxies must not be treated as actual
financial expenditure.

## Positioning and limitations of the review

The project does not claim to introduce accessibility assessment,
transport equity or rural bus timetable optimisation as new
scientific concepts.

The reviewed Japanese studies already address problems closely
related to those investigated here. Rediscovering an existing
research question under a new software project name would not
constitute a particularly convincing claim to scientific novelty.

Its intended contribution is an independent, reproducible
implementation and empirical investigation under explicitly
defined assumptions and constraints.

The current review is selective. The cited publications describe
different geographical contexts, analytical objectives and
transport systems.

Their numerical parameters cannot be transferred directly to
another territory without validation.

Healthcare-specific accessibility measures, competition for
medical services, population mobility characteristics, transport
network optimisation methods and the operational feasibility
of timetable interventions require additional investigation.

The scientific scope may be revised in response to that work or
to limitations identified in the data.

## References

[1] Statistics Bureau of Japan (2026). Population Estimates:
Final estimates for July 2026 and provisional estimates for
December 2026. Published 21 December 2026.
https://www.stat.go.jp/data/jinsui/pdf/202612.pdf
Access status: official statistical publication examined.

[2] Ministry of Land, Infrastructure, Transport and Tourism
(2026). Cabinet approval of the bill amending the Act on
Revitalisation and Rehabilitation of Local Public Transportation.
Official announcement, 10 March 2026.
https://www.mlit.go.jp/report/press/sogo12_hh_000505.html
Access status: official announcement examined.

[3] Geurs, K. T., and van Wee, B. (2004). Accessibility evaluation
of land-use and transport strategies: review and research directions.
Journal of Transport Geography, 12(2), 127-140.
https://doi.org/10.1016/j.jtrangeo.2003.10.005
Access status: abstract, introduction and available section excerpts
examined.

[4] Owen, A., and Levinson, D. M. (2015). Modeling the commute
mode share of transit using continuous accessibility to jobs.
Transportation Research Part A: Policy and Practice, 74, 110-122.
https://doi.org/10.1016/j.tra.2015.02.002
Access status: selected full-text methodological and discussion
sections examined.

[5] Pereira, R. H. M., Schwanen, T., and Banister, D. (2017).
Distributive justice and equity in transportation.
Transport Reviews, 37(2), 170-191.
https://doi.org/10.1080/01441647.2016.1257660
Access status: abstract and institutional publication record
examined. Detailed theoretical review remains pending.

[6] Tanimoto, K., Maki, S., and Kita, H. (2009).
Accessibility measure for public transportation planning in
rural areas. Doboku Gakkai Ronbunshuu D, 65(4), 544-553.
https://doi.org/10.2208/jscejd.65.544
Access status: abstract and selected full-text excerpts examined.

[7] Kishino, K., and Kita, H. (2010).
An evaluation index of bus diagram to equalize activity
opportunity. Sociotechnica, 7, 152-161.
https://doi.org/10.3392/sociotechnica.7.152
Access status: abstract and introductory full-text sections
examined.

[8] Kishino, K., Kita, H., and Terazumi, N. (2010).
A method to set bus diagram for maximizing opportunity of
activity. Infrastructure Planning Review, 27, 633-641.
https://doi.org/10.2208/journalip.27.633
Access status: selected full-text methodological sections examined.

[9] Kiyohara, A., and Yanagihara, T. (2021).
Effects of changes in transportation system on accessibility to
life-related facilities. Traffic Sciences, 51(2), 39-45.
https://doi.org/10.34398/kokaken.51.2_39
Access status: methodology, results and discussion sections
examined.
Bibliographic note: J-STAGE records publication in 2021, while
the article PDF displays 2020 in its volume header.

[10] Takizawa, Y., Sugiura, M., Shirai, Y., Goto, K., and
Hayakawa, T. (2014). Transportation service by medical
institution in mountainous areas.
Journal of the Japanese Association of Rural Medicine,
62(5), 745-749.
https://doi.org/10.2185/jjrm.62.745
Access status: abstract and bibliographic record examined.
