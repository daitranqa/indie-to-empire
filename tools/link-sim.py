#!/usr/bin/env python3
"""Adds the local sim package to the Unity project's manifest. Safe to run more than once.
Usage: python3 tools/link-sim.py"""
import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
MANIFEST = ROOT / "game" / "Packages" / "manifest.json"
NAME, VALUE = "com.indietoempire.sim", "file:../../sim"

if not MANIFEST.exists():
    print(f"FAIL: {MANIFEST.relative_to(ROOT)} not found. Create the Unity project in game/ first.")
    sys.exit(1)
data = json.loads(MANIFEST.read_text(encoding="utf-8"))
deps = data.setdefault("dependencies", {})
if deps.get(NAME) == VALUE:
    print(f"OK: {NAME} already linked")
    sys.exit(0)
deps[NAME] = VALUE
data["dependencies"] = dict(sorted(deps.items()))
MANIFEST.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
print(f"OK: linked {NAME} -> {VALUE}. Unity will import it when it regains focus.")
