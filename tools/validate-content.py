#!/usr/bin/env python3
"""Validates content/*.json against content/schemas and checks cross-references.
Prints only problems and a one-line summary. Usage: python3 tools/validate-content.py
Full schema checks need `pip install jsonschema`; without it, only cross-reference checks run."""
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent / "content"
FILES = {"genres": "genres.json", "topics": "topics.json", "traits": "traits.json",
         "events": "events.json", "balance": "balance.json"}
STATS = ("gameplay", "visuals", "story", "audio")
problems = []


def load(name):
    try:
        return json.loads((ROOT / FILES[name]).read_text(encoding="utf-8"))
    except Exception as e:  # noqa: BLE001
        problems.append(f"{FILES[name]}: cannot read ({e})")
        return None


data = {k: load(k) for k in FILES}

try:
    import jsonschema
    if not hasattr(jsonschema, "Draft202012Validator"):
        raise ImportError("jsonschema too old")
    for name, doc in data.items():
        if doc is None:
            continue
        schema = json.loads((ROOT / "schemas" / f"{name}.schema.json").read_text(encoding="utf-8"))
        validator = jsonschema.Draft202012Validator(schema)
        for err in sorted(validator.iter_errors(doc), key=lambda e: list(e.path)):
            path = "/".join(str(p) for p in err.path) or "(root)"
            problems.append(f"{FILES[name]} {path}: {err.message[:160]}")
    schema_note = "schema + cross-refs"
except ImportError:
    schema_note = "cross-refs only (pip install -U jsonschema for full checks)"

genres, topics, traits, events = data["genres"] or [], data["topics"] or [], data["traits"] or [], data["events"] or []


def unique_ids(items, file):
    seen = set()
    for it in items:
        i = it.get("id")
        if i in seen:
            problems.append(f"{file}: duplicate id '{i}'")
        seen.add(i)
    return seen


genre_ids = unique_ids(genres, "genres.json")
unique_ids(topics, "topics.json")
trait_ids = unique_ids(traits, "traits.json")
unique_ids(events, "events.json")

for g in genres:
    total = sum(g.get("profile", {}).get(s, 0) for s in STATS)
    if abs(total - 1.0) > 1e-6:
        problems.append(f"genres.json {g.get('id')}: profile sums to {total:.3f}, must be 1.0")

for t in topics:
    for key in ("goodWith", "badWith"):
        for gid in t.get(key, []):
            if gid not in genre_ids:
                problems.append(f"topics.json {t.get('id')}: {key} has unknown genre '{gid}'")
    overlap = set(t.get("goodWith", [])) & set(t.get("badWith", []))
    if overlap:
        problems.append(f"topics.json {t.get('id')}: genre both good and bad: {sorted(overlap)}")

for e in events:
    eid = e.get("id")
    if e.get("minYear", 0) > e.get("maxYear", 9999):
        problems.append(f"events.json {eid}: minYear > maxYear")
    if e.get("requiresTrait") and e["requiresTrait"] not in trait_ids:
        problems.append(f"events.json {eid}: requiresTrait '{e['requiresTrait']}' is not a trait")
    if e.get("requiresTrait") and e.get("actors", 0) < 1:
        problems.append(f"events.json {eid}: requiresTrait needs actors >= 1")
    text = " ".join([e.get("title", ""), e.get("body", "")] + [c.get("label", "") for c in e.get("choices", [])])
    needed = 2 if "{staff2}" in text else 1 if "{staff}" in text else 0
    if needed > e.get("actors", 0):
        problems.append(f"events.json {eid}: text uses {needed} actor(s) but actors = {e.get('actors')}")
    for c in e.get("choices", []):
        eff_sets = [c.get("effects", {})] + [c.get("gamble", {}).get(k, {}) for k in ("success", "failure")]
        if any("actorsRelationship" in s for s in eff_sets) and e.get("actors", 0) < 2:
            problems.append(f"events.json {eid}: actorsRelationship needs actors = 2")
        if any("actorLoyalty" in s for s in eff_sets) and e.get("actors", 0) < 1:
            problems.append(f"events.json {eid}: actorLoyalty needs actors >= 1")
    for token in re.findall(r"\{(\w+)\}", text):
        if token not in ("staff", "staff2"):
            problems.append(f"events.json {eid}: unknown placeholder {{{token}}}")

bal = data["balance"] or {}
phases = bal.get("project", {}).get("phases", {})
if phases and abs(sum(phases.values()) - 1.0) > 1e-6:
    problems.append(f"balance.json project.phases sums to {sum(phases.values()):.3f}, must be 1.0")

for p in problems[:60]:
    print(p)
counts = f"{len(genres)} genres, {len(topics)} topics, {len(traits)} traits, {len(events)} events"
if problems:
    print(f"FAIL: {len(problems)} problem(s) ({schema_note}); {counts}")
    sys.exit(1)
print(f"OK: content valid ({schema_note}); {counts}")
