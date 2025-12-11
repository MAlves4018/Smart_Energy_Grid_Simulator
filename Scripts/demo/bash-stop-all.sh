#!/usr/bin/env bash
set -euo pipefail

echo "=== Stopping demo grid (bash) ==="

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PIDS_FILE="$SCRIPT_DIR/demo-pids.txt"

if [[ ! -f "$PIDS_FILE" ]]; then
  echo "PID file not found: $PIDS_FILE"
  exit 0
fi

while read -r pid; do
  if [[ -n "$pid" ]]; then
    echo "Stopping PID=$pid..."
    kill "$pid" 2>/dev/null || echo "PID $pid already exited."
  fi
done < "$PIDS_FILE"

rm -f "$PIDS_FILE"

echo "Demo grid stopped."
