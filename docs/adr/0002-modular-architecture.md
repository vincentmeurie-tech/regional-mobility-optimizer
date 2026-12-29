# ADR-0002: Modular Architecture

## Status

Accepted.

## Context

Source acquisition, transport representation, earliest
arrival calculation, accessibility aggregation and
timetable optimisation have distinct responsibilities.

A change to an institutional file format should not
require changes to the mathematical accessibility
definitions.

Likewise, independent tests of the optimisation
criteria should not require geographical source files
or a complete transport network.

The initial application does not require independent
deployment of these responsibilities.

## Decision

Organise the application into a modular single-deployment
architecture with the proposed production projects:

- RegionalMobilityOptimizer.Domain.
- RegionalMobilityOptimizer.Engine.
- RegionalMobilityOptimizer.Infrastructure.
- RegionalMobilityOptimizer.Cli.

Domain shall not depend on the other production projects.

Engine may depend on Domain but shall not depend on
source-specific Infrastructure implementations or Cli.

Infrastructure may depend on Domain and, where required,
explicit Engine result contracts.

Cli provides the execution and composition boundary.

The projects shall be introduced incrementally.

Distinct analytical responsibilities may initially
occupy namespaces within Engine rather than separate
assemblies.

Interfaces and abstraction layers shall be introduced
where their responsibilities, substitution needs or
testing benefits justify them.

## Alternatives considered

A single unrestricted project would reduce initial
project-configuration effort.

The initial saving in project configuration may eventually be paid for in coupling between source acquisition, analytical calculations and presentation. A single unrestricted project therefore offers convenience at the point where it is cheapest and introduces risk at the point where changes can become expensive.

A more extensively layered architecture could provide
additional assembly-level isolation.

The current proof-of-concept scope does not establish a need for a separate assembly for each algorithm, source adapter or application operation. A dependency boundary is useful when it prevents an actual unwanted dependency, not when it merely adds another project to the solution.

Independently deployed services would introduce
communication and operational concerns unrelated to
the initial analytical problem.

## Consequences

Core analytical behaviour can be tested independently
of source-specific acquisition.

Dependency directions must be preserved through
project references and architecture verification.

The design introduces several project boundaries and
requires explicit responsibility allocation.

Some cross-cutting validation concerns will require
coordination between the domain and acquisition
boundaries.

The modular structure does not require a dependency injection framework or a particular enterprise architecture pattern. Abstraction is a means of controlling complexity, not a requirement to manufacture additional complexity in advance.

## Reconsideration conditions

Refine project boundaries if implementation evidence
reveals independently evolving responsibilities,
unnecessary coupling or avoidable dependency complexity.

Additional assemblies or deployment boundaries require
a demonstrated technical purpose.

## Related documentation

- [Software architecture](../architecture.md).
- [Domain model](../domain-model.md).
- [Software requirements](../requirements.md): NFR-004.
