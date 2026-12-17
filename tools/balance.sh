#!/usr/bin/env bash
# Plays many campaigns with scripted bots and writes the aggregate table to docs/balance/latest-run.md.
# Usage: tools/balance.sh [runs=200] [years=10]
cd "$(dirname "$0")/.." || exit 1

DOTNET="$(command -v dotnet)"
if [ -z "$DOTNET" ]; then
  DOTNET="$(ls -d /Applications/Unity/Hub/Editor/*/Unity.app/Contents/Resources/Scripting/DotNetSdk/dotnet 2>/dev/null | sort | tail -n 1)"
fi
[ -x "$DOTNET" ] || { echo "FAIL: no dotnet found"; exit 1; }

PROJ="sim/Tools~/BatchRunner"
if ! "$DOTNET" build "$PROJ" -c Release --nologo -v q > "$PROJ/last-build.txt" 2>&1; then
  grep -E "error" "$PROJ/last-build.txt" | head -n 30
  echo "FAIL: build failed (full log: $PROJ/last-build.txt)"
  exit 1
fi

mkdir -p docs/balance
if "$DOTNET" "$PROJ/bin/Release/net8.0/BatchRunner.dll" --runs "${1:-200}" --years "${2:-10}" > docs/balance/latest-run.md 2> "$PROJ/last-error.txt"; then
  cat docs/balance/latest-run.md
  echo "OK: written to docs/balance/latest-run.md"
else
  tail -n 30 "$PROJ/last-error.txt"
  echo "FAIL: batch run crashed (full log: $PROJ/last-error.txt)"
  exit 1
fi
