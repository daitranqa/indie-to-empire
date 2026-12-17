# Backlog

Status: `[ ]` todo · `[~]` in progress · `[x]` done. Owner = the agent (or "you" = the human owner).
The producer keeps this file current. One task = one session.

## Milestone 0 — Pre-production (month 1)

- [ ] **P0-01 · you · Set up the machine** — Unity uninstalled 2026-12-17; redo when client work resumes
  - Install Git, Unity Hub + Unity 6 LTS (with Android Build Support), .NET SDK 8, Claude Code.
  - In Unity Hub create a new project from the "Universal 2D" template, named `game`, inside this repo folder.
  - `git init`, first commit.
  - Done when: Unity opens `game/`, `dotnet --version` works, Claude Code starts in the repo root.

- [x] **P0-02 · sim-programmer · Sim package skeleton** — linked, compiles in Unity, tests pass
  - Create `sim/package.json` (name `com.indietoempire.sim`), `sim/Runtime/IndieToEmpire.Sim.asmdef` (noEngineReferences: true),
    `sim/Tests~/IndieToEmpire.Sim.Tests.csproj` (NUnit, compiles `../Runtime/**/*.cs`), and a seeded RNG + tick clock with tests.
  - Add `"com.indietoempire.sim": "file:../../sim"` to `game/Packages/manifest.json`.
  - Done when: `tools/test-sim.sh` passes and Unity compiles with the package (owner confirms, no errors in Console).

- [x] **P0-03 · game-designer · Core specs** — draft, owner review pending
  - `docs/design/staff.md` (skills, traits, energy, relationships, dreams; prototype scope only).
  - `docs/design/game-project.md` (genre × topic × scale × feature cards, 3 phases, events, bugs, release, reviews, sales).
  - Done when: both follow `_template.md`, every number has a key in `content/balance.json`.

- [x] **P0-04 · game-designer · Content schemas** — plus `content/balance.json`
  - JSON schemas in `content/schemas/` for genres, topics, traits, events, balance.
  - Done when: each schema has one valid example in its description.

- [x] **P0-05 · content-writer · Prototype content** — validated with `tools/validate-content.py`
  - 6 genres, 12 topics, 8 traits, 10 events (1980s era only), validating against P0-04 schemas.

- [ ] **P0-06 · client-programmer · Isometric office scene** — first prototype removed 2026-12-17 (scripts archived outside the repo)
  - Isometric Tilemap 64x32, Pixel Perfect Camera, integer zoom 2x–4x, pan + pinch. Placeholder floor/wall/desk tiles.
  - Done when: runs in the Editor and as an Android APK on the owner's phone, crisp pixels at every zoom.

- [ ] **P0-07 · client-programmer · Ads spike (no account needed)**
  - Integrate one rewarded ad using Google's official test IDs on Android. Grant a dummy reward.
  - Done when: the test ad shows and the reward callback fires on the owner's phone.

- [ ] **P0-08 · you + game-designer · Style guide v1 sign-off**
  - Review `docs/art/style-guide.md`, collect 10–20 reference images into `docs/art/refs/`.

**Gate:** plan and style guide approved by the owner.

## Milestone 1 — Prototype (months 2–3), goal: "is it fun?"

- [x] **PR-01 · sim-programmer** · Staff + game project + release + sales loop, playable headless. — 54/54 tests pass
- [~] **PR-02 · sim-programmer** · Batch runner CLI for the balancer (N seeds, scripted strategies, aggregate output). — `sim/Tools~/BatchRunner` + `tools/balance.sh`; waiting for first run
- [ ] **PR-03 · economy-balancer** · First balance report.
- [ ] **PR-04 · client-programmer** · Office shows staff working; basic panels: hire, new game, release, results.
- [ ] **PR-05 · client-programmer** · End-to-end loop playable on Android APK.
- [ ] **PR-06 · you** · Playtest with 5–10 people; write notes in `docs/playtest/`.

**Gate:** do testers want to keep playing? If not, fix the loop before spending on art.
