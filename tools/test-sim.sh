#!/usr/bin/env bash
# Runs the simulation tests and prints only failures and the summary, to keep agent context small.
# Uses `dotnet` from PATH, or falls back to the .NET SDK bundled inside the newest Unity editor on macOS.
# The full output is saved to sim/Tests~/last-run.txt (git-ignored) for agents to read.
cd "$(dirname "$0")/../sim/Tests~" || { echo "sim/Tests~ not found"; exit 1; }

DOTNET="$(command -v dotnet)"
if [ -z "$DOTNET" ]; then
  DOTNET="$(ls -d /Applications/Unity/Hub/Editor/*/Unity.app/Contents/Resources/Scripting/DotNetSdk/dotnet 2>/dev/null | sort | tail -n 1)"
fi
if [ -z "$DOTNET" ] || [ ! -x "$DOTNET" ]; then
  echo "FAIL: no dotnet found. Install the .NET 8 SDK: brew install --cask dotnet-sdk"
  exit 1
fi

"$DOTNET" test --nologo > last-run.txt 2>&1
code=$?
grep -E "error |Error Message|Failed |Expected|But was|Passed!|Failed!|Total tests" last-run.txt | head -n 80
[ $code -eq 0 ] && echo "OK: all sim tests passed" || echo "FAIL: exit code $code (full log: sim/Tests~/last-run.txt)"
exit $code
