# Software Architecture

## Purpose

The architecture of Regional Mobility Optimizer must support
the analytical behaviours established in the
[software requirements](requirements.md) and preserve the
scientific semantics defined by the
[mathematical framework](research/mathematical-framework.md).

The principal architectural concern is the separation of
source-specific concerns from transport representation,
routing, accessibility evaluation and intervention comparison.

A change in a file format has no business changing the mathematical definition of accessibility. The transport system has not changed merely because its description has acquired a different extension.

Similarly, a change in routing implementation should not
silently change the admissible journey definition or the
interpretation of an accessibility result.

## Architectural context

The initial proof of concept is a locally executable
scientific software application developed primarily in C#
using the existing .NET toolchain.

Its principal workload consists of reading documented inputs,
constructing analytical representations, evaluating scheduled
journeys and comparing restricted timetable interventions.

The project does not currently require independently deployed
services, distributed persistence, a hosted execution service
or a permanent application server.

Distributing an application does not, by itself, solve a transport problem. Introducing independently deployed services without an established requirement would add implementation and operational complexity to an experiment that does not currently need either.

The existing command-line application remains the initial
execution boundary.

## Architectural approach

The proposed architecture is a modular application organised
into distinct .NET projects with explicit dependency
directions.

The design separates stable domain concepts, analytical
implementation, source-specific infrastructure and the
command-line execution boundary.

This separation is intended to support independent testing,
controlled evolution of algorithms and reproducibility.

The initial architecture does not require every functional
responsibility to occupy a separate assembly.

Additional project boundaries may be introduced if justified
by independently evolving responsibilities, dependency
isolation or verification requirements.

## Proposed solution structure

The initial production project structure is:

```text
src/
  RegionalMobilityOptimizer.Domain/
  RegionalMobilityOptimizer.Engine/
  RegionalMobilityOptimizer.Infrastructure/
  RegionalMobilityOptimizer.Cli/

tests/
  RegionalMobilityOptimizer.UnitTests/
```

The command-line application and unit-test project formed the original solution. By the Phase 3.1.B consolidation, the Domain and Infrastructure projects also exist in the development solution, with verified transport-domain and GTFS ingestion components.

The project structure above describes the intended architecture, not a declaration that every component is operational. The Engine remains a proposed boundary at this milestone. Further components will be introduced incrementally as their first verified responsibilities are implemented.

Integration and independent validation test organisation
will be established through the validation strategy.

The proposed structure does not require a separate project
for each routing algorithm, indicator or source adapter.

## Dependency rules

Domain shall not depend on Engine, Infrastructure or Cli.

Engine may depend on Domain but shall not depend on
Infrastructure or Cli.

Infrastructure may depend on Domain and, where required,
explicit Engine contracts used for analytical result
representation or persistence.

Infrastructure shall not introduce a reverse dependency
from Engine to source-specific acquisition or persistence
implementations.

Cli may reference the production projects required to
configure and execute the application.

Production projects shall not depend on test projects.

Cyclic project dependencies are prohibited.

The principal dependency directions are represented below.

```mermaid
flowchart TD
    CLI[Cli]
    INF[Infrastructure]
    ENG[Engine]
    DOM[Domain]

    CLI --> INF
    CLI --> ENG
    CLI --> DOM
    INF --> DOM
    ENG --> DOM
    INF -. Result contracts if required .-> ENG
```

The diagram represents permitted compile-time dependencies
rather than the chronological direction of analytical data
processing.

Only references required by actual implementation needs
should be introduced.

## Domain responsibilities

The Domain project defines transport and accessibility
concepts whose meaning does not depend on the input format
or selected routing algorithm.

Its intended responsibilities include:

- Residential origins and population information.
- Eligible essential-service destinations.
- Physical transport stops.
- Scheduled trip instances and stop occurrences.
- Chronological representations and duration values.
- Analytical configuration and journey constraints.
- Accessibility query and outcome semantics.
- Timetable intervention definitions.
- Objective values and evaluation identities.

Domain objects must preserve the invariants established
by the mathematical framework.

In particular, an inaccessible observation shall not
contain a fabricated travel duration, and unavailable
information shall not be represented as confirmed
transport inaccessibility.

The Domain project must not contain source-specific
file readers, network acquisition clients, command-line
formatting or algorithm-specific graph construction.

The precise domain types and their invariants will be
established in the subsequent domain-model design.

## Engine responsibilities

The Engine project implements the analytical transformations
and calculations required by the mathematical framework.

It consumes validated or explicitly qualified domain inputs.

The initial internal functional divisions are networks,
routing, accessibility, interventions, optimisation and
experiment execution.

A candidate namespace organisation is:

```text
RegionalMobilityOptimizer.Engine.Networks
RegionalMobilityOptimizer.Engine.Routing
RegionalMobilityOptimizer.Engine.Accessibility
RegionalMobilityOptimizer.Engine.Interventions
RegionalMobilityOptimizer.Engine.Optimisation
RegionalMobilityOptimizer.Engine.Experiments
```

These are logical divisions rather than independently
deployed components.

The Engine shall not directly interpret institution-specific
source formats or depend on a particular local file layout.

Analytical operations should receive their effective
configuration and inputs explicitly.

Hidden mutable global experiment state should be avoided.

## Network construction

The network functionality constructs the representation
required to evaluate admissible walking and scheduled
transport movements.

It must preserve the transport semantics supplied by
validated domain records and the analytical configuration.

A physical stop, a trip occurrence and a scheduled event
must remain distinguishable where those distinctions affect
journey admissibility.

The network representation may contain additional internal
structures required by the selected routing algorithm.

Algorithm-specific graph vertices and edges need not become
part of the source-independent domain model.

The adopted representation shall be justified against
the correctness requirements of the mathematical framework.

Relevant requirements: FR-006, FR-007, FR-008.

## Routing

The routing functionality determines an earliest admissible
arrival or the appropriate unresolved or inaccessible
outcome for an analytical query.

Its contract must preserve the departure-time semantics,
journey horizon, destination eligibility and applicable
walking and transfer constraints.

A routing failure caused by an internal execution error
must remain distinguishable from the absence of an
admissible journey.

The implementation must support the verification of journey
admissibility and elapsed-duration calculation.

Diagnostic path or event witnesses should be available
for reference-case verification where required, without
necessarily retaining every path for every production
accessibility observation.

The routing algorithm remains subject to further
investigation.

An interface separating a stable routing contract from
its implementation may be justified when multiple
algorithms or independent verification implementations
are required.

A common method signature alone does not establish
scientific substitutability.

Relevant requirements: FR-009, FR-010, FR-011.

## Accessibility evaluation

The accessibility functionality coordinates origin and
departure-time evaluations and calculates the specified
population-weighted, temporal and distributional indicators.

It must distinguish journey observations from analytical
cost transformations.

The assignment of a search-horizon cost to an inaccessible
observation belongs to the analytical evaluation procedure.

It shall not modify the underlying accessibility outcome
or introduce a fabricated travel duration into that outcome.

Aggregation shall preserve the declared population support,
temporal weights, denominator rules and numerical semantics.

Group-specific calculations must retain the appropriate
population denominators and missing-information limitations.

Relevant requirements: FR-012, FR-013, FR-014, FR-015,
FR-016, FR-017.

## Timetable intervention construction

The intervention functionality generates candidate temporal
displacement vectors and applies them to reference trip
instances.

Candidate construction shall preserve the reference
configuration and the structural properties required by
the intervention family.

Candidate generation, timetable transformation and
constraint evaluation are conceptually distinct
responsibilities.

They may initially be implemented within the same
functional division.

Operational constraints shall be checked only where
supported by the available evidence.

The resulting feasibility classification must retain
the distinction between satisfied structural constraints,
verified operational conditions and unresolved operational
conditions.

Candidate-specific timetable changes must not mutate
the reference timetable used for baseline comparison.

Relevant requirements: FR-018, FR-019, FR-020, FR-021.

## Multi-objective optimisation

The optimisation functionality compares valid objective
vectors generated within equivalent analytical evaluation
contexts.

Dominance evaluation shall depend on the objective values
and their comparison semantics, rather than on source
formats or routing implementations.

Evaluation identities must prevent comparisons that
silently combine different populations, departure-time
distributions, search horizons or objective definitions.

The initial comparison must preserve the three objectives
defined by the mathematical framework.

Configurations sharing identical objective vectors remain
distinct interventions unless an explicitly documented
representation retains their complete identity mapping.

The search procedure shall retain its candidate-space
definition, exclusions and completeness status.

Relevant requirements: FR-022, FR-023, FR-024.

## Experiment execution

The experiment functionality coordinates the scientific
evaluation procedure within the Engine.

Its responsibilities include establishing the baseline,
fixing the common evaluation support, evaluating candidate
interventions and assembling comparable analytical results.

The reference configuration remains available independently
of its eventual Pareto membership.

The experiment coordinator shall not redefine the comparison
population in response to individual candidate outcomes.

An invalid or incomplete experiment shall not be reported
as a successfully completed optimisation.

The experiment coordinator operates on supplied domain
inputs and analytical configuration rather than reading
source-specific files itself.

Command interpretation, local path resolution and
user-facing execution reporting remain outside this
analytical responsibility.

Relevant requirements: FR-001, FR-002, FR-012, FR-014,
FR-021, FR-022, FR-024, FR-026.

## Infrastructure responsibilities

The Infrastructure project implements the boundaries
between the analytical application and external data
representations.

Its responsibilities may include:

- Reading approved source files.
- Parsing source-specific representations.
- Source encoding and schema interpretation.
- Integrity and provenance verification.
- Transformation into domain representations.
- Persistence of analytical outputs.
- Local file-system and acquisition operations.

Source-format validation belongs at the acquisition
boundary.

Domain invariants remain enforceable independently of
the source adapter.

Cross-record validation and source-coverage assessment
must preserve the information needed to distinguish
confirmed absence from incomplete information.

No specific source adapter is established as mandatory
before the source investigation.

Relevant requirements: FR-003, FR-004, FR-005, FR-025.

## Command-line responsibilities

The Cli project provides the application execution boundary.

It shall interpret supported commands and configuration
arguments, assemble the required components, initiate
execution and report application-level outcomes.

The command-line layer shall not contain independently
implemented routing, scientific aggregation or
optimisation calculations.

The existing separation between the process entry point
and the testable command-line application logic shall
be retained where appropriate.

The initial implemented help and argument validation
behaviour remains unchanged by this architecture document.

## Analytical execution sequence

An initial experiment proceeds through the following
logical stages:

1. Establish and validate the effective configuration.
2. Acquire and validate the relevant source inputs.
3. Construct the reference transport representation.
4. Evaluate reference accessibility.
5. Establish the fixed common evaluation support.
6. Generate candidate timetable interventions.
7. Validate and classify candidate feasibility.
8. Construct the effective candidate transport network.
9. Recalculate candidate accessibility.
10. Calculate comparable objective values.
11. Identify non-dominated evaluated configurations.
12. Produce analytical outputs and diagnostics.

The reference outcome records may also be aggregated
before common-support selection to report accessibility
across the full in-scope population.

Candidate evaluation shall retain the distinction between
full-population reporting and common-support objectives.

A candidate may be evaluated incrementally or through
reused computations only when the implementation preserves
the defined scenario-specific analytical semantics.

The precise execution strategy remains an implementation
decision subject to correctness and performance verification.

## Data ownership and state

The reference timetable and effective analytical
configuration must remain stable throughout a controlled
comparison.

Candidate interventions shall produce distinct effective
configurations without modifying the reference state.

Domain values should be immutable where this supports
scientific invariants, safe reuse and traceability.

Internal algorithmic workspaces may use controlled
mutable data structures where justified.

Immutability is not required for every internal collection
or intermediate computation.

Mutability must not permit an already reported observation
or objective vector to change without creating a distinct,
traceable analytical result.

## Boundary contracts

Explicit contracts should be introduced at boundaries
where they address an identifiable requirement.

Examples include interchangeable routing implementations,
source-specific acquisition adapters and independently
testable analytical operations.

Interfaces are not required for every concrete type.

Pure deterministic calculations may be implemented as
directly callable functions or classes without unnecessary
abstraction.

The selection of classes, records, value types and
interfaces shall be based on domain semantics, ownership,
validation requirements and actual substitution needs.

External dependency-injection frameworks are not required
for the initial architecture.

Explicit construction and composition of components may
be sufficient for the initial local application.

## Error and uncertainty propagation

Source validation failures, unsupported input features,
insufficient scientific information, out-of-scope
requests and internal execution failures shall remain
distinguishable.

An anticipated accessibility outcome is not equivalent
to an unexpected software failure.

The implementation may use explicit result representations
for expected analytical outcomes and exceptions for
appropriate programming, acquisition or execution failures.

Exceptions shall not be caught and silently converted
into successful inaccessible observations.

The detailed failure contracts shall be established during
domain and interface design.

## Numerical responsibility

Internal duration representations and aggregation methods
shall be selected to preserve the mathematical framework.

The routing implementation must preserve event chronology
and exact transfer-boundary semantics at the adopted time
precision.

Objective calculations must reject invalid numerical
values and preserve the distinction between analytical
costs and actual journey durations.

A documented comparison policy must govern objective
ordering and Pareto classification.

If numerical tolerances are introduced, their consequences
for the mathematical properties of dominance and search
procedures must be examined.

Presentation rounding shall not define the analytical
comparison policy.

## Testing boundaries

Domain invariants shall be testable without source
acquisition or transport graph construction.

Routing shall be testable using synthetic transport
representations with independently established solutions.

Accessibility aggregation shall be independently testable
using explicit accessibility outcome records and population
weights.

Intervention generation and transformation shall be
testable independently of empirical transport sources.

Dominance evaluation shall be testable using valid
objective vectors belonging to a common evaluation
context.

Source-specific adapters shall be tested against
documented representative input fixtures.

Integration tests shall subsequently verify interactions
between these responsibilities.

Independent numerical validation and empirical model
assessment remain distinct from software unit testing.

## Requirement allocation

The following allocation identifies the principal
implementation responsibility for each functional
requirement.

Supporting components may also participate.

| Requirement | Principal responsibility |
| --- | --- |
| FR-001 | Domain and experiment configuration |
| FR-002 | Domain and experiment validation |
| FR-003 | Infrastructure |
| FR-004 | Domain and Infrastructure |
| FR-005 | Infrastructure and Domain validation |
| FR-006 | Engine networks |
| FR-007 | Engine networks |
| FR-008 | Domain chronology and Engine routing |
| FR-009 | Engine routing |
| FR-010 | Engine routing |
| FR-011 | Domain outcomes and Engine routing |
| FR-012 | Engine accessibility |
| FR-013 | Engine accessibility |
| FR-014 | Engine experiments and accessibility |
| FR-015 | Engine accessibility |
| FR-016 | Engine accessibility |
| FR-017 | Engine accessibility |
| FR-018 | Engine interventions |
| FR-019 | Engine interventions |
| FR-020 | Engine intervention constraints |
| FR-021 | Engine experiments, networks and routing |
| FR-022 | Domain evaluation identity and Engine optimisation |
| FR-023 | Engine optimisation |
| FR-024 | Engine experiments and optimisation |
| FR-025 | Infrastructure and experiment results |
| FR-026 | Engine experiments and Infrastructure |

Non-functional requirements apply across the architecture
rather than being assigned exclusively to individual
projects.

## Outstanding architectural decisions

Several decisions require additional investigation before
implementation commitments are made.

These include:

- Canonical chronological and duration representations.
- Detailed domain invariants and data contracts.
- Source acquisition and spatial data libraries.
- Reference and production routing algorithms.
- Graph storage and transfer representation.
- Numerical aggregation and objective comparison policy.
- Result persistence and diagnostic output formats.
- Candidate evaluation and search strategies.
- Test project boundaries and independent reference tools.

No external routing, optimisation, geospatial or
serialization dependency is introduced by this document.

The proposed project boundaries may be refined where
implementation evidence establishes a simpler or more
appropriate separation.

## Architecture acceptance

The initial architecture establishes proposed responsibility
and dependency boundaries consistent with the functional
requirements.

It provides a basis for detailed domain modelling,
data contract design and incremental implementation.

Acceptance of the original architecture design did not establish that every proposed boundary existed or that its specified behaviour had been implemented. Those claims require implementation evidence for the corresponding revision.

Architectural compliance, scientific correctness and
resource performance must be verified separately.
