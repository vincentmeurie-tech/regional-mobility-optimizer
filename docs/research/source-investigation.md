# Data Source Investigation

## Purpose

This investigation examines whether Japanese institutional
and open data can support the accessibility experiment
defined in the Phase 1 scientific framework.

The initial source discovery was conducted on
26 December 2026.

Sources identified in this document remain candidates
until their content, coverage, interpretation and use
conditions have been examined.

The presence of an institutional publication does not
establish the adequacy of the corresponding dataset.

A download link establishes that a file may be obtainable.
The rather more interesting questions concern what the file
actually contains, what it omits and what its contents allow
us to conclude.

The following investigation preserves the chronology of source
discovery, acquisition, qualification and territory selection.
Earlier unresolved decisions are recorded as they stood at
the relevant stage of the investigation.

## Population and geography

### SRC-001: Population mesh statistics

Producer: Statistics Bureau of Japan.

Distribution platform: e-Stat.

Candidate dataset: 2020 Population Census, population
and household statistics, 500-metre geographical mesh,
JGD2011.

The official variable definition document identifies
table T001141 and provides the following relevant fields.

| Field | Meaning |
| --- | --- |
| T001141001 | Total population |
| T001141010 | Population aged 15 to 64 |
| T001141019 | Population aged 65 and over |
| T001141022 | Population aged 75 and over |
| T001141025 | Population aged 85 and over |
| T001141034 | Total households |

Source documentation:

https://www.e-stat.go.jp/help/data-definition-information/downloaddata/T001141.pdf

The field definitions have been identified from official
documentation. The corresponding geographical data
have not yet been acquired or independently validated
for this project.

Population suppression, missing-value conventions,
mesh geometry and administrative allocation remain
subject to investigation.

The population reference date must remain distinct
from the adopted transport service date.

### SRC-002: Administrative boundaries

Producer: Ministry of Land, Infrastructure, Transport
and Tourism.

Dataset: National Land Numerical Information,
administrative boundaries, N03.

https://nlftp.mlit.go.jp/ksj/gml/datalist/KsjTmplt-N03-2025.html

https://nlftp.mlit.go.jp/ksj/gml/datalist/KsjTmplt-N03-2026.html

Several historical reference years are available.

Selection of a boundary reference year must account for
compatibility with the population statistics and the
adopted study-area definition.

The residential study boundary shall not automatically
restrict the transport network or destination inventory.

## Healthcare facilities

### SRC-003: Geographical healthcare inventory

Producer: Ministry of Land, Infrastructure, Transport
and Tourism.

Dataset: National Land Numerical Information,
medical institutions, P04.

https://nlftp.mlit.go.jp/ksj/gml/datalist/KsjTmplt-P04-2020.html

The identified publication describes a 2020 dataset.

Its geographical information and facility
classification are relevant to destination construction.

Facility closures, relocations and changes of service
classification after the reference year require
additional examination.

The dataset has not yet been adopted.

### SRC-004: Medical information network

Producer: Ministry of Health, Labour and Welfare.

Source: Medical Information Network, NABII.

https://www.mhlw.go.jp/stf/seisakunitsuite/bunya/kenkou_iryou/iryou/newpage_43373.html

The ministry publishes a subset of medical institution
information as open data.

A snapshot dated 1 December 2025 has been identified
through the e-Gov data portal.

https://data.e-gov.go.jp/data/ja/dataset/iryou_teikyouseido_mhlw/resource/af88450b-049c-4deb-8dc9-327312d877e1

The investigation shall compare available versions,
facility identifiers, classifications, geographical
information and compatibility with P04.

A facility appearing in an institutional inventory
does not establish that treatment can be obtained.

## Scheduled public transport

### SRC-005: GTFS-JP specification and distribution

The Ministry of Land, Infrastructure, Transport and
Tourism maintains documentation for the Japanese
adaptation of the GTFS transport data specification.

https://www.mlit.go.jp/sogoseisaku/transport/sosei_transport_tk_000067.html

The national GTFS Data Repository provides a
distribution mechanism for data published by transport
operators and local authorities.

https://gtfs-data.jp/

GTFS documentation:

https://gtfs.org/documentation/overview/

The source-specific interpretation of identifiers,
service calendars, scheduled times, boarding rules,
transfers and optional extensions remains to be verified.

A feed may represent only part of the transport
services available in a territory.

The repository's aggregated inventory must not be
treated as a complete national transport network.

## Pedestrian connectivity

### SRC-006: OpenStreetMap

OpenStreetMap is a candidate source for pedestrian
network information.

https://www.openstreetmap.org/copyright

Its database is subject to the Open Database License.

Applicable attribution and database redistribution
conditions must be assessed before adoption.

Pedestrian completeness, access restrictions,
network topology and spatial associations require
territory-specific investigation.

No pedestrian routing dependency or extraction
procedure is selected at this stage.

## Candidate territory screening

### TC-001: Maniwa

Prefecture: Okayama.

The municipal authority publishes GTFS-JP information
for the main routes of its Maniwakun community
transport service.

Official publication:

https://www.city.maniwa.lg.jp/soshiki/12/25737.html

Candidate feed endpoint:

https://api.gtfs-data.jp/v2/organizations/maniwacity/feeds/maniwakun/files/feed.zip?rid=current

Discovery record:

https://mobilitydatabase.org/feeds/gtfs/jbda-maniwacity-maniwakun

The municipal publication explicitly limits the
identified dataset to three main routes.

The completeness of the remaining scheduled network
and the relevance of other transport services require
additional investigation.

No conclusion concerning residential transport
inaccessibility may be drawn from this feed alone.

### TC-002: Matsumoto

Prefecture: Nagano.

The municipality publishes community bus and related
transport information in GTFS-JP format.

Official publication:

https://www.city.matsumoto.nagano.jp/soshiki/222/88191.html

The municipal publication identifies a CC BY 4.0
licence for its published bus information data,
subject to the applicable municipal terms.

Two candidate feeds have been identified.

Station and bus terminal services:

https://api.gtfs-data.jp/v2/organizations/matsumotocity/feeds/guruttomatsumotobus1/files/feed.zip?rid=current

Regional connection services:

https://api.gtfs-data.jp/v2/organizations/matsumotocity/feeds/guruttomatsumotobus2/files/feed.zip?rid=current

Discovery records:

https://mobilitydatabase.org/feeds/gtfs/jbda-matsumotocity-guruttomatsumotobus1

https://mobilitydatabase.org/feeds/gtfs/jbda-matsumotocity-guruttomatsumotobus2

The relationship between these feeds, other bus
services and scheduled rail connections requires
investigation.

Possible overlap between published feeds must not
produce duplicate effective transport services.

### TC-003: Kamishihoro

Prefecture: Hokkaido.

Two municipal transport feeds have been identified
through public transport data catalogues.

Community bus services:

https://api.gtfs-data.jp/v2/organizations/kamishihorotown/feeds/kamishihoro/files/feed.zip?rid=current

Autonomous bus services:

https://api.gtfs-data.jp/v2/organizations/kamishihorotown/feeds/kamishihoro-self-bus/files/feed.zip?rid=current

Discovery records:

https://mobilitydatabase.org/feeds/gtfs/jbda-kamishihorotown-kamishihoro

https://mobilitydatabase.org/feeds/gtfs/jbda-kamishihorotown-kamishihoro-self-bus

The available feed versions and their effective
service periods must be established through
acquisition and calendar inspection.

Additional regional services and access to eligible
healthcare destinations outside the municipality
require examination.

## Territory selection conditions

The following conditions shall guide the comparison
of candidate areas:

- Demographic relevance to the research question.
- Adequacy of scheduled transport coverage.
- Availability of compatible population statistics.
- Identifiable healthcare destination inventory.
- Feasibility of pedestrian network representation.
- Legally reusable analytical inputs.
- Suitable local computational workload.

The number of published routes is not a sufficient
measure of transport coverage.

At this preliminary screening stage, no candidate territory had been selected.

## Acquisition and provenance

Initial candidate archives shall be acquired for
inspection and retained outside the Git repository.

Each acquisition shall identify the requested source
URL, acquisition time, byte size and SHA-256 hash.

Current-feed URLs may return different archive
content at different acquisition times.

A URL identifies where a file may be retrieved, not necessarily
which version of that file was used in an earlier calculation.

The acquired archive must therefore remain distinct
from its mutable download URL.

Acquisition success does not establish source
completeness, valid timetable semantics or approval
for empirical analysis.

Source licences and redistribution terms shall be
verified before dataset adoption or redistribution.

## Outstanding investigation

The next stage shall examine the actual transport
archives, including their internal files, service
calendars, identifier relationships and supported
transport features.

The observed datasets shall then be compared with
published operator and municipal service inventories.

This investigation remains preliminary.

No empirical accessibility calculation or timetable
intervention evaluation has been performed.

## Preliminary GTFS structural inspection

Inspection date: 26 December 2026.

The acquisition and inspection exercise was designed to establish whether the candidate archives contain sufficiently coherent scheduled transport records for further source investigation. It was not designed to establish network completeness, operational reliability or empirical accessibility.

### Acquisition and provenance

Four of the five candidate feeds were acquired and profiled. The Kamishihoro autonomous bus feed could not be acquired from the requested endpoint because the server returned HTTP 404. This observation does not establish that the service was withdrawn or that its data are unavailable from another institutional source.

- Acquisition snapshot: `20261226T155657044Z`.
- Inspection revision: `2`.
- Acquisition manifest SHA-256: `b4e810b0cfbd4e6284294701acdac9eaf443e28bd228ef0c9dc1824aff019962`.
- Original inspection SHA-256: `c4e53ccf8399dfbb608d26df2360b97a396f41f2a925c8afdc5579be6a95bc59`.
- Revised inspection SHA-256: `10da67c4c496323b3d6029b71c2d9078bedd47d8f2aa941b0f7463c09e36f3ed`.
- Inspector Git blob: `34daa4629f2cf727fc77f2d8735503b1b6a5e847`.
- Synthetic tests Git blob: `e9c359af71cbf0fd3948b6b3397dca3d54bbb471`.

The acquisition manifest, source archives and generated reports remain outside the repository. The original inspection report was preserved when the revised report was generated.

| Feed | Status | Archive SHA-256 |
| --- | --- | --- |
| maniwa-maniwakun | PROFILED | `804546f21e2bc17058df8f486762109a5bec7f27610687b5349645dd3bbfb564` |
| matsumoto-station | PROFILED | `99f883aa7e1ca31835c10d8f30e493943594954869ded11484813bbed1dfce07` |
| matsumoto-regional | PROFILED | `c62b5a620919cf7c8f09bfa2da24b76c10f4106e184cbd5d641be03e2c241042` |
| kamishihoro-community | PROFILED | `0d103ef1423dcab3a5b01f74aea22d8d4ecab50299390c318d65ca56f6f7ac01` |
| kamishihoro-autonomous | NOT_INSPECTED | Not acquired |

### Structural measurements

| Feed | Routes | Trip definitions | Stop records | Stop occurrences |
| --- | ---: | ---: | ---: | ---: |
| maniwa-maniwakun | 3 | 33 | 337 | 1921 |
| matsumoto-station | 17 | 588 | 462 | 15538 |
| matsumoto-regional | 17 | 360 | 561 | 8242 |
| kamishihoro-community | 1 | 5 | 30 | 228 |
| Raw total | 38 | 986 | 1390 | 25929 |

These totals are sums across source namespaces. They are not deduplicated counts of physical stops, distinct transport services or vehicle departures.

The inspected tables contained no detected empty or duplicate keys within the checked key definitions, no detected unknown route, trip or stop references, and no trip definitions without stop-time records. All profiled route records declared `route_type=3`. The fixed-schedule checks detected no missing or invalid time values, invalid numeric sequences, duplicate numeric sequences or chronological inversions.

The revised diagnostics also found no trips referencing services defined exclusively by removal exceptions and no incomplete chronology checks among the inspected stop occurrences.

### Repeated stop visits and identifier namespaces

| Feed | Trip definitions | Trips with repeated stop visits |
| --- | ---: | ---: |
| maniwa-maniwakun | 33 | 2 |
| matsumoto-station | 588 | 0 |
| matsumoto-regional | 360 | 90 |
| kamishihoro-community | 5 | 5 |

Among the 986 trip definitions, 97 contain at least one repeated stop visit. This observation supports the distinction between physical stops and ordered stop occurrences in the domain model.

A repeated stop identifier within a trip is not a duplicate occurrence when its sequence identifies a different visit. A bus following a loop may legitimately return to a stop from which it previously departed. A data-cleaning procedure that removes the second visit as a duplicate would make the timetable rather tidier and considerably less accurate.

The two Matsumoto feeds share 14 route identifier strings and 225 stop identifier strings, but no trip identifier strings.

There is nothing particularly surprising about two source systems choosing the same identifier. Treating that coincidence as proof of physical entity equivalence would be a considerably more consequential assumption.

These intersections are not evidence of physical entity equivalence or duplicated services. Source namespaces must be preserved until entity reconciliation has been justified.

### Declared calendar extents and exploratory date probes

| Feed | Declared start | Declared end | Active trip definitions, 2026-12-28 | Active trip definitions, 2027-01-12 |
| --- | --- | --- | ---: | ---: |
| maniwa-maniwakun | 2026-04-01 | 2027-03-31 | 32 | 32 |
| matsumoto-station | 2026-08-01 | 2028-03-31 | 357 | 357 |
| matsumoto-regional | 2026-08-01 | 2028-03-31 | 254 | 249 |
| kamishihoro-community | 2025-12-01 | 2027-03-31 | 0 | 5 |

The date extents include regular calendar boundaries and declared calendar exceptions. They do not establish continuous service throughout the intervals. The two dates are exploratory probes, not selected experiment dates. The computed counts do not constitute observations of actual vehicle departures.

The Kamishihoro community feed has no active trip definitions on the first probe and five on the second. Its underlying calendar conditions require examination before the difference can be attributed to a specific operational cause.

No scheduled time value at or beyond 24 hours was observed in the four inspected feeds. This does not justify removing extended service-day times from the domain model.

### Verification and remaining limitations

The exploratory inspector uses the Python standard library. Thirteen synthetic tests passed locally on 26 December 2026, covering extended times, invalid and missing times, numeric sequence collisions, repeated stop visits, unordered input, chronology violations and calendar exceptions.

The second inspection used the original acquisition snapshot. Comparable results remained unchanged after the diagnostic corrections. The original report and acquisition manifest were preserved.

The exercise does not establish full GTFS compliance. In particular, optional transport semantics, geographic consistency, walking connectivity, service coverage, destination eligibility and reuse conditions remain to be qualified. Chronological consistency alone does not establish routing eligibility.

At the end of this structural inspection, no pilot territory had yet been selected. The subsequent investigation needed to establish how the published feeds related to the actual scheduled transport networks and whether population, healthcare and walking data could support a common analytical scope. No empirical accessibility or optimisation result was established.

## Further source qualification

The investigations conducted on 26 December 2026 extended the structural screening to transport coverage, population geography, healthcare destinations and pedestrian infrastructure. Their purpose was to determine whether the available sources could support a common experimental scope. None of these investigations establishes empirical accessibility.

### Transport coverage and source namespaces

The transport coverage inventory confirmed that the four acquired GTFS feeds describe scheduled bus services without a frequencies table. Each contains an empty transfers table. Transfer feasibility must therefore be established separately rather than inferred from the presence of published transfer records.

Boarding and alighting restrictions are present in the stop-time records. The routing model must distinguish the ability to remain on a vehicle from the ability to board or leave it at a particular occurrence.

The Matsumoto station and regional feeds share 14 route identifier strings and 225 stop identifier strings. All 14 shared route identifiers have different route names. All 225 shared stop identifiers have different recorded names and coordinates. The regional feed also contains a trailing tab in its agency identifier.

These observations rule out using unqualified identifier equality as a reconciliation procedure. Source identifiers must be retained without destructive normalisation. A common physical stop representation, where justified, must retain links to the original source records.

The Kamishihoro community bus calendar declares regular service on Tuesdays, Wednesdays and Fridays. This explains the difference between the two exploratory date probes without requiring a calendar exception. The unavailable autonomous bus feed remains an unresolved coverage limitation.

The published feeds have not been established as complete representations of their respective transport networks. Services absent from the acquired archives must not be interpreted as nonexistent.

### Population and administrative geography

The 2020 census mesh tables and the 2020 MLIT N03 administrative boundary archives were acquired for Hokkaido, Nagano and Okayama. The initial acquisition attempt was unsuccessful. A targeted recovery obtained all six candidate archives while preserving the original acquisition manifest.

The acquired population tables use nine-digit mesh identifiers and contain the selected total population and age-group fields. The complete population tables required CP932 decoding, despite the initial header screening accepting UTF-8.

| Prefecture | Mesh records | Age-suppressed records | Aggregation receiver records |
| --- | ---: | ---: | ---: |
| Hokkaido | 40609 | 20248 | 9337 |
| Nagano | 13755 | 2912 | 2065 |
| Okayama | 12613 | 3218 | 2224 |
| Total | 66977 | 26378 | 13626 |

No empty, structurally invalid or duplicate mesh identifier was detected within the inspected prefecture tables. No cross-prefecture identifier overlap was observed among those three tables.

The confidentiality linkage inspection verified 13626 reciprocal groups involving 26378 suppressed meshes. The protected age-group fields were retained as nonnumeric source values rather than interpreted as zeros.

The original row-wise age consistency check reported 3377 cases in which the recorded population aged 65 or older exceeded the recorded total population. All detected cases occurred on aggregation receiver records. The pattern is consistent with different aggregation scopes for the published fields and cannot be interpreted as a simple individual-mesh population inconsistency. Protected values have not been reconstructed or redistributed.

The administrative boundary investigation identified the candidate municipalities by both their recorded names and codes.

| Municipality | Code | Center-inside meshes | Fully contained meshes | Partial intersections |
| --- | --- | ---: | ---: | ---: |
| Kamishihoro | 01633 | 164 | 157 | 12 |
| Matsumoto | 20202 | 854 | 805 | 102 |
| Maniwa | 33214 | 984 | 948 | 63 |

The three selected municipal polygons passed the Shapely geometry validity check without repair. Their source coordinate reference system declarations refer to JGD2011, EPSG:6668.

The mesh coordinates were derived from the standard grid coding convention. They have not yet been compared independently with institutional mesh geometries.

| Municipality | Raw population sum, center inside | Raw population sum, fully contained |
| --- | ---: | ---: |
| Kamishihoro | 4782 | 4740 |
| Matsumoto | 241475 | 232837 |
| Maniwa | 42747 | 42265 |

These are descriptive sums under two different spatial inclusion rules, not qualified municipal population estimates. Boundary allocation remains unresolved. The prefecture tables must not be assumed to contain all population contributions to a mesh extending across a prefectural boundary.

The 2020 demographic reference year also differs from the 2026 and 2027 transport reference periods. The experimental interpretation must retain this temporal distinction.

### Healthcare destination sources

Six healthcare source artifacts were acquired and screened: the national 2020 MLIT P04 archive, four MHLW facility and specialty-hours archives dated 1 December 2026, and the MHLW data dictionary.

The recent MHLW facility tables contain 7726 hospital records and 81048 clinic records. No empty or duplicate facility identifier was detected within either table, and no identifier overlap was detected between the two tables.

The associated specialty-hours tables contain 251862 hospital records and 676929 clinic records. No unknown facility reference was detected. Every inspected facility identifier has at least one associated schedule record.

The initial municipality selection returned no facilities because the source municipality field contains three characters rather than a complete five-character municipality code. The revised inspection concatenated the two-character prefecture code with the three-character municipality code. National profiling results remained unchanged.

| Municipality | Hospitals | Clinics | Facilities with numeric nonzero coordinates in range | Facilities with an ascending consultation-time pair |
| --- | ---: | ---: | ---: | ---: |
| Kamishihoro | 0 | 2 | 2 | 2 |
| Matsumoto | 16 | 180 | 179 | 192 |
| Maniwa | 6 | 26 | 32 | 32 |

All 230 municipality-matched facility records also contain the expected municipal name in their recorded addresses. This provides corroborating evidence for the composite identifier convention, but does not independently establish spatial accuracy.

Seventeen Matsumoto clinic records have zero coordinate values. Their locations cannot be inferred from those values, and they must not be silently removed from coverage assessments.

The schedule tables contain empty, ascending, equal and reversed time pairs. Their clinical and temporal semantics require further qualification. The presence of an ascending pair does not establish appointment availability, acceptance of new patients or eligibility for a particular healthcare service.

The historical P04 archive remains available as a separate source. No cross-source facility reconciliation has been performed.

Facilities outside the origin municipality may remain valid destinations. Administrative boundaries must not be treated as automatic restrictions on healthcare access.

### Pedestrian infrastructure sources

Three regional OpenStreetMap extracts were acquired from Geofabrik. All downloads matched their available provider MD5 checksums and were assigned local SHA-256 fingerprints.

The three PBF headers report the same replication timestamp, 25 December 2026 at 21:21:35 UTC.

| Extract | Bytes | SHA-256 |
| --- | ---: | --- |
| Hokkaido | 190595633 | `fdcc649040209e9740f78fb19463613b140feb8d13c30182848e4d85a610f268` |
| Chubu | 526316297 | `0fa91a767e635021077a10c7097bc925b66a304856c6a4cd5542c0503adc6067` |
| Chugoku | 240188684 | `f841312f44bf18f7b337ccb7ca70f56ef766b687ca0ed89549fe570d764e65a9` |

The screening traversed 123058957 regional node records and detected no invalid node location. The combined download size was 957100614 bytes.

The spatial screening used the candidate municipality bounding boxes expanded by 0.03 degrees in each coordinate direction. These envelopes are exploratory and do not define a maximum walking distance or a validated routing boundary.

| Municipality | Nodes in envelope | Highway-tagged ways with a node in envelope | Highway segments with both endpoints in envelope |
| --- | ---: | ---: | ---: |
| Kamishihoro | 314214 | 4210 | 79097 |
| Matsumoto | 2010907 | 70031 | 508277 |
| Maniwa | 532246 | 18451 | 253625 |

The inspection counted ordered node pairs rather than constructing routing edges. It did not establish connectivity or pedestrian permission. A way crossing an envelope without an internal node may have been omitted.

| Municipality | Footway records | Path records | Steps records | Ways explicitly tagged foot=no |
| --- | ---: | ---: | ---: | ---: |
| Kamishihoro | 78 | 246 | 5 | 0 |
| Matsumoto | 6469 | 4842 | 496 | 431 |
| Maniwa | 192 | 2588 | 49 | 463 |

Explicit pedestrian permission is sparsely recorded. The foot attribute is absent from 4184 of 4210 highway-tagged ways in Kamishihoro, 69187 of 70031 in Matsumoto, and 17913 of 18451 in Maniwa.

The absence of a sidewalk or pedestrian access attribute does not establish the absence of infrastructure or permission. Future graph construction must apply documented access rules and retain the distinction between explicit restrictions, inferred defaults and unresolved conditions.

Only four screened highway-tagged ways contain a wheelchair attribute, all within the Matsumoto envelope. General pedestrian accessibility must therefore not be presented as verified wheelchair accessibility.

The source extracts are retained separately from the repository. OpenStreetMap attribution and its ODbL reuse conditions must be respected in subsequent data products.

Source: OpenStreetMap contributors, regional extracts distributed by Geofabrik.

- https://www.openstreetmap.org/copyright
- https://download.geofabrik.de/asia/japan.html

### Investigation provenance

The following reviewed reports and source snapshots are retained outside the repository. Their hashes identify the artifacts used to prepare this investigation.

| Investigation | Snapshot or analysis identifier | Report SHA-256 |
| --- | --- | --- |
| Transport coverage | `20261226T155657044Z` | `39935cf5cb824822be67b480ba423726ea25d1ecc24df4cbdb58e317884738db` |
| Population and geography | `profiling-20261226T203636677Z` | `5846917c49ff29c07f6ea1541ded4ef6bc5e72ab7390759329de6bde27fb57e3` |
| Spatial qualification | `spatial-20261226T204147448Z` | `3295dba162f9c1b6e4a64077b8a31c40f9753f44da430d573b72fc22747e2889` |
| Healthcare reconciliation | `municipality-reconciliation-20261226T220904615Z` | `209d6d23729c4d61121bab78ccba035c90b050ed153bd0b08389606398763bc9` |
| Pedestrian screening | `20261226T221920027Z` | `d0fa9119f3a70a52bf2fe334bd8c61c0f786463122e498a23d0c09c03beb41cd` |

The exploratory procedures used Python 3.13.17. Spatial qualification used NumPy 2.2.6, Shapely 2.1.2 and GEOS 3.13.1. Pedestrian source screening used PyOsmium 4.4.0 in a separate environment.

These dependencies were introduced for local investigation. They do not constitute production engine dependencies or decisions about the C# implementation.

### Implications for pilot selection

Kamishihoro provides a small scheduled network and few identified healthcare destinations, but the missing autonomous bus feed creates a significant unresolved coverage question.

Maniwa provides a geographically dispersed candidate population, multiple healthcare destinations and a manageable acquired timetable. The representativeness of its three acquired routes remains an unresolved condition.

Matsumoto provides the largest acquired timetable and healthcare destination inventory, together with a more varied set of routing and source reconciliation cases. Its larger data volume and source namespace collisions increase the preparation requirements.

These differences inform pilot selection but do not establish which municipality has the best transport accessibility.

A larger timetable provides more material for examining the operation of an analytical engine. It does not necessarily provide more useful transport opportunities to the population.

Neither raw source size nor the number of published services is a measure of population-weighted accessibility.

The remaining decision concerns the suitability of an explicitly bounded experimental network. It requires a justified transport scope, qualified origin and destination representations, pedestrian connection rules and documented temporal assumptions.

At this stage, no pilot territory, empirical experiment date or eligible healthcare destination set had yet been selected. No timetable intervention, pedestrian routing graph or empirical accessibility result had been produced. The territory selection decision is recorded in the following section.

## Pilot territory selection

Decision date: 27 December 2026.

Matsumoto, Nagano Prefecture, municipality code `20202`, is selected as the initial development and experimental territory.

The selection is based on the availability of complementary source types, the richness of the acquired scheduled transport records, the diversity of potential healthcare destinations and the institutional relevance of the research question. It is not based on an empirical accessibility ranking.

### Institutional context and transport coverage

Matsumoto introduced a reorganised bus service in 2023, with the municipality taking a greater role in network design and service provision. Its published transport policy addresses the maintenance, efficiency and usability of regional public transport.

The municipality publishes GTFS-JP data through the GTFS Data Repository. Its official open-data page identifies CC BY 4.0 as the applicable licence, subject to the municipal terms of use.

A manual comparison performed on 27 December 2026 compared the route names in the acquired GTFS coverage inventory with the categories and route listings published by Matsumoto City.

| Published service category | Listed routes | Corresponding acquired GTFS route records |
| --- | ---: | ---: |
| Regular bus routes | 22 | 22 |
| Community bus routes | 5 | 5 |
| Municipal bus routes | 2 | 2 |
| Locally operated community routes | 5 | 5 |
| Total within the compared scope | 34 | 34 |

All 34 acquired route records have corresponding route names in those published categories. This provides evidence that the two acquired feeds describe an identifiable scheduled bus network.

The comparison was performed at route-name level. It does not establish exact equivalence between individual published timetables, stop sequences, route variants or operating dates. It also does not establish complete coverage of the local transport system.

The municipality separately identifies railway services, demand-responsive transport and shared taxi services. These transport alternatives are outside the initial experimental network.

The municipality also identifies everyday mobility, including healthcare journeys for older residents, as a purpose of its demand-responsive transport provision. This supports the institutional relevance of investigating healthcare accessibility, without establishing that the proposed model represents that service.

Institutional references consulted on 27 December 2026:

- Matsumoto City, GTFS-JP bus information data: https://www.city.matsumoto.nagano.jp/soshiki/222/88191.html
- Matsumoto City, bus network maps and timetables, page updated 24 December 2026: https://www.city.matsumoto.nagano.jp/soshiki/222/3237.html
- Matsumoto City, Gurutto Matsumoto bus service: https://www.city.matsumoto.nagano.jp/soshiki/222/50194.html
- Matsumoto City, fare policy and route categories: https://www.city.matsumoto.nagano.jp/soshiki/222/181726.html
- Matsumoto City, public transport plans: https://www.city.matsumoto.nagano.jp/soshiki/222/50181.html
- Matsumoto City, public feedback and municipal responses: https://www.city.matsumoto.nagano.jp/site/yokosomayorsoffice/171585.html

### Comparative rationale

Kamishihoro remains relevant for studying very limited scheduled transport provision. However, the failure to acquire its second candidate feed and the small healthcare destination inventory restrict the initial experiment.

Maniwa remains relevant for studying geographically dispersed populations and less intensive scheduled services. The three acquired routes provide a comparatively manageable dataset, but their representativeness of the broader transport network remains unresolved.

Matsumoto combines a larger scheduled transport inventory with multiple service calendars, repeated stop visits, cross-feed identifier collisions and a larger healthcare destination inventory. These characteristics provide a wider range of cases for developing and verifying the analytical engine.

The greater preparation cost is accepted because it addresses difficulties that a general regional mobility model must be able to represent. The production architecture must not depend on Matsumoto-specific identifiers, file layouts or source anomalies.

Kamishihoro and Maniwa are retained as candidates for subsequent transferability experiments. Their analytical suitability has not been rejected.

### Initial analytical scope

The initial origin territory is the municipality of Matsumoto. The eventual population representation remains subject to mesh geography and confidentiality qualification.

The initial scheduled transport network consists of the two acquired Matsumoto GTFS feeds, identified in the acquisition inventory as `matsumoto-station` and `matsumoto-regional`. Source namespaces and ordered stop occurrences must be preserved.

The initial pedestrian infrastructure source is the acquired Chubu OpenStreetMap extract dated 25 December 2026. Network extraction, access rules, topology verification and origin and destination connections remain to be implemented.

The initial healthcare inventory is the acquired MHLW hospital and clinic data dated 1 December 2026. Destination eligibility and consultation-time semantics remain to be established.

Administrative origin boundaries are not automatic routing boundaries. Transport services, pedestrian paths and eligible destinations outside the municipality may be relevant to the experiment.

The following matters remain outside the initial model scope:

- Railway journeys.
- Demand-responsive transport.
- Shared and individual taxi journeys.
- Private car journeys.
- Real-time operational reliability.
- Verified wheelchair accessibility.
- Healthcare capacity and appointment availability.

These exclusions limit the interpretation of the results. A destination that is unreachable within the modelled network is not necessarily unreachable in the actual transport system.

### Conditions before empirical experimentation

Territory selection does not establish empirical data validity.

Choosing the most suitable place in which to undertake an
investigation is not equivalent to establishing that the
investigation has already succeeded.

Before an empirical experiment is accepted, the following conditions must be addressed:

- Temporal validity of the selected scheduled services.
- Reconciliation of source namespaces and physical stop representations.
- Independent verification of relevant mesh geography.
- Explicit treatment of age-group confidentiality and aggregation.
- Definition of eligible healthcare destinations.
- Documented pedestrian access and connectivity rules.
- Consistent coordinate reference system handling.
- Independent numerical verification of the routing and accessibility calculations.
- Explicit interpretation of excluded transport modes and missing source records.

The transport reference date, departure-time scenarios, healthcare eligibility rules and walking parameters remain undecided.

Matsumoto is the selected development pilot. No empirical accessibility or optimisation result is established.
