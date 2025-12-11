param(
    [string]$MeterType = "hydro",
    [string]$MeterId,
    [string]$MeterName
)

$scriptDir    = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent (Split-Path -Parent $scriptDir)

$parametersScriptsDir = Join-Path $solutionRoot "parameters"
$pidsFile             = Join-Path $parametersScriptsDir "pids.txt"
$logsDir              = Join-Path $solutionRoot "logs\parameters"

$originalLocation = Get-Location

Write-Host "=== Dynamic Scaling: ADD Simulator (PowerShell) ==="
Write-Host "Solution root : $solutionRoot"
Write-Host "PIDs file     : $pidsFile"
Write-Host "Logs dir      : $logsDir"
Write-Host "MeterType     : $MeterType"
Write-Host ""

if (-not (Test-Path $pidsFile)) {
    Write-Error "PID file not found: $pidsFile. Is the system running via parameters/start-all?"
    return
}

try {
    $pids = Get-Content $pidsFile | Where-Object { $_ -match '^\d+$' }

    if (-not $pids -or $pids.Count -lt 2) {
        Write-Error "PID file does not contain enough entries (need at least clock + aggregator)."
        return
    }

    $simulatorsCount = $pids.Count - 2
    $nextIndex       = $simulatorsCount + 1

    if (-not $MeterId -or $MeterId.Trim() -eq "") {
        $MeterId = "{0}-{1:D3}" -f $MeterType, $nextIndex
    }

    if (-not $MeterName -or $MeterName.Trim() -eq "") {
        $MeterName = "$MeterType #$nextIndex (dynamic)"
    }

    Write-Host "New simulator:"
    Write-Host "  Id   = $MeterId"
    Write-Host "  Name = $MeterName"
    Write-Host ""

    if (-not (Test-Path $logsDir)) {
        New-Item -ItemType Directory -Path $logsDir | Out-Null
    }

    $simLog = Join-Path $logsDir ("sim-" + $MeterId + ".log")

    Set-Location $solutionRoot

    $args = @(
        "run",
        "--project", ".\SimulatorHost\SimulatorHost.csproj",
        "--no-build",
        "--",
        "--meter", $MeterType,
        "--id", $MeterId,
        "--name", "`"$MeterName`""
    ) -join " "

    Write-Host "Starting SimulatorHost with:"
    Write-Host "  dotnet $args"
    Write-Host "  log: $simLog"
    Write-Host ""

    $sim = Start-Process -FilePath "dotnet" `
        -ArgumentList $args `
        -RedirectStandardOutput $simLog `
        -PassThru

    $newPid = $sim.Id
    Add-Content -Path $pidsFile -Value $newPid

    Write-Host "-> Started SimulatorHost (PID=$newPid) for meterId=$MeterId"
    Write-Host "Updated PIDs file: $pidsFile"
}
finally {
    Set-Location $originalLocation
}
