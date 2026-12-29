# Scheduled GTFS ingestion: cross-validation

## When two programs agree

There is something rather reassuring about a green test suite.
Unfortunately, the colour of the terminal has yet to become a
reliable measure of the accuracy of a mathematical representation
of the world.

Before this investigation, the scheduled trip reader and its
underlying components had passed 190 synthetic C# tests. These
tests establish that the implementation behaves as expected under
specified conditions. Whether those conditions have been assembled
correctly when confronted with an actual transport timetable is
another matter.

The reader was consequently compared with a separate implementation
in Python, using two real GTFS archives from Matsumoto.

Both programs read the original source tables. Neither uses the
other's reconstructed timetable to establish what the expected
result should be. Their outputs are subsequently compared at the
level of individual dated trips and ordered stop occurrences.

Agreement between two implementations is evidence of consistency.
It is not a certificate issued by reality.

## What was actually in the archives?

The investigation uses two GTFS archives retained during the
Phase 2 data source investigation on 26 December 2026.

Snapshot identifier: `20261226T155657044Z`.

| Archive | SHA-256 |
| --- | --- |
| `matsumoto-station.zip` | `99F883AA7E1CA31835C10D8F30E493943594954869DED11484813BBED1DFCE07` |
| `matsumoto-regional.zip` | `C62B5A620919CF7C8F09BFA2DA24B76C10F4106E184CBD5D641BE03E2C241042` |

The two archives contain the following source records.

| Feed | Routes | Stop records | Trip definitions | Stop occurrences |
| --- | ---: | ---: | ---: | ---: |
| matsumoto-station | 17 | 462 | 588 | 15,538 |
| matsumoto-regional | 17 | 561 | 360 | 8,242 |

Adding the contents of the two stop tables yields 1,023 records.
It would be convenient if this also yielded the number of physical
bus stops in the investigated area. It does not.

Two transport operators may use the same number to identify a stop.
This is hardly sufficient evidence that their buses stop at the
same place. Computers, unfortunately, are perfectly capable of being
persuaded otherwise.

The implementation therefore preserves the namespace of each feed.
Establishing whether two source identifiers represent the same
physical infrastructure requires a separate investigation.

The original archives and the derived timetable exports are retained
outside this repository. Reproducing the investigation requires
access to the corresponding source snapshot; running the synthetic
tests does not.

## What is being compared?

The C# validation probe invokes the production service calendar and
scheduled trip reader for a given feed and service date.

The Python program reconstructs the corresponding timetable from
the GTFS tables using a separate implementation.

The comparison concerns the identities of active services, dated
trip instances, ordered stop occurrences, arrival and departure
times, and the passenger boarding and alighting permissions
represented by the domain model.

Two JSON documents need not be byte-for-byte identical to describe
the same timetable. Conversely, two documents containing the same
number of trips need not describe the same timetable at all.

It is the represented transport events, rather than the cosmetics
of their serialization, that must agree.

## Results

The initial cross-validation was completed on 29 December 2026.

All four cases were subsequently reproduced on the same day
using the portable validation tools prepared for the repository.

The reproduced C# outputs and Python reference outputs retain
their respective SHA-256 hashes from the initial validation.
This establishes byte-level repeatability for those eight
timetable exports under the investigated execution conditions.

The consolidation also passed 190 C# tests, 13 Python
regression tests and seven CLI functional tests.

Repeatability does not make an interpretation correct by
definition. It does, however, allow that interpretation to be
examined without first having to reconstruct the circumstances
under which it was obtained.

| Feed | Service date | Active service IDs | Trips | Occurrences | Divergences |
| --- | --- | ---: | ---: | ---: | ---: |
| matsumoto-station | 2026-12-28 | 3 | 357 | 9,314 | 0 |
| matsumoto-station | 2027-01-12 | 3 | 357 | 9,314 | 0 |
| matsumoto-regional | 2026-12-28 | 15 | 254 | 5,777 | 0 |
| matsumoto-regional | 2027-01-12 | 14 | 249 | 5,612 | 0 |
| Total | Four cases | | 1,217 | 30,017 | 0 |

Across the four cases, the two implementations agree on 1,217 dated
trip instances and 30,017 dated stop occurrences.

These are accumulated observations across two feeds and two service
dates, not counts of unique vehicles, passengers or journeys
actually undertaken.

The regional feed provides a useful illustration of why a timetable
cannot simply be represented as a collection of distinct stops.
On each investigated date, 53 active trips contain repeated stop
identifiers. A vehicle is evidently entitled to visit the same place
twice, even if a database designed in haste might take exception
to the idea.

The five-trip difference between the two regional service dates
also illustrates why a timetable cannot be treated as an invariant
description of a transport network. The calendar is part of the
network's temporal structure, not an administrative appendix to it.

The station feed yields identical aggregate counts on both dates.
This observation alone does not establish that the individual trip
sets are identical.

### Validation provenance

Original validation manifest SHA-256:

`608435E813E58CBA15B3AA23DD429665ED19DF8F79417539610D873EF824F3A6`

Scheduled trip reader SHA-256 at the time of validation:

`6D6211874A13ED94FC99F48ACC6B130F875628A38D5431B020E1A262DBE8A8C9`

The subsequent consolidation manifest has SHA-256:

`7FAFFD64ACD7258E0EC3333EC6BCE54C531F1B779B7681A4AC507953BDAF5C82`

These hashes identify the historical validation evidence and
implementation examined during Phase 3.1.B. They are provenance
records, not assertions about the identity of every future
revision of this repository.

## Reproducing the investigation

The validation programs are located in `scripts/research/gtfs-ingestion`.

The C# probe requires the repository's .NET SDK. The comparator
requires Python. Both require access to the appropriate source
archive, and their outputs should be written outside the repository.

From the repository root:

```powershell
$Tool = 'scripts/research/gtfs-ingestion'

$Archive = 'C:\external-data\matsumoto-station.zip'
$Output = 'C:\external-data\validation-run'

New-Item -ItemType Directory -Path $Output

dotnet build "$Tool/GtfsValidationProbe.csproj" -c Release

dotnet "$Tool/bin/Release/net10.0/GtfsValidationProbe.dll" `
    $Archive `
    matsumoto-station `
    2026-12-28 `
    "$Output/actual.json"

python "$Tool/validate_gtfs_ingestion.py" `
    $Archive `
    matsumoto-station `
    2026-12-28 `
    "$Output/actual.json" `
    "$Output/expected.json" `
    "$Output/summary.json" `
    17 462 588 15538 357
```

Verify the archive's SHA-256 before execution and check each
command's exit code before proceeding.

The comparator's final five arguments specify the expected numbers
of source routes, stop records, trip definitions, source stop
occurrences and active trips.

The remaining cases can be reproduced by substituting the archive,
service date and expected counts provided in the preceding tables.
Each execution requires distinct output paths so that existing
evidence is not overwritten.

The probe is deliberately separate from the application entry point.
Its purpose is to examine the production implementation, not become
another production dependency.

## What the investigation does not tell us

The ingestion boundary currently supports fixed-stop, scheduled bus
services within the investigated GTFS subset.

Frequency-based services, continuous boarding and alighting, and
stop times requiring unsupported interpolation are rejected rather
than translated into fictitious punctual events. Conditional
passenger permissions remain unresolved.

None of the 30,017 dated occurrences has a time at or after 24:00:00.
Extended service-day times are covered by synthetic tests, but these
particular archives provide no corresponding empirical validation on
the selected dates.

Most importantly, reconstructing a timetable is not equivalent to
establishing that the population can make use of it.

A bus may be scheduled to pass within several hundred metres of a
resident without providing that resident with a practicable means
of reaching a hospital. The distance may be unsuitable, the
connection impossible, or the required return journey absent.
There is also the rather unremarkable possibility that the scheduled
bus does not operate as planned.

The present investigation establishes consistency between two
interpretations of the investigated source timetables. It
establishes neither general GTFS conformance nor the physical
accessibility, operational reliability or adequacy of the
underlying transport services.

Before measuring whether a transport network is accessible, we
must establish what that network offers according to its published
timetable.

This investigation addresses that preliminary question. The more
interesting one remains open.

## Containerized reproduction

On 29 December 2026, the four previously validated combinations
of source archive and service date were reproduced using separate
.NET and Python Linux AMD64 validation images.

Both retained GTFS archives were mounted read-only and remained
byte-identical to their original versions. The validation containers
were executed without network access.

The resulting 1,217 dated trip instances and 30,017 dated stop
occurrences agree with the native Windows reference. No ingestion
divergence was detected.

| Output category | Semantic equality | Byte identity |
| --- | ---: | ---: |
| C# result files | 4/4 | 0/4 |
| Python result files | 4/4 | 4/4 |
| Validation summaries | 4/4 | 0/4 |

All four C# result files become byte-identical after normalization of CRLF and LF line endings.

The validation summaries incorporate hashes of the individual
result files. Their byte representations therefore also depend on
the serialization of those inputs.

Summary equivalence was checked after excluding the two
result-file hash fields. Each excluded hash was independently
verified against its corresponding file.

The experiment establishes reproducibility of the investigated
ingestion behaviour across the two tested environments. It
establishes neither universal GTFS compatibility nor an empirical
result concerning healthcare accessibility.

See the [containerized execution guide](../containerized-execution.md)
for execution instructions.
