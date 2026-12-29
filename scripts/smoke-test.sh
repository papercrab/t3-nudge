#!/usr/bin/env bash
# Check that a build reads a sample T3 database correctly.
# Usage: scripts/smoke-test.sh <executable>   (needs sqlite3 and python3)
set -euo pipefail
app=$1
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

sqlite3 "$work/sample.sqlite" < "$(dirname "$0")/sample-db.sql"
actual=$("$app" check --db "$work/sample.sqlite")
[ "$actual" = "17 pending" ] || { echo "Expected '17 pending', got '$actual'"; exit 1; }

"$app" check --json --db "$work/sample.sqlite" | python3 "$(dirname "$0")/check-messages.py"

if "$app" check --db "$work/missing.sqlite" 2>/dev/null; then
  echo "A missing database should fail"; exit 1
fi
echo "Smoke test passed"
