#!/usr/bin/env bash
set -euo pipefail

LOGS_SUBDIR="${1:-parameters}"

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../../.." && pwd)"

PARAM_SCRIPTS_DIR="${SOLUTION_ROOT}/parameters"
PIDS_FILE="${PARAM_SCRIPTS_DIR}/pids.txt"
LOGS_ROOT="${SOLUTION_ROOT}/logs"
LOGS_DIR="${LOGS_ROOT}/${LOGS_SUBDIR}"

echo "=== Failure Scenario: Clock Service Restart (bash) ==="
echo "SOLUTION_ROOT : ${SOLUTION_ROOT}"
echo "PIDS_FILE     : ${PIDS_FILE}"
echo "LOGS_DIR      : ${LOGS_DIR}"
echo

if [[ ! -f "${PIDS_FILE}" ]]; then
  echo "ERROR: PID file not found: ${PIDS_FILE}"
  echo "Is the system running via Scripts/parameters/bash-start-all.sh?"
  exit 1
fi

mapfile -t PIDS < "${PIDS_FILE}"

if [[ "${#PIDS[@]}" -lt 1 ]]; then
  echo "ERROR: PID file does not contain enough entries."
  exit 1
fi

OLD_CLOCK_PID="${PIDS[0]}"
echo "Current ClockService PID: ${OLD_CLOCK_PID}"

if kill "${OLD_CLOCK_PID}" 2>/dev/null; then
  echo "Stopped ClockService (PID=${OLD_CLOCK_PID})."
else
  echo "WARNING: could not stop PID=${OLD_CLOCK_PID} (already exited?)."
fi

mkdir -p "${LOGS_DIR}"
CLOCK_LOG="${LOGS_DIR}/clock.log"

cd "${SOLUTION_ROOT}"

echo "Starting new ClockService instance..."
dotnet run --project "${SOLUTION_ROOT}/ClockService/ClockService.csproj" --no-build \
  > "${CLOCK_LOG}" 2>&1 &
NEW_CLOCK_PID=$!

echo "New ClockService PID: ${NEW_CLOCK_PID}"

{
  echo "${NEW_CLOCK_PID}"
  for (( i=1; i<${#PIDS[@]}; i++ )); do
    echo "${PIDS[$i]}"
  done
} > "${PIDS_FILE}"

echo
echo "ClockService restart completed."
echo "Updated PIDs file: ${PIDS_FILE}"
