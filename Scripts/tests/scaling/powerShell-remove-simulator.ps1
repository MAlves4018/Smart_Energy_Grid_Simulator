param(
    [int]$SimulatorIndex = 1,
    [switch]$Force
)

$scriptDir    = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent (Split-Path -Parent $scriptDir)

$parametersScriptsDir = Join-Path $solutionRoot "parameters"
$pidsFile             = Join-Path $parametersScriptsDir "pids.txt"

Write-Host "=== Dynamic Scaling: REMOVE Simulator (PowerShell) ==="
Write-Host "Solution root   : $solutionRoot"
Write-Host "PIDs file       : $pidsFile"
Write-Host "SimulatorIndex  : $SimulatorIndex (1-based among simulators)"
Write-Host ""

if (-not (Test-Path $pidsFile)) {
    Write-Error "PID file not found: $pidsFile. Is the system running?"
    return
}

$pids = Get-Content $pidsFile | Where-Object { $_ -match '^\d+$' }

if (-not $pids -or $pids.Count -lt 3) {
    Write-Error "Need at least clock + aggregator + one simulator."
    return
}

$simulatorsCount = $pids.Count - 2
if ($SimulatorIndex -lt 1 -or $SimulatorIndex -gt $simulatorsCount) {
    Write-Error "SimulatorIndex=$SimulatorIndex out of range. Total simulators: $simulatorsCount"
    return
}

$simZeroBasedIndex = 2 + ($SimulatorIndex - 1)
$targetPid = [int]$pids[$simZeroBasedIndex]

Write-Host "Target simulator PID: $targetPid"

try {
    if ($Force) {
        Write-Host "Stopping simulator (PID=$targetPid) with -Force..."
        Stop-Process -Id $targetPid -Force -ErrorAction Stop
    }
    else {
        Write-Host "Stopping simulator (PID=$targetPid)..."
        Stop-Process -Id $targetPid -ErrorAction Stop
    }
}
catch {
    Write-Warning "Could not stop PID=$targetPid (might already be exited): $_"
}

$newPids = @()
for ($i = 0; $i -lt $pids.Count; $i++) {
    if ($i -ne $simZeroBasedIndex) {
        $newPids += $pids[$i]
    }
}

$newPids | Set-Content -Path $pidsFile

Write-Host ""
Write-Host "Simulator removal completed."
Write-Host "Updated PIDs file: $pidsFile"
Write-Host "Clock + Aggregator + remaining simulators stay running."
