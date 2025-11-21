#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"

PIDS_FILE="${SCRIPT_DIR}/pids.txt"

cd "${SOLUTION_ROOT}"

echo "=== Stopping distributed simulation (bash) ==="

if [[ ! -f "${PIDS_FILE}" ]]; then
  echo "PID file not found: ${PIDS_FILE}. Nothing to stop?"
  exit 0
fi

while read -r pid; do
  if [[ -n "${pid}" ]]; then
    echo "Stopping PID=${pid}..."
    kill "${pid}" 2>/dev/null || echo "PID ${pid} already exited."
  fi
done < "${PIDS_FILE}"

rm -f "${PIDS_FILE}"

echo "All recorded processes have been requested to stop."
