param(
    [int]$SimulatorIndex = 1  # 1 = primeiro simulador, 2 = segundo, etc.
)

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent (Split-Path -Parent $scriptDir)

$parametersScriptsDir = Join-Path $solutionRoot "parameters"
$pidsFile             = Join-Path $parametersScriptsDir "pids.txt"

Write-Host "=== Failure Scenario: Simulator Crash (PowerShell) ==="
Write-Host "Solution root : $solutionRoot"
Write-Host "PIDs file     : $pidsFile"
Write-Host "Target simulator index (1-based): $SimulatorIndex"
Write-Host ""

if (-not (Test-Path $pidsFile)) {
    Write-Error "PID file not found: $pidsFile. Is the system running via parameters/start-all?"
    return
}

$pids = Get-Content $pidsFile | Where-Object { $_ -match '^\d+$' }

if (-not $pids -or $pids.Count -lt 3) {
    Write-Error "PID file does not contain enough entries (need at least clock, aggregator and one simulator)."
    return
}

$simIndexZeroBased = 2 + ($SimulatorIndex - 1)

if ($simIndexZeroBased -ge $pids.Count) {
    Write-Error "SimulatorIndex=$SimulatorIndex out of range. Total simulators: $($pids.Count - 2)"
    return
}

$targetPid = [int]$pids[$simIndexZeroBased]
Write-Host "Target simulator PID: $targetPid"

try {
    Write-Host "Stopping simulator (PID=$targetPid)..."
    Stop-Process -Id $targetPid -Force -ErrorAction Stop
}
catch {
    Write-Warning "Could not stop PID=$targetPid (might already be exited): $_"
}

$newPids = @()
for ($i = 0; $i -lt $pids.Count; $i++) {
    if ($i -ne $simIndexZeroBased) {
        $newPids += $pids[$i]
    }
}

$newPids | Set-Content -Path $pidsFile

Write-Host ""
Write-Host "Simulator crash scenario applied."
Write-Host "Updated PIDs file: $pidsFile"
Write-Host "Clock + Aggregator + remaining simulators continuam em execução."
