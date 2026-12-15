#!/usr/bin/env bash
# Prints unique compile errors and exceptions from a Unity log, to keep agent context small.
# Usage: tools/unity-errors.sh <path-to-Editor.log-or-build-log>
log="$1"
[ -f "$log" ] || { echo "Usage: tools/unity-errors.sh <log file>"; exit 1; }
matches=$(grep -E "error CS[0-9]+|Exception:|Build Failed|BuildFailedException" "$log" | sed 's/^[[:space:]]*//' | sort | uniq -c | sort -rn | head -n 40)
if [ -z "$matches" ]; then echo "OK: no errors found in $log"; else echo "$matches"; fi
