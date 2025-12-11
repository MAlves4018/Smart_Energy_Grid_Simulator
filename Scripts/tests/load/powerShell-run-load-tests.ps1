param(
    [int[]]$SimulatorSets = @(5, 20, 50),
    [string]$MeterType = "hydro",
    [int]$DurationSeconds = 60
)

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path (Split-Path (Split-Path $scriptDir))

$parametersScriptsDir = Join-Path $solutionRoot "Scripts\parameters"
$logsParametersDir    = Join-Path $solutionRoot "logs\parameters"
$loadTestsRoot        = Join-Path $solutionRoot "logs\load-tests"

$startScript = Join-Path $parametersScriptsDir "powerShell-start-all.ps1"
$stopScript  = Join-Path $parametersScriptsDir "powerShell-stop-all.ps1"

$originalLocation = Get-Location

Write-Host "=== Load Testing (PowerShell) ==="
Write-Host "Solution root   : $solutionRoot"
Write-Host "Parameters logs : $logsParametersDir"
Write-Host "Load tests root : $loadTestsRoot"
Write-Host ""

try {
    if (-not (Test-Path $loadTestsRoot)) {
        New-Item -ItemType Directory -Path $loadTestsRoot | Out-Null
    }

    Set-Location $solutionRoot

    $first = $true

    foreach ($n in $SimulatorSets) {
        Write-Host ""
        Write-Host "=== Scenario: $n simulators (meterType=$MeterType) ==="

        $scenarioDir = Join-Path $loadTestsRoot ("sim-" + $n)
        if (-not (Test-Path $scenarioDir)) {
            New-Item -ItemType Directory -Path $scenarioDir | Out-Null
        }

        if (Test-Path $logsParametersDir) {
            Get-ChildItem $logsParametersDir -Filter *.log -ErrorAction SilentlyContinue |
                Remove-Item -Force -ErrorAction SilentlyContinue
        }

        $buildFlag = $first
        $first = $false

        Write-Host "-> Starting system with $n simulators..."
        & $startScript -Simulators $n -MeterType $MeterType -Build:$buildFlag

        $startTime = Get-Date
        Write-Host "   Running for $DurationSeconds seconds..."
        Start-Sleep -Seconds $DurationSeconds
        $endTime = Get-Date

        Write-Host "-> Stopping system..."
        & $stopScript

        if (Test-Path $logsParametersDir) {
            Get-ChildItem $logsParametersDir -Filter *.log -ErrorAction SilentlyContinue |
                Copy-Item -Destination $scenarioDir -Force
        }

        $metaFile = Join-Path $scenarioDir "run-info.txt"
        @(
            "Scenario: $n simulators (meterType=$MeterType)",
            "Start:    $startTime",
            "End:      $endTime",
            "Duration: $DurationSeconds seconds"
        ) | Set-Content -Path $metaFile

        Write-Host "   Logs copied to: $scenarioDir"
        Write-Host "   Meta-info:      $metaFile"
    }

    Write-Host ""
    Write-Host "=== Load testing finished ==="
    Write-Host "Check logs under: $loadTestsRoot"
}
finally {
    Set-Location $originalLocation
}
