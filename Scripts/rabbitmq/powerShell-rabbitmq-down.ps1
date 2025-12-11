# Diretório deste script: ...\Scripts\rabbitmq
$scriptDir    = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent $scriptDir

$originalLocation = Get-Location

Write-Host "=== RabbitMQ DOWN (PowerShell) ==="
Write-Host "Solution root : $solutionRoot"
Write-Host ""

try {
    Set-Location $solutionRoot

    docker compose down

    Write-Host "RabbitMQ has been stopped."
}
finally {
    Set-Location $originalLocation
}
