# The base references identify the images inspected during Phase 3.1.C.
# Updating them requires rebuilding and repeating the regression checks.

FROM mcr.microsoft.com/dotnet/sdk@sha256:20ea3ff66cb468380b277c332b64cf816a385e44179a11f43fbd9385de4b0f60 AS build

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1

WORKDIR /workspace

COPY global.json RegionalMobilityOptimizer.slnx ./
COPY src/ ./src/
COPY tests/ ./tests/

COPY scripts/research/gtfs-ingestion/GtfsValidationProbe.csproj \
     scripts/research/gtfs-ingestion/Program.cs \
     ./scripts/research/gtfs-ingestion/

RUN dotnet restore RegionalMobilityOptimizer.slnx \
    && dotnet restore scripts/research/gtfs-ingestion/GtfsValidationProbe.csproj

RUN dotnet build RegionalMobilityOptimizer.slnx \
        -c Release --no-restore \
    && dotnet build scripts/research/gtfs-ingestion/GtfsValidationProbe.csproj \
        -c Release --no-restore

RUN dotnet publish src/RegionalMobilityOptimizer.Cli/RegionalMobilityOptimizer.Cli.csproj \
        -c Release \
        --no-build \
        --no-restore \
        -o /publish


FROM build AS dotnet-validation

COPY scripts/Test-Cli.ps1 ./scripts/Test-Cli.ps1

RUN command -v pwsh

CMD ["dotnet", "test", "--solution", "RegionalMobilityOptimizer.slnx", "-c", "Release", "--no-build", "--minimum-expected-tests", "190"]


FROM docker.io/library/python@sha256:d98cc29d3266e535dd9da1099688d9cb3ca4753813571e071763d17725460962 AS python-validation

ENV PYTHONDONTWRITEBYTECODE=1 \
    PYTHONUNBUFFERED=1

WORKDIR /workspace

COPY scripts/research/inspect_gtfs.py \
     scripts/research/test_inspect_gtfs.py \
     ./scripts/research/

COPY scripts/research/gtfs-ingestion/validate_gtfs_ingestion.py \
     ./scripts/research/gtfs-ingestion/

CMD ["python", "-B", "scripts/research/test_inspect_gtfs.py"]


FROM mcr.microsoft.com/dotnet/runtime@sha256:5248d1fe87c7a74753b99db96a1509850cd22329285e614a2b58a21956ab785d AS runtime

WORKDIR /app

COPY --from=build /publish/ ./

USER app

ENTRYPOINT ["dotnet", "RegionalMobilityOptimizer.Cli.dll"]
