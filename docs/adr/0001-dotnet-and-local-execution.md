# ADR-0001: .NET and Local Execution

## Status

Accepted.

## Context

The project combines scheduled transport routing,
geographical representation, population-weighted
aggregation and combinatorial candidate evaluation.

The analytical engine requires a testable implementation
with explicit domain semantics and a documented local
execution environment.

The project also aims to establish verifiable software
engineering competence in the C# and .NET ecosystem.

No hosted execution infrastructure is currently required
by the research problem.

The existing .NET command-line application and test
infrastructure have been established and verified in
the documented development environments.

## Decision

Implement the principal analytical application in C#
using the adopted .NET 10 toolchain.

Retain local command-line execution as the initial
application boundary.

Keep the SDK configuration explicit through the existing
repository toolchain configuration.

Python may be used for exploratory source investigation
and independent numerical verification, but it shall not
replace the principal analytical engine.

Core analytical execution must not depend on paid
services or permanent hosted computational infrastructure.

## Alternatives considered

A Python-first analytical implementation could reduce
initial exploratory development effort and benefit from
the available scientific computing ecosystem.

However, adopting it as the principal implementation
would not satisfy the established C# engineering objective
of this project.

A hosted analytical service could provide remote access
and additional execution resources.

The current requirements do not justify its operational
complexity, recurring resource requirements or additional
security responsibilities.

## Consequences

The project can develop on the existing local toolchain
and retain Windows and Linux test environments.

The main implementation must address the required
geographical, chronological and numerical operations
within the .NET ecosystem.

External library selection requires a separate technical
justification.

Independent validation may require additional reference
implementations or tooling.

Local execution does not guarantee that all candidate
spaces will be practical to explore exhaustively.

## Reconsideration conditions

Reconsider execution or technology boundaries if measured
resource requirements, interoperability constraints
or validated source-processing needs establish a
material limitation.

Any expansion to hosted execution requires a documented
requirement and a review of its resource, security
and maintenance implications.

## Related documentation

- [Software requirements](../requirements.md): NFR-001,
  NFR-002, NFR-007.
- [Software architecture](../architecture.md).
