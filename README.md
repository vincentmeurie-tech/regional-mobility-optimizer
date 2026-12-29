# Regional Mobility Optimizer

## A bus route is not necessarily a transport solution

A hospital may appear reassuringly close on a map. A bus stop may
even appear closer. Whether a resident can use the latter to reach
the former, attend an appointment and return home is a rather
different question.

Regional Mobility Optimizer is an independent research and software
engineering project within the Data for Japan initiative.

It follows a question that emerged from the investigations conducted
for Japan HeatShield. Studying the relationship between demographic
conditions, environmental exposure and public health raises another
question: how effectively can people reach the infrastructure on
which their well-being depends?

The two projects remain scientifically and technically independent.
Their common concern is the relationship between public services,
territorial conditions and the populations they are intended to serve.

## Research question

How can Japan maintain equitable access to essential services in
ageing and shrinking rural communities while facing limited public
transport resources?

Our initial investigation focuses on healthcare accessibility
through walking and scheduled bus services.

Rather than assuming that additional vehicles, drivers and financial
resources are readily available, the project examines what might be
achieved through constrained changes to existing scheduled services.

## Efficiency and equity

Reducing the population-weighted average access time and improving
conditions for the worst-served populated area are not necessarily
the same optimisation problem.

An intervention may improve the average while making life less
convenient for the residents who were already rather poorly served.
The arithmetic would be entirely correct. Its interpretation would
be considerably less satisfactory.

The project therefore treats efficiency and territorial equity as
distinct analytical objectives, whose trade-offs must be examined
rather than hidden inside a convenient aggregate score.

## Current development

The initial development and experimental territory is Matsumoto,
Nagano Prefecture, selected following the Phase 2 investigation of
available data and analytical feasibility.

The current implementation uses C# and .NET for the principal
analytical engine. Python supports source investigation and
independent validation. The project is designed to run locally,
without requiring paid services.

As of 29 December 2026, the scheduled GTFS ingestion implementation
has passed 190 C# tests, alongside 13 Python regression tests and
seven CLI functional tests.

Two implementations, written in C# and Python, have also been
compared across four combinations of source feed and service date.
They agree on 1,217 dated trip instances and 30,017 dated stop
occurrences, with no detected divergence.

These figures describe the consistency of timetable ingestion.
They do not describe the number of passengers transported, the
number of people served, or the accessibility of healthcare.

We have established how to interpret the investigated schedules.
We have yet to establish what those schedules allow residents to do.

The ingestion results have subsequently been reproduced in Linux
containers using the same source archives and service dates. All
eight C# and Python result files agree semantically with the native
Windows reference, as do the four validation summaries.

The comparison concerns scheduled services, not accessibility
outcomes. Reproducing a calculation on another machine makes the
calculation easier to examine; it does not make the underlying
research question any less demanding.

Native execution remains available. A separate
[containerized execution guide](docs/containerized-execution.md)
describes the Docker images, regression tests and real-data
validation procedure.

## Quick start

The principal development environment requires the .NET 10 SDK.
The version used by the project is specified in `global.json`.

From the repository root:

```shell
dotnet restore RegionalMobilityOptimizer.slnx
dotnet build RegionalMobilityOptimizer.slnx -c Release --no-restore
dotnet test --solution RegionalMobilityOptimizer.slnx -c Release --no-build --minimum-expected-tests 190
```

The application entry point can be examined with:

```shell
dotnet run --project src/RegionalMobilityOptimizer.Cli -c Release --no-build -- --help
```

The CLI currently provides its initial help and argument validation
behaviour. It does not expose a complete accessibility analysis engine.

The [development environment guide](docs/development-environment.md)
describes the remaining native validation procedures.
The [containerized execution guide](docs/containerized-execution.md)
provides the equivalent Docker workflow.

Reproducing the real-data GTFS investigation requires access to the
source archives identified in the
[GTFS ingestion validation report](docs/research/gtfs-ingestion-validation.md).
The synthetic regression suite does not require these archives.

## Research and technical documentation

- [Project charter](docs/research/project-charter.md)
- [Problem definition](docs/research/problem-definition.md)
- [Literature review](docs/research/literature-review.md)
- [Mathematical framework](docs/research/mathematical-framework.md)
- [Study design](docs/research/study-design.md)
- [Data source investigation](docs/research/source-investigation.md)
- [GTFS ingestion cross-validation](docs/research/gtfs-ingestion-validation.md)
- [Architecture](docs/architecture.md)
- [Domain model](docs/domain-model.md)
- [Data contracts](docs/data-contracts.md)
- [Validation strategy](docs/validation-strategy.md)
- [Architecture decision records](docs/adr/README.md)
- [Development environment](docs/development-environment.md)
- [Development workflow](docs/development-workflow.md)
- [Containerized execution](docs/containerized-execution.md)

## Scientific boundaries

Regional Mobility Optimizer is not a journey planner or an
operational decision system for transport authorities.

No empirical accessibility result, verified operational intervention
or policy recommendation has yet been established.

A model should first earn the right to produce a number.
The number must then earn the right to support a conclusion.

## License

The project's original software and associated documentation are
distributed under the [MIT License](LICENSE).

Third-party datasets are not covered by the project's MIT license.
Their use and redistribution remain subject to the terms established
by their respective providers.

Data provenance and applicable reuse conditions are discussed in the
[data source investigation](docs/research/source-investigation.md).
