#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"

cd "${SOLUTION_ROOT}"

echo "=== RabbitMQ DOWN (bash) ==="
echo "Solution root : ${SOLUTION_ROOT}"
echo

# Pára e remove o serviço rabbitmq.
# Se quiseres ser mais agressivo, podes usar `docker compose down -v`
docker compose down

echo "RabbitMQ has been stopped."
