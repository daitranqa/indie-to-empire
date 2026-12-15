#!/usr/bin/env bash
# Runs the simulation tests and prints only failures and the summary, to keep agent context small.
cd "$(dirname "$0")/../sim/Tests~" || { echo "sim/Tests~ not found (task P0-02 creates it)"; exit 1; }
out=$(dotnet test --nologo 2>&1)
code=$?
echo "$out" | grep -E "error |Error Message|Failed |Expected|But was|Passed!|Failed!|Total tests" | head -n 80
[ $code -eq 0 ] && echo "OK: all sim tests passed" || echo "FAIL: exit code $code"
exit $code
