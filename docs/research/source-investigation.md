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

No candidate territory has been selected.

## Acquisition and provenance

Initial candidate archives shall be acquired for
inspection and retained outside the Git repository.

Each acquisition shall identify the requested source
URL, acquisition time, byte size and SHA-256 hash.

Current-feed URLs may return different archive
content at different acquisition times.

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
