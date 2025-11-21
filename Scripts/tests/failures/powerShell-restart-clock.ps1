param(
    [string]$LogsSubdir = "parameters"
)

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent (Split-Path -Parent $scriptDir)

$parametersScriptsDir = Join-Path $solutionRoot "\parameters"
$pidsFile             = Join-Path $parametersScriptsDir "pids.txt"
$logsRoot             = Join-Path $solutionRoot "logs"
$logsDir              = Join-Path $logsRoot $LogsSubdir

$originalLocation = Get-Location

Write-Host "=== Failure Scenario: Clock Service Restart (PowerShell) ==="
Write-Host "Solution root : $solutionRoot"
Write-Host "PIDs file     : $pidsFile"
Write-Host "Logs dir      : $logsDir"
Write-Host ""

if (-not (Test-Path $pidsFile)) {
    Write-Error "PID file not found: $pidsFile. Is the system running via parameters/start-all?"
    return
}

try {
    $pids = Get-Content $pidsFile | Where-Object { $_ -match '^\d+$' }

    if (-not $pids -or $pids.Count -lt 1) {
        Write-Error "PID file does not contain enough entries."
        return
    }

    $oldClockPid = [int]$pids[0]
    Write-Host "Current ClockService PID: $oldClockPid"

    try {
        Write-Host "Stopping ClockService (PID=$oldClockPid)..."
        Stop-Process -Id $oldClockPid -Force -ErrorAction Stop
    }
    catch {
        Write-Warning "Could not stop PID=$oldClockPid (might already be exited): $_"
    }

    Set-Location $solutionRoot

    if (-not (Test-Path $logsDir)) {
        New-Item -ItemType Directory -Path $logsDir | Out-Null
    }

    $clockLog = Join-Path $logsDir "clock.log"
    Write-Host "Starting new ClockService instance..."
    $clock = Start-Process -FilePath "dotnet" `
        -ArgumentList "run --project .\ClockService\ClockService.csproj --no-build" `
        -RedirectStandardOutput $clockLog `
        -PassThru

    $newClockPid = $clock.Id
    Write-Host "New ClockService PID: $newClockPid"

    $newPids = @($newClockPid.ToString()) + $pids[1..($pids.Count - 1)]
    $newPids | Set-Content -Path $pidsFile

    Write-Host ""
    Write-Host "ClockService restart completed."
    Write-Host "Updated PIDs file: $pidsFile"
}
finally {
    Set-Location $originalLocation
}
