$scriptDir    = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent $scriptDir
$originalLocation = Get-Location
Set-Location $solutionRoot

$pidsFile = Join-Path $scriptDir "pids.txt"

Write-Host "=== Stopping distributed simulation ==="

if (-not (Test-Path $pidsFile)) {
    Write-Warning "PID file not found: $pidsFile. Nothing to stop?"
    return
}

$pids = Get-Content $pidsFile | Where-Object { $_ -match '^\d+$' }

if (-not $pids -or $pids.Count -eq 0) {
    Write-Warning "No PIDs found in $pidsFile."
    return
}

foreach ($processId in $pids) {
    try {
        Write-Host "Stopping process PID=$processId..."
        Stop-Process -Id $processId -Force -ErrorAction Stop
    }
    catch {
        Write-Warning "Failed to stop PID=$processId (might already be exited): $_"
    }
}

Remove-Item $pidsFile -ErrorAction SilentlyContinue

Write-Host "All recorded processes have been requested to stop."
Set-Location $OriginalLocation