#!/usr/bin/env bash
set -euo pipefail

SIMULATOR_SETS=("5" "20" "50")
METER_TYPE="${1:-hydro}"
DURATION="${2:-60}"

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "${SCRIPT_DIR}/../../.." && pwd)"

PARAM_SCRIPTS_DIR="${SOLUTION_ROOT}/Scripts/parameters"
LOGS_PARAMETERS_DIR="${SOLUTION_ROOT}/logs/parameters"
LOAD_TESTS_ROOT="${SOLUTION_ROOT}/logs/load-tests"

START_SCRIPT="${PARAM_SCRIPTS_DIR}/bash-start-all.sh"
STOP_SCRIPT="${PARAM_SCRIPTS_DIR}/bash-stop-all.sh"

echo "=== Load Testing (bash) ==="
echo "SOLUTION_ROOT       : ${SOLUTION_ROOT}"
echo "PARAM_SCRIPTS_DIR   : ${PARAM_SCRIPTS_DIR}"
echo "LOGS_PARAMETERS_DIR : ${LOGS_PARAMETERS_DIR}"
echo "LOAD_TESTS_ROOT     : ${LOAD_TESTS_ROOT}"
echo "METER_TYPE          : ${METER_TYPE}"
echo "DURATION (seconds)  : ${DURATION}"
echo

mkdir -p "${LOAD_TESTS_ROOT}"

cd "${SOLUTION_ROOT}"

for n in "${SIMULATOR_SETS[@]}"; do
  echo
  echo "=== Scenario: ${n} simulators (meterType=${METER_TYPE}) ==="

  scenario_dir="${LOAD_TESTS_ROOT}/sim-${n}"
  mkdir -p "${scenario_dir}"

  if compgen -G "${LOGS_PARAMETERS_DIR}/*.log" > /dev/null; then
    echo "Cleaning previous logs in ${LOGS_PARAMETERS_DIR}"
    rm -f "${LOGS_PARAMETERS_DIR}"/*.log
  fi

  echo "-> Starting system with ${n} simulators..."
  "${START_SCRIPT}" "${n}" "${METER_TYPE}"

  start_ts="$(date -Iseconds)"
  echo "   Running for ${DURATION} seconds..."
  sleep "${DURATION}"
  end_ts="$(date -Iseconds)"

  echo "-> Stopping system..."
  "${STOP_SCRIPT}"

  if compgen -G "${LOGS_PARAMETERS_DIR}/*.log" > /dev/null; then
    cp "${LOGS_PARAMETERS_DIR}"/*.log "${scenario_dir}/"
  fi

  cat > "${scenario_dir}/run-info.txt" <<EOF
Scenario: ${n} simulators (meterType=${METER_TYPE})
Start:    ${start_ts}
End:      ${end_ts}
Duration: ${DURATION} seconds
EOF

  echo "   Logs copied to: ${scenario_dir}"
done

echo
echo "=== Load testing finished ==="
echo "Check logs under: ${LOAD_TESTS_ROOT}"
