$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$pidsFile  = Join-Path $scriptDir 'demo-pids.txt'

Write-Host '=== Stopping demo grid ==='

if (-not (Test-Path $pidsFile)) {
    Write-Warning "PID file not found: $pidsFile. Nothing to stop?"
    return
}

$pids = Get-Content $pidsFile | Where-Object { $_ -match '^\d+$' }

if (-not $pids -or $pids.Count -eq 0) {
    Write-Warning "No PIDs found in $pidsFile."
}
else {
    foreach ($processId in $pids) {
        try {
            Write-Host "Stopping PID=$processId..."
            Stop-Process -Id $processId -Force -ErrorAction Stop
        }
        catch {
            Write-Warning "Could not stop PID=$processId (might already be exited): $_"
        }
    }
}

Remove-Item $pidsFile -ErrorAction SilentlyContinue
Write-Host 'All demo processes stopped.'
