# Development Workflow

## Development strategy

The project is developed incrementally. Each increment should
address a defined scientific, functional or engineering requirement.

Scientific definitions and acceptance criteria must precede the
implementation of analytical behaviour.

The repository should contain the work required to understand,
execute and verify the project. Separate learning materials
and unrelated experiments are not part of the production codebase.

## Version control

The main branch represents the integrated project state.

Changes are developed on dedicated branches and submitted through
pull requests. Branch names and commit messages should describe
the purpose of the changes.

Before integration, the proposed changes must be reviewed and
the corresponding continuous integration checks must succeed.

A green test report is useful evidence, not a certificate of scientific truth. A successful automated check does not replace code review or scientific review.

## Testing

Tests should verify observable behaviour rather than implementation
details whenever possible.

Test-driven development will be used where the required behaviour
can be defined before implementation.

The project distinguishes unit tests from functional tests.
Future analytical components will also require integration tests,
reference cases with known solutions and independent numerical
validation.

Tests must not be considered successful solely because the test
runner returned an exit code of zero. Test discovery and execution
results must also be examined.

## Continuous integration

The continuous integration workflow restores dependencies,
builds the solution in Release configuration and executes unit
and command-line functional tests.

The initial runner matrix contains Ubuntu and Windows environments.

The workflow uses restricted repository permissions and
commit-pinned external actions.

Changes affecting portability or reproducibility must be tested
on the relevant execution environments.

A separate Ubuntu containerized regression job builds the .NET
validation, Python validation and runtime images. It executes
`scripts/Test-Containers.sh`, which is also available for local
verification.

The script checks the regression suites, the published CLI contract,
the runtime identity, the absence of the .NET SDK from the runtime
image and the inclusion and exclusion of synthetic build-context files.

Image construction requires access to the relevant registries and
package repositories. The regression containers themselves run
without network access.

The automated checks do not require the retained institutional
datasets. Reproducing real-data results remains a separate validation
procedure using explicitly identified source archives.

## Dependency management

A dependency should be introduced only when its technical contribution justifies its maintenance and compatibility costs. Installing a package is generally the inexpensive part of owning it.

Dependency versions and their associated purposes must remain
identifiable.

Additional measures for dependency and data reproducibility
will be introduced as the project develops.

## Repository conventions

Text files use LF line endings and UTF-8 encoding.

The repository configuration defines shared formatting and
line-ending conventions.

Secrets, credentials, confidential information and unauthorized
third-party material must not be committed.

Documentation and source code intended for eventual public
release use professional English.

## Acceptance of changes

An increment is accepted when its requirements have been addressed,
its relevant tests have been executed, its changes have been
reviewed and the results have been documented.

Scientific claims require evidence beyond successful compilation and software tests. A program can faithfully execute an incorrect assumption, and it may do so with remarkable consistency.

Unverified assumptions and unresolved limitations must remain
explicit.
