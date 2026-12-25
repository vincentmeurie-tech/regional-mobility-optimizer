$ErrorActionPreference = "Stop"

$ProjectRoot = (Resolve-Path (
    Join-Path $PSScriptRoot ".."
)).Path

$Dll = Join-Path $ProjectRoot `
    "src/RegionalMobilityOptimizer.Cli/bin/Release/net10.0/RegionalMobilityOptimizer.Cli.dll"

if (-not (Test-Path -LiteralPath $Dll -PathType Leaf)) {
    throw "CLI assembly not found. Build the Release configuration first."
}

$ExpectedHelp = (
    "Regional Mobility Optimizer",
    "Usage: RegionalMobilityOptimizer.Cli [--help]",
    "The analysis engine has not been implemented yet.",
    ""
) -join [Environment]::NewLine

$ExpectedError = (
    "Error: Unsupported arguments. Use --help." +
    [Environment]::NewLine
)

$Cases = @(
    @{ Id = "CLI-001"; CliArgs = @(); Expected = 0 },
    @{ Id = "CLI-002"; CliArgs = @("--help"); Expected = 0 },
    @{ Id = "CLI-003"; CliArgs = @("unknown"); Expected = 2 },
    @{ Id = "CLI-004"; CliArgs = @("--help", "extra"); Expected = 2 },
    @{ Id = "CLI-005"; CliArgs = @("unknown", "--h"); Expected = 2 },
    @{ Id = "CLI-006"; CliArgs = @("--help", "--help", "--help"); Expected = 2 },
    @{ Id = "CLI-007"; CliArgs = @("--HELP"); Expected = 2 }
)

$Dotnet = (Get-Command dotnet).Source

foreach ($Case in $Cases) {

    $Info = New-Object System.Diagnostics.ProcessStartInfo

    $Info.FileName = $Dotnet

    $Info.Arguments = '"{0}" {1}' -f `
        $Dll, ($Case.CliArgs -join " ")

    $Info.UseShellExecute = $false
    $Info.RedirectStandardOutput = $true
    $Info.RedirectStandardError = $true
    $Info.CreateNoWindow = $true

    $Process = [System.Diagnostics.Process]::Start($Info)

    try {

        $StdoutTask = $Process.StandardOutput.ReadToEndAsync()
        $StderrTask = $Process.StandardError.ReadToEndAsync()

        if (-not $Process.WaitForExit(30000)) {
            $Process.Kill()
            throw "$($Case.Id): Process timed out."
        }

        $Stdout = $StdoutTask.GetAwaiter().GetResult()
        $Stderr = $StderrTask.GetAwaiter().GetResult()

        if ($Process.ExitCode -ne $Case.Expected) {

            throw "$($Case.Id): Unexpected exit code."

        }

        if ($Case.Expected -eq 0) {

            if (
                ($Stdout -cne $ExpectedHelp) -or
                ($Stderr -cne "")
            ) {
                throw "$($Case.Id): Unexpected help output."
            }

        } else {

            if (
                ($Stdout -cne "") -or
                ($Stderr -cne $ExpectedError)
            ) {
                throw "$($Case.Id): Unexpected error output."
            }

        }

        Write-Output "PASS: $($Case.Id)"

    } finally {

        $Process.Dispose()

    }

}

Write-Output "PASS: All $($Cases.Count) CLI functional tests."
