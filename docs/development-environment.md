# Development Environment

## Runtime and SDK

Regional Mobility Optimizer targets .NET 10.

The SDK configuration is defined in `global.json`. At the initial
environment validation, SDK version 10.0.405 was installed and
successfully used to restore, compile and execute the software.

Patch-level SDK updates are permitted within the configured
feature band. Prerelease SDK versions are excluded.

The SDK and runtime serve different purposes. Installing the runtime provides the means to execute compiled software, not the means to compile it. Development therefore requires the SDK.

## Validated development environment

The initial development environment was verified on Windows 10
version 22H2, build 19045, using Windows PowerShell 5.1.

The reference development machine has six physical CPU cores,
twelve logical processors and approximately 16 GB of RAM.

Successful execution on this machine establishes local compatibility for the tested revision. A successful build, however pleasing, does not extend the operating system vendor's support obligations.

The initial continuous integration workflow was also executed
successfully on Ubuntu 24.04 and Windows Server 2025 runners.

## Restore dependencies

```shell
dotnet restore RegionalMobilityOptimizer.slnx
```

Dependency restoration resolves the packages required by the
projects in the solution.

## Compile the solution

```shell
dotnet build RegionalMobilityOptimizer.slnx -c Release --no-restore
```

The build produces the compiled application and test assemblies.

## Execute unit tests

The test project uses xUnit.net v3 with Microsoft.Testing.Platform.

```shell
dotnet test --solution RegionalMobilityOptimizer.slnx -c Release --no-build --minimum-expected-tests 190
```

The minimum expected test count protects the workflow against unexpected test discovery failures. The Phase 3.1.B local consolidation executed 190 C# tests, all successfully. The threshold must be reviewed as the test suite evolves. Running fewer tests because some have ceased to be discovered is not an improvement in software quality.

## Execute functional tests

After a successful Release build, execute the following command
from the repository root in PowerShell:

```powershell
.\scripts\Test-Cli.ps1
```

The functional tests execute the compiled application in a
separate process and verify its exit codes, standard output
and standard error.

## Execute the application

```shell
dotnet run --project src/RegionalMobilityOptimizer.Cli -c Release --no-build -- --help
```

The command-line interface currently exposes only its initial
help and argument validation behaviour.

The transport-domain and GTFS ingestion components have progressed beyond the application bootstrap. The CLI has not yet been extended to expose the scientific analysis workflow, and the complete analytical engine has not been implemented.

## Containerized execution

Containerized execution provides an alternative to installing the
development toolchain directly on the host.

The container configuration was locally validated using Docker
Engine and Buildx under Ubuntu 24.04 on Windows Subsystem for
Linux 2. All project images were built for Linux AMD64.

The Dockerfile separates the .NET build environment, the two
validation environments and the final application runtime.
The latter runs without the .NET SDK and under a non-root identity.

The containerized regression suite and four retained GTFS validation
cases have been reproduced successfully. The corresponding execution
commands and validation boundaries are documented in the
[containerized execution guide](containerized-execution.md).

## Reproducibility

The Git revision, SDK configuration, dependency declarations
and validation commands establish the initial basis for
reproducible development.

Future analytical workflows must additionally document source
data versions, acquisition procedures, configuration parameters
and the conditions under which results were produced.
