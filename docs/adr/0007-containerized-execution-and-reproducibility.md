# ADR-0007: Containerized execution and reproducibility

## Status

Accepted.

Date: 2026-12-29.

## Context

A researcher examining this project should not need to reconstruct the
developer's workstation before examining the research itself.

The existing software builds and passes its regression tests on Windows
and Linux. Independent Python validation has also established exact
agreement with the C# GTFS ingestion implementation on four real-data
cases. These results provide a useful starting point for testing
portability.

They do not, however, establish that every future execution environment
will reproduce the same results.

Containers are introduced to reduce variation in the execution
environment. They cannot establish the validity of an analytical model.
An incorrect calculation does not become correct merely because its
dependencies have been packaged together.

## Decision

Provide containerized execution as an alternative to native execution,
not as a replacement for it.

Use a multi-stage Dockerfile with four named stages:

- `build`: restore and compile the .NET solution and GTFS validation
  probe.
- `dotnet-validation`: execute the C# regression suite, CLI functional
  tests and GTFS validation probe.
- `python-validation`: execute the independent Python regression suite
  and GTFS comparison.
- `runtime`: execute the published CLI without the .NET SDK or test
  toolchain.

Use official Microsoft .NET images and the official Python image.
Reference their inspected content digests rather than mutable version
tags alone.

Keep the Python comparator in a separate image. Independent
implementations need not share an execution environment merely for the
convenience of installing them together.

Run the application image under a non-root identity. The application
does not require a listening network service, privileged access or a
Docker daemon of its own.

Exclude datasets, Git history, local credentials and generated build
artifacts from the Docker build context.

Mount approved external source datasets read-only when performing
real-data validation. Write generated validation evidence outside the
repository and outside the container image.

## Alternatives considered

Native execution alone remains feasible and will continue to be
supported. Its limitation is the additional effort required to
reconstruct the development environment on another machine.

A single image containing the compiler, application, test framework
and both programming languages would simplify some execution commands,
but would also distribute tools that most application users do not need.

Cloud deployment and container orchestration are not justified by the
current workload. There is no operational service to orchestrate.

## Consequences

The project gains a defined containerized execution path while
retaining its existing native development workflow.

Building the images initially requires network access to image
registries and package repositories. Subsequent execution of validated
local images should not require network access.

The base image digests must be reviewed and updated deliberately.
An immutable reference is a means of controlling change, not a reason
to preserve obsolete software indefinitely.

The separation between software, source data and generated evidence
remains unchanged.

Containerization introduces additional build configuration, CI work and
storage requirements. These costs must be justified by demonstrated
portability and reproducibility.

## Validation

This decision may be accepted once the following conditions have been
established:

- The runtime image executes the documented CLI interface.
- The runtime image does not contain the .NET SDK.
- The runtime application executes under a non-root identity.
- All existing C# unit tests pass in the .NET validation image.
- All existing CLI functional tests pass in the .NET validation image.
- All existing Python regression tests pass in the Python validation
  image.
- The four approved real-data GTFS validation cases are reproduced
  without divergence.
- Source archives remain byte-identical.
- Native Windows and Linux execution remain supported.
- Container builds and synthetic regression checks are incorporated
  into continuous integration.

Meeting these conditions establishes execution portability for the
tested scope. It establishes no new empirical accessibility result.

### Local validation results

Local validation established successful execution of 190 C# tests,
13 Python regression tests and seven CLI functional tests in the
validation images. The seven CLI cases were also verified against
the final runtime image.

A synthetic build-context audit verified the inclusion of 13
permitted files and the exclusion of 18 prohibited fixtures.

The four real-data GTFS cases were reproduced with zero detected
divergences. The eight result files and four validation summaries
agree semantically with the native Windows reference.

The dedicated containerized CI job and both native CI jobs
succeeded on GitHub Actions for the initial containerization commit,
`43a13fedda56b54cfd24fd6d1b07ed05f9e3005c`.

The documented acceptance conditions have therefore been met for
the tested scope. Acceptance does not remove the need to repeat
validation when relevant software, dependencies or source data change.

## Reconsideration conditions

Reconsider this decision if the analytical engine introduces materially
different resource requirements, external services or operating-system
dependencies, or if maintaining separate validation environments proves
disproportionately costly.

## Related documentation

- [Software architecture](../architecture.md)
- [Development environment](../development-environment.md)
- [Development workflow](../development-workflow.md)
- [Validation strategy](../validation-strategy.md)
- [GTFS ingestion validation](../research/gtfs-ingestion-validation.md)
- [ADR-0001: .NET and local execution](0001-dotnet-and-local-execution.md)
- [ADR-0006: Source provenance and validation](0006-source-provenance-and-validation.md)
