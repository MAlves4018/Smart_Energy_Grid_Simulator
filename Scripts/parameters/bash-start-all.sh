#!/usr/bin/env bash
set -euo pipefail

SIMULATORS=${1:-10}
METER_TYPE=${2:-hydro}

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"

LOGS_DIR="${SOLUTION_ROOT}/logs/parameters"
PIDS_FILE="${SCRIPT_DIR}/pids.txt"

echo "=== Starting distributed simulation (bash, parameters) ==="
echo "Solution root : ${SOLUTION_ROOT}"
echo "Logs dir      : ${LOGS_DIR}"
echo "Simulators    : ${SIMULATORS} (type=${METER_TYPE})"
echo

mkdir -p "${LOGS_DIR}"
if compgen -G "${LOGS_DIR}/*.log" > /dev/null; then
  echo "Cleaning previous log files in ${LOGS_DIR}"
  rm -f "${LOGS_DIR}"/*.log
fi

rm -f "${PIDS_FILE}"

echo "Building solution once (dotnet build)..."
dotnet build "${SOLUTION_ROOT}/Energy Meter Simulation.sln"
echo

echo "Starting ClockService..."
dotnet run --project "${SOLUTION_ROOT}/ClockService/ClockService.csproj" --no-build \
  > "${LOGS_DIR}/clock.log" 2>&1 &
echo $! >> "${PIDS_FILE}"

echo "Starting Aggregator..."
dotnet run --project "${SOLUTION_ROOT}/Aggregator/Aggregator.csproj" --no-build \
  > "${LOGS_DIR}/aggregator.log" 2>&1 &
echo $! >> "${PIDS_FILE}"

echo "Starting SimulatorHost instances..."
for i in $(seq 1 "${SIMULATORS}"); do
  id=$(printf "%03d" "${i}")
  meterId="${METER_TYPE}-${id}"
  meterName="${METER_TYPE} #${id}"
  logFile="${LOGS_DIR}/sim-${meterId}.log"

  dotnet run --project "${SOLUTION_ROOT}/SimulatorHost/SimulatorHost.csproj" --no-build \
    -- --meter "${METER_TYPE}" --id "${meterId}" --name "${meterName}" \
    > "${logFile}" 2>&1 &

  echo $! >> "${PIDS_FILE}"
done

echo
echo "All processes started. PIDs stored in ${PIDS_FILE}"
echo "Logs in ${LOGS_DIR}"
