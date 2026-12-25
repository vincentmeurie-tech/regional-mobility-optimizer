# Development Environment

## Runtime and SDK

Regional Mobility Optimizer targets .NET 10.

The SDK configuration is defined in `global.json`. At the initial
environment validation, SDK version 10.0.405 was installed and
successfully used to restore, compile and execute the software.

Patch-level SDK updates are permitted within the configured
feature band. Prerelease SDK versions are excluded.

The SDK and runtime versions are distinct. A runtime installation
alone is insufficient to compile the project.

## Validated development environment

The initial development environment was verified on Windows 10
version 22H2, build 19045, using Windows PowerShell 5.1.

The reference development machine has six physical CPU cores,
twelve logical processors and approximately 16 GB of RAM.

Successful execution on this machine establishes local compatibility
for the tested revision. It does not establish current vendor
support for the operating system.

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
dotnet test --solution RegionalMobilityOptimizer.slnx -c Release --no-build --minimum-expected-tests 7
```

The minimum expected test count protects the initial workflow
against unexpected test discovery failures. This threshold must
be reviewed as the test suite evolves.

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

The scientific analysis engine has not yet been implemented.

## Reproducibility

The Git revision, SDK configuration, dependency declarations
and validation commands establish the initial basis for
reproducible development.

Future analytical workflows must additionally document source
data versions, acquisition procedures, configuration parameters
and the conditions under which results were produced.
