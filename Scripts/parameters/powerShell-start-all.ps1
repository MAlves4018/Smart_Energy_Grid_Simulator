param(
    [int]$Simulators = 10,
    [string]$MeterType = "hydro",
    [switch]$Build = $true
)

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent (Split-Path -Parent $scriptDir)

$logsRoot = Join-Path $solutionRoot "logs"
$logsDir  = Join-Path $logsRoot "parameters"

$pidsFile = Join-Path $scriptDir "pids.txt"

$originalLocation = Get-Location
Set-Location $solutionRoot

if (-not (Test-Path $logsRoot)) {
    New-Item -ItemType Directory -Path $logsRoot | Out-Null
}
if (-not (Test-Path $logsDir)) {
    New-Item -ItemType Directory -Path $logsDir | Out-Null
}
else {
    Write-Host "Cleaning previous log files in $logsDir"
    Get-ChildItem $logsDir -Filter *.log -ErrorAction SilentlyContinue |
        Remove-Item -Force -ErrorAction SilentlyContinue
}

if (Test-Path $pidsFile) {
    Remove-Item $pidsFile
}

Write-Host "=== Starting distributed simulation ==="
Write-Host "Solution root: $solutionRoot"
Write-Host "Simulators: $Simulators (type=$MeterType)"
Write-Host ""


if ($Build) {
    Write-Host "Building solution once (dotnet build)..."
    dotnet build "Energy Meter Simulation.sln" | Write-Host
    Write-Host ""
}

function Register-Process {
    param(
        [int]$ProcessId,
        [string]$Name
    )

    Add-Content -Path $pidsFile -Value $ProcessId
    Write-Host " -> Started $Name (PID=$ProcessId)"
}

Write-Host "Starting ClockService..."
$clockLog = Join-Path $logsDir "clock.log"
$clock = Start-Process `
    -FilePath "dotnet" `
    -ArgumentList "run --project .\ClockService\ClockService.csproj --no-build" `
    -RedirectStandardOutput $clockLog `
    -PassThru
Register-Process -ProcessId $clock.Id -Name "ClockService"

Write-Host "Starting Aggregator..."
$aggLog = Join-Path $logsDir "aggregator.log"
$agg = Start-Process `
    -FilePath "dotnet" `
    -ArgumentList "run --project .\Aggregator\Aggregator.csproj --no-build" `
    -RedirectStandardOutput $aggLog `
    -PassThru
Register-Process -ProcessId $agg.Id -Name "Aggregator"

Write-Host "Starting SimulatorHost instances..."

for ($i = 1; $i -le $Simulators; $i++) {
    $id        = "{0:D3}" -f $i
    $meterId   = "$MeterType-$id"
    $meterName = "$MeterType #$id"
    $simLog    = Join-Path $logsDir "sim-$meterId.log"

    $args = @(
        "run",
        "--project", ".\SimulatorHost\SimulatorHost.csproj",
        "--no-build",
        "--",
        "--meter", $MeterType,
        "--id", $meterId,
        "--name", "`"$meterName`""
    ) -join " "

    $sim = Start-Process `
        -FilePath "dotnet" `
        -ArgumentList $args `
        -RedirectStandardOutput $simLog `
        -PassThru

    Register-Process -ProcessId $sim.Id -Name "SimulatorHost ($meterId)"
}

Write-Host ""
Write-Host "All processes started. PIDs stored in $pidsFile"
Write-Host "Logs in $logsDir"
Set-Location $OriginalLocation