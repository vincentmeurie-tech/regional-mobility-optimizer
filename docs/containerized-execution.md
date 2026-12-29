# Containerized Execution and Reproducibility

## Purpose

Reproducing an investigation should not begin with an investigation
of the original developer's workstation.

The container configuration reduces variation in the software
execution environment while retaining native execution as an
alternative. It does not remove the need to identify the source
data, define the analytical assumptions and examine the results.

No listening application service or external orchestration platform
is required at the current stage of development.

## Requirements

The tested container environment uses Docker Engine and Buildx
with Linux AMD64 containers. The commands below assume a
Bash-compatible shell and access to the Docker Engine.

They can be executed in a suitable Linux environment, including
Ubuntu under Windows Subsystem for Linux 2.

Where local policy requires privileged access to the Docker
daemon, run the Docker commands using the permitted mechanism.
The runtime application itself does not require root privileges.

An initial build requires access to the container registries
and .NET package repositories.

## Execution environments

The multi-stage Dockerfile defines the following environments.

| Stage | Purpose |
| --- | --- |
| `build` | Restore and compile the .NET solution and validation probe |
| `dotnet-validation` | C# regression, functional tests and GTFS reconstruction |
| `python-validation` | Independent Python regression and GTFS validation |
| `runtime` | Execution of the published CLI without the SDK |

The .NET SDK and Python interpreter versions are 10.0.405 and
3.13.17 respectively. The inspected .NET runtime version is
10.0.16. The Dockerfile identifies the base images by content
digest.

These references constrain the base image versions. They do
not, by themselves, guarantee byte-identical image reconstruction
across arbitrary build environments.

## Build the images

From the repository root:

    docker buildx build --platform linux/amd64 --load \
        --target dotnet-validation \
        --tag rmo:phase3-dotnet-validation .

    docker buildx build --platform linux/amd64 --load \
        --target python-validation \
        --tag rmo:phase3-python-validation .

    docker buildx build --platform linux/amd64 --load \
        --target runtime \
        --tag rmo:phase3-runtime .

These tags identify locally built images. They do not refer to
published application images in a remote registry.

## Run the application

    docker run --rm --pull never --network none \
        rmo:phase3-runtime --help

The CLI currently exposes its initial help and argument validation
behaviour. The GTFS ingestion components are exercised through the
validation probe rather than an application analysis command.

The runtime image contains neither the .NET SDK nor the test
toolchain, and executes the CLI under a non-root identity.

## Run the regression suite

After building the three images, execute:

    bash scripts/Test-Containers.sh

On the tested WSL installation, where access to the local Docker
daemon requires elevated privileges, the equivalent command is:

    sudo env -u DOCKER_CONTEXT \
        DOCKER_HOST=unix:///var/run/docker.sock \
        bash scripts/Test-Containers.sh

The script executes the C# and Python regression suites, checks
the CLI behaviour in both the validation and runtime environments,
verifies the runtime identity and checks the synthetic build
context against its expected inventory.

No institutional dataset is required.

The same script is invoked by the dedicated containerized regression
job in the continuous integration workflow.

## Real-data reproduction

The real-data validation procedure is separate from the automated
synthetic regression suite.

The retained GTFS archives are not included in the repository
or in the container images. Obtain the appropriate source archives
using the provenance described in the
[GTFS ingestion validation](research/gtfs-ingestion-validation.md).

Verify the retained source versions against the following
SHA-256 digests before attempting to reproduce the experiment.

| Archive | SHA-256 |
| --- | --- |
| `matsumoto-station.zip` | `99F883AA7E1CA31835C10D8F30E493943594954869DED11484813BBED1DFCE07` |
| `matsumoto-regional.zip` | `C62B5A620919CF7C8F09BFA2DA24B76C10F4106E184CBD5D641BE03E2C241042` |

The validated reference cases are:

| Feed ID | Service date | Routes | Stops | Source trips | Source occurrences | Active trips | Active occurrences |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| matsumoto-station | 2026-12-28 | 17 | 462 | 588 | 15538 | 357 | 9314 |
| matsumoto-station | 2027-01-12 | 17 | 462 | 588 | 15538 | 357 | 9314 |
| matsumoto-regional | 2026-12-28 | 17 | 561 | 360 | 8242 | 254 | 5777 |
| matsumoto-regional | 2027-01-12 | 17 | 561 | 360 | 8242 | 249 | 5612 |

### Example: Matsumoto Station, 28 December 2026

Set `archive` to the absolute path of the retained source archive.
The output directory must be writable and located outside the
repository.

The example assumes ordinary Docker access and a local daemon
without user namespace remapping.

    archive="/absolute/path/to/matsumoto-station.zip"
    output="$(mktemp -d /tmp/rmo-validation.XXXXXXXX)"
    feed_id=matsumoto-station
    service_date="2026-12-28"

    printf '%s  %s\n' \
        '99F883AA7E1CA31835C10D8F30E493943594954869DED11484813BBED1DFCE07' \
        "$archive" | sha256sum -c -

Execute the .NET validation probe:

    docker run --rm --pull never --network none \
        --user "$(id -u):$(id -g)" \
        --env HOME=/tmp \
        --mount "type=bind,src=$archive,dst=/input/feed.zip,readonly" \
        --mount "type=bind,src=$output,dst=/output" \
        --entrypoint dotnet \
        rmo:phase3-dotnet-validation \
        scripts/research/gtfs-ingestion/bin/Release/net10.0/GtfsValidationProbe.dll \
        /input/feed.zip "$feed_id" "$service_date" \
        /output/actual.json

Then execute the independent Python reconstruction and comparator:

    docker run --rm --pull never --network none \
        --user "$(id -u):$(id -g)" \
        --mount "type=bind,src=$archive,dst=/input/feed.zip,readonly" \
        --mount "type=bind,src=$output,dst=/output" \
        --entrypoint python \
        rmo:phase3-python-validation \
        -B scripts/research/gtfs-ingestion/validate_gtfs_ingestion.py \
        /input/feed.zip "$feed_id" "$service_date" \
        /output/actual.json /output/expected.json /output/summary.json \
        17 462 588 15538 357

The five numerical arguments specify the expected source route,
stop, trip and occurrence counts, followed by the expected active
trip count.

The original archive remains mounted read-only. Generated results
remain outside both the source repository and the images.

For the other three cases, use the corresponding archive, feed
identifier, date and reference counts. Use a fresh output directory
for each execution.

The comparator must complete successfully and report zero
divergences.

## Validation results

Local containerized regression established successful execution of
190 C# tests, 13 Python regression tests and seven CLI functional tests.
The seven published runtime CLI cases also passed.

The four real-data cases reproduced 1,217 dated trip instances and
30,017 dated stop occurrences, with zero detected ingestion
divergences.

All eight result files are semantically identical to the native
Windows reference. The four Python results are also byte-identical.

All four C# result files become byte-identical after normalization of CRLF and LF line endings.

The four validation summaries agree semantically after excluding
the result-file hash fields, whose values were verified separately
against the corresponding files.

## Limits

The validated scope is Linux AMD64 execution, the current CLI
contract and the investigated scheduled GTFS ingestion cases.
Other execution architectures and future analytical components
require their own validation.

Neither matching reference counts nor reproducing every investigated
trip establishes the accessibility of healthcare services.
That conclusion requires the subsequent transport network,
accessibility and intervention analysis to be implemented and
validated.

## Related documentation

- [Development environment](development-environment.md)
- [Development workflow](development-workflow.md)
- [GTFS ingestion validation](research/gtfs-ingestion-validation.md)
- [ADR-0007](adr/0007-containerized-execution-and-reproducibility.md)
