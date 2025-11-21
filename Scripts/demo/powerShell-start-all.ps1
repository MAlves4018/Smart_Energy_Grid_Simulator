$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent (Split-Path -Parent $scriptDir)

$logsRoot = Join-Path $solutionRoot "logs"
$logsDir  = Join-Path $logsRoot "demo"

$pidsFile = Join-Path $scriptDir "demo-pids.txt"

if (-not (Test-Path $logsRoot)) {
    New-Item -ItemType Directory -Path $logsRoot | Out-Null
}
if (-not (Test-Path $logsDir)) {
    New-Item -ItemType Directory -Path $logsDir | Out-Null
}

if (Test-Path $pidsFile) {
    Remove-Item $pidsFile
}

Write-Host "=== Demo Grid: Starting Clock + Aggregator + 3 simulators ==="
Write-Host "Solution root: $solutionRoot"
Write-Host "Logs dir     : $logsDir"
Write-Host ""

function Register-Process {
    param(
        [int]$ProcessId,
        [string]$Name
    )

    Add-Content -Path $pidsFile -Value $ProcessId
    Write-Host " -> Started $Name (PID=$ProcessId)"
}

$originalLocation = Get-Location

try {
    Set-Location $solutionRoot

    $clockLog = Join-Path $logsDir "clock.log"
    $clock = Start-Process -FilePath "dotnet" `
        -ArgumentList "run --project .\ClockService\ClockService.csproj --no-build" `
        -RedirectStandardOutput $clockLog `
        -PassThru
    Register-Process -ProcessId $clock.Id -Name "ClockService"

    $aggLog = Join-Path $logsDir "aggregator.log"
    $agg = Start-Process -FilePath "dotnet" `
        -ArgumentList "run --project .\Aggregator\Aggregator.csproj --no-build" `
        -RedirectStandardOutput $aggLog `
        -PassThru
    Register-Process -ProcessId $agg.Id -Name "Aggregator"

    $meters = @(
        @{ Type="hydro"; Id="hydro-001"; Name="Hydro One" },
        @{ Type="solar"; Id="solar-001"; Name="Solar One" },
        @{ Type="wind";  Id="wind-001";  Name="Wind One" }
    )

    foreach ($m in $meters) {
        $simLog = Join-Path $logsDir ("sim-" + $m.Id + ".log")

        $args = @(
            "run",
            "--project", ".\SimulatorHost\SimulatorHost.csproj",
            "--no-build",
            "--",
            "--meter", $m.Type,
            "--id", $m.Id,
            "--name", "`"$($m.Name)`""
        ) -join " "

        $sim = Start-Process -FilePath "dotnet" `
            -ArgumentList $args `
            -RedirectStandardOutput $simLog `
            -PassThru

        Register-Process -ProcessId $sim.Id -Name "SimulatorHost ($($m.Id))"
    }

    Write-Host ""
    Write-Host "=== Demo grid started ==="
    Write-Host "PIDs stored at $pidsFile"
    Write-Host "Logs in $logsDir"
}
finally {
    Set-Location $originalLocation
}
