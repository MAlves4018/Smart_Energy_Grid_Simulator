#!/usr/bin/env bash
set -euo pipefail

# Diretório deste script: .../Scripts/rabbitmq
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# Raiz da solução: sobe um nível (rabbitmq -> Scripts -> root)
SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"

cd "${SOLUTION_ROOT}"

echo "=== RabbitMQ UP (bash) ==="
echo "Solution root : ${SOLUTION_ROOT}"
echo "Using docker-compose.yml in this folder"
echo

# Sobe o serviço rabbitmq definido no docker-compose.yml
docker compose up -d rabbitmq

echo
echo "RabbitMQ is starting on:"
echo "  AMQP  : amqp://guest:guest@localhost:5672"
echo "  UI    : http://localhost:15672  (guest/guest)"
