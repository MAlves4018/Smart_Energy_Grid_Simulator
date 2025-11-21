#!/usr/bin/env bash
set -euo pipefail

METER_TYPE="${1:-hydro}"
METER_ID="${2:-}"
METER_NAME="${3:-}"

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../../.." && pwd)"

PARAM_SCRIPTS_DIR="${SOLUTION_ROOT}/parameters"
PIDS_FILE="${PARAM_SCRIPTS_DIR}/pids.txt"
LOGS_DIR="${SOLUTION_ROOT}/logs/parameters"

echo "=== Dynamic Scaling: ADD Simulator (bash) ==="
echo "SOLUTION_ROOT : ${SOLUTION_ROOT}"
echo "PIDS_FILE     : ${PIDS_FILE}"
echo "LOGS_DIR      : ${LOGS_DIR}"
echo "METER_TYPE    : ${METER_TYPE}"
echo

if [[ ! -f "${PIDS_FILE}" ]]; then
  echo "ERROR: PID file not found: ${PIDS_FILE}"
  echo "Is the system running via Scripts/parameters/bash-start-all.sh?"
  exit 1
fi

mapfile -t PIDS < "${PIDS_FILE}"

if (( ${#PIDS[@]} < 2 )); then
  echo "ERROR: PID file does not contain enough entries (need at least clock + aggregator)."
  exit 1
fi

simulators_count=$(( ${#PIDS[@]} - 2 ))
next_index=$(( simulators_count + 1 ))

if [[ -z "${METER_ID}" ]]; then
  printf -v METER_ID "%s-%03d" "${METER_TYPE}" "${next_index}"
fi

if [[ -z "${METER_NAME}" ]]; then
  METER_NAME="${METER_TYPE} #${next_index} (dynamic)"
fi

echo "New simulator:"
echo "  Id   = ${METER_ID}"
echo "  Name = ${METER_NAME}"
echo

mkdir -p "${LOGS_DIR}"
sim_log="${LOGS_DIR}/sim-${METER_ID}.log"

cd "${SOLUTION_ROOT}"

echo "Starting SimulatorHost..."
echo "  log: ${sim_log}"

dotnet run --project "${SOLUTION_ROOT}/SimulatorHost/SimulatorHost.csproj" --no-build \
  -- --meter "${METER_TYPE}" --id "${METER_ID}" --name "${METER_NAME}" \
  > "${sim_log}" 2>&1 &

new_pid=$!
echo "${new_pid}" >> "${PIDS_FILE}"

echo "-> Started SimulatorHost (PID=${new_pid}) for meterId=${METER_ID}"
echo "Updated PIDs file: ${PIDS_FILE}"
