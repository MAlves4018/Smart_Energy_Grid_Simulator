#!/usr/bin/env bash
set -euo pipefail

SIMULATOR_INDEX="${1:-1}" 

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../../.." && pwd)"

PARAM_SCRIPTS_DIR="${SOLUTION_ROOT}/parameters"
PIDS_FILE="${PARAM_SCRIPTS_DIR}/pids.txt"

echo "=== Failure Scenario: Simulator Crash (bash) ==="
echo "SOLUTION_ROOT     : ${SOLUTION_ROOT}"
echo "PIDS_FILE         : ${PIDS_FILE}"
echo "SIMULATOR_INDEX   : ${SIMULATOR_INDEX}"
echo

if [[ ! -f "${PIDS_FILE}" ]]; then
  echo "ERROR: PID file not found: ${PIDS_FILE}"
  echo "Is the system running via Scripts/parameters/bash-start-all.sh?"
  exit 1
fi

mapfile -t PIDS < "${PIDS_FILE}"

if [[ "${#PIDS[@]}" -lt 3 ]]; then
  echo "ERROR: Need at least clock + aggregator + one simulator."
  exit 1
fi

SIM_ZERO_INDEX=$(( 2 + SIMULATOR_INDEX - 1 ))

if (( SIM_ZERO_INDEX >= ${#PIDS[@]} )); then
  TOTAL_SIM=$(( ${#PIDS[@]} - 2 ))
  echo "ERROR: Simulator index ${SIMULATOR_INDEX} out of range. Total simulators: ${TOTAL_SIM}"
  exit 1
fi

TARGET_PID="${PIDS[$SIM_ZERO_INDEX]}"
echo "Target simulator PID: ${TARGET_PID}"

if kill "${TARGET_PID}" 2>/dev/null; then
  echo "Stopped simulator (PID=${TARGET_PID})."
else
  echo "WARNING: could not stop PID=${TARGET_PID} (already exited?)."
fi

{
  for (( i=0; i<${#PIDS[@]}; i++ )); do
    if (( i != SIM_ZERO_INDEX )); then
      echo "${PIDS[$i]}"
    fi
  done
} > "${PIDS_FILE}"

echo
echo "Simulator crash scenario applied."
echo "Updated PIDs file: ${PIDS_FILE}"
echo "Clock + Aggregator + remaining simulators continuam em execução."
