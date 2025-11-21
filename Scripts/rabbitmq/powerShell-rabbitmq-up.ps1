param(
    [switch]$Recreate = $false
)

# Diretório deste script: ...\Scripts\rabbitmq
$scriptDir    = Split-Path -Parent $MyInvocation.MyCommand.Path
# Raiz da solução: sobe um nível (rabbitmq -> Scripts -> root)
$solutionRoot = Split-Path -Parent $scriptDir

$originalLocation = Get-Location

Write-Host "=== RabbitMQ UP (PowerShell) ==="
Write-Host "Solution root : $solutionRoot"
Write-Host ""

try {
    Set-Location $solutionRoot

    if ($Recreate) {
        Write-Host "Recreate flag set -> docker compose down"
        docker compose down
    }

    Write-Host "Starting rabbitmq service from docker-compose.yml..."
    docker compose up -d rabbitmq

    Write-Host ""
    Write-Host "RabbitMQ is starting on:"
    Write-Host "  AMQP  : amqp://guest:guest@localhost:5672"
    Write-Host "  UI    : http://localhost:15672  (guest/guest)"
}
finally {
    Set-Location $originalLocation
}
