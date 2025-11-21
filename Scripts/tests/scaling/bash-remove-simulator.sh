#!/usr/bin/env bash
set -euo pipefail

SIMULATOR_INDEX="${1:-1}"  # 1 = primeiro simulador, 2 = segundo, ...

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../../.." && pwd)"

PARAM_SCRIPTS_DIR="${SOLUTION_ROOT}/parameters"
PIDS_FILE="${PARAM_SCRIPTS_DIR}/pids.txt"

echo "=== Dynamic Scaling: REMOVE Simulator (bash) ==="
echo "SOLUTION_ROOT    : ${SOLUTION_ROOT}"
echo "PIDS_FILE        : ${PIDS_FILE}"
echo "SIMULATOR_INDEX  : ${SIMULATOR_INDEX}"
echo

if [[ ! -f "${PIDS_FILE}" ]]; then
  echo "ERROR: PID file not found: ${PIDS_FILE}"
  echo "Is the system running?"
  exit 1
fi

mapfile -t PIDS < "${PIDS_FILE}"

if (( ${#PIDS[@]} < 3 )); then
  echo "ERROR: Need at least clock + aggregator + one simulator."
  exit 1
fi

simulators_count=$(( ${#PIDS[@]} - 2 ))
if (( SIMULATOR_INDEX < 1 || SIMULATOR_INDEX > simulators_count )); then
  echo "ERROR: Simulator index ${SIMULATOR_INDEX} out of range. Total simulators: ${simulators_count}"
  exit 1
fi

sim_zero_index=$(( 2 + SIMULATOR_INDEX - 1 ))
target_pid="${PIDS[$sim_zero_index]}"

echo "Target simulator PID: ${target_pid}"

if kill "${target_pid}" 2>/dev/null; then
  echo "Stopped simulator (PID=${target_pid})."
else
  echo "WARNING: could not stop PID=${target_pid} (already exited?)."
fi

{
  for (( i=0; i<${#PIDS[@]}; i++ )); do
    if (( i != sim_zero_index )); then
      echo "${PIDS[$i]}"
    fi
  done
} > "${PIDS_FILE}"

echo
echo "Simulator removal completed."
echo "Updated PIDs file: ${PIDS_FILE}"
echo "Clock + Aggregator + remaining simulators stay running."
