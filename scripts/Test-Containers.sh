#!/usr/bin/env bash

set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

DOTNET_IMAGE="${RMO_DOTNET_IMAGE:-rmo:phase3-dotnet-validation}"
PYTHON_IMAGE="${RMO_PYTHON_IMAGE:-rmo:phase3-python-validation}"
RUNTIME_IMAGE="${RMO_RUNTIME_IMAGE:-rmo:phase3-runtime}"

TEMP="$(mktemp -d)"
trap 'rm -rf -- "$TEMP"' EXIT

fail() {
    echo "FAIL: $*" >&2
    exit 1
}

run_container() {
    docker run --rm --pull never --network none "$@"
}

echo "=== C# regression ==="

run_container \
    --entrypoint dotnet "$DOTNET_IMAGE" \
    test --solution RegionalMobilityOptimizer.slnx \
    -c Release --no-build --minimum-expected-tests 190

echo "=== CLI functional regression ==="

run_container \
    --entrypoint pwsh "$DOTNET_IMAGE" \
    -NoLogo -NoProfile -File scripts/Test-Cli.ps1

echo "=== Python regression ==="

run_container \
    --entrypoint python "$PYTHON_IMAGE" \
    -B scripts/research/test_inspect_gtfs.py

echo "=== Runtime CLI regression ==="

printf '%s\n' \
    'Regional Mobility Optimizer' \
    'Usage: RegionalMobilityOptimizer.Cli [--help]' \
    'The analysis engine has not been implemented yet.' \
    > "$TEMP/help-expected.txt"

printf '%s\n' \
    'Error: Unsupported arguments. Use --help.' \
    > "$TEMP/error-expected.txt"

check_help() {
    run_container "$RUNTIME_IMAGE" "$@" \
        > "$TEMP/stdout.txt" \
        2> "$TEMP/stderr.txt"

    cmp "$TEMP/help-expected.txt" "$TEMP/stdout.txt"

    [[ ! -s "$TEMP/stderr.txt" ]] \
        || fail "Unexpected help standard error."
}

check_invalid() {
    local code

    if run_container "$RUNTIME_IMAGE" "$@" \
        > "$TEMP/stdout.txt" \
        2> "$TEMP/stderr.txt"
    then
        code=0
    else
        code=$?
    fi

    [[ "$code" -eq 2 ]] \
        || fail "Unexpected exit code: $code"

    [[ ! -s "$TEMP/stdout.txt" ]] \
        || fail "Unexpected standard output."

    cmp "$TEMP/error-expected.txt" "$TEMP/stderr.txt"
}

check_help
check_help --help

check_invalid unknown
check_invalid --help extra
check_invalid unknown --h
check_invalid --help --help --help
check_invalid --HELP

echo "PASS: Seven published runtime CLI cases."

echo "=== Runtime security boundary ==="

RUNTIME_UID="$(
    run_container --entrypoint id "$RUNTIME_IMAGE" -u
)"

[[ "$RUNTIME_UID" =~ ^[0-9]+$ ]] \
    || fail "Invalid runtime UID."

[[ "$RUNTIME_UID" -ne 0 ]] \
    || fail "Runtime user is root."

SDKS="$(
    run_container --entrypoint dotnet \
        "$RUNTIME_IMAGE" --list-sdks
)"

[[ -z "$SDKS" ]] \
    || fail "Unexpected SDK in runtime image."

echo "PASS: Non-root runtime identity."
echo "PASS: SDK absent."

echo "=== Synthetic build context audit ==="

CONTEXT="$TEMP/context"
EXPORT="$TEMP/export"

mkdir -p "$CONTEXT"

cp "$ROOT/.dockerignore" "$CONTEXT/.dockerignore"

ALLOWED=(
    global.json
    RegionalMobilityOptimizer.slnx
    src/Module/Allowed.cs
    src/Module/Module.csproj
    tests/Unit/Allowed.cs
    tests/Unit/Unit.csproj
    tests/Unit/xunit.runner.json
    scripts/Test-Cli.ps1
    scripts/research/inspect_gtfs.py
    scripts/research/test_inspect_gtfs.py
    scripts/research/gtfs-ingestion/GtfsValidationProbe.csproj
    scripts/research/gtfs-ingestion/Program.cs
    scripts/research/gtfs-ingestion/validate_gtfs_ingestion.py
)

DENIED=(
    .env
    .env.local
    .git/config
    README.md
    docs/example.md
    data/example.zip
    artifacts/results.json
    private/Secret.cs
    src/Module/bin/Excluded.cs
    src/Module/obj/Excluded.cs
    tests/Unit/TestResults/Excluded.cs
    src/Module/.git/Excluded.cs
    src/Module/.env
    src/Module/example.csv
    src/Module/example.zip
    src/Module/example.pem
    src/Module/example.key
    scripts/research/unapproved.py
)

for relative in "${ALLOWED[@]}" "${DENIED[@]}"; do
    mkdir -p "$(dirname "$CONTEXT/$relative")"

    printf 'Synthetic audit fixture\n' \
        > "$CONTEXT/$relative"
done

printf '%s\n' "${ALLOWED[@]}" \
    | LC_ALL=C sort > "$TEMP/expected.txt"

printf 'FROM scratch\nCOPY . /\n' \
    > "$CONTEXT/Dockerfile"

docker buildx build \
    --platform linux/amd64 \
    --network none \
    --no-cache \
    --progress plain \
    --output "type=local,dest=$EXPORT" \
    "$CONTEXT"

find "$EXPORT" -type f -printf '%P\n' \
    | LC_ALL=C sort > "$TEMP/actual.txt"

diff -u "$TEMP/expected.txt" "$TEMP/actual.txt"

for relative in "${DENIED[@]}"; do
    [[ ! -e "$EXPORT/$relative" ]] \
        || fail "Excluded fixture found: $relative"
done

find "$EXPORT" ! -type d ! -type f -print \
    > "$TEMP/special-files.txt"

[[ ! -s "$TEMP/special-files.txt" ]] \
    || fail "Unexpected special files."

echo "PASS: All 13 expected files present."
echo "PASS: All 18 excluded fixtures absent."
echo "PASS: Exact synthetic build context."
echo "PASS: All containerized regression checks."
