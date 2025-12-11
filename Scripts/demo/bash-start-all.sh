#!/usr/bin/env bash
set -euo pipefail

echo "=== DEMO GRID (bash) ==="

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"

LOGS_ROOT="${SOLUTION_ROOT}/logs"
LOGS_DIR="${LOGS_ROOT}/demo"

PIDS_FILE="${SCRIPT_DIR}/demo-pids.txt"

echo "SCRIPT_DIR    : ${SCRIPT_DIR}"
echo "SOLUTION_ROOT : ${SOLUTION_ROOT}"
echo "LOGS_ROOT     : ${LOGS_ROOT}"
echo "LOGS_DIR      : ${LOGS_DIR}"
echo

mkdir -p "${LOGS_DIR}"
rm -f "${PIDS_FILE}"
rm -f "${LOGS_DIR}"/*.log 2>/dev/null || true

echo "Starting demo grid: ClockService + Aggregator + 3 simulators"

register_pid() {
  echo "$1" >> "${PIDS_FILE}"
  echo " -> Started $2 (PID=$1)"
}

cd "${SOLUTION_ROOT}"

dotnet run --project "${SOLUTION_ROOT}/ClockService/ClockService.csproj" --no-build \
  > "${LOGS_DIR}/clock.log" 2>&1 &
register_pid $! "ClockService"

dotnet run --project "${SOLUTION_ROOT}/Aggregator/Aggregator.csproj" --no-build \
  > "${LOGS_DIR}/aggregator.log" 2>&1 &
register_pid $! "Aggregator"

declare -A METER_IDS=(
  ["hydro"]="hydro-001"
  ["solar"]="solar-001"
  ["wind"]="wind-001"
)

for type in "hydro" "solar" "wind"; do
  id="${METER_IDS[$type]}"
  log_file="${LOGS_DIR}/sim-${id}.log"

  dotnet run --project "${SOLUTION_ROOT}/SimulatorHost/SimulatorHost.csproj" --no-build \
    -- --meter "${type}" --id "${id}" --name "${type} One" \
    > "${log_file}" 2>&1 &

  register_pid $! "SimulatorHost (${id})"
done

echo "=== Demo grid started ==="
echo "PIDs stored in ${PIDS_FILE}"
echo "Logs in ${LOGS_DIR}"
