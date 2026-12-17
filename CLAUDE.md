# Indie to Empire — project guide for Claude Code

A mobile tycoon game: the player grows a game studio from a garage (1980s) into a global hit-maker (2030s).
iOS + Android, phone + tablet, landscape. Free with opt-in rewarded ads only. Solo owner + AI agents.
The full plan (Vietnamese) is in `docs/plan.md`. Read only the section a task needs.

## Three design pillars (every feature must serve one, otherwise cut it)
1. **People make games** — staff have traits, relationships, energy, dreams; they can quit and found rivals.
2. **Games are alive** — after launch: patches, DLC, streamers, review bombing, live-service seasons.
3. **Cozy chaos studio** — isometric pixel-art office the player decorates and watches.

## Repo layout
```
CLAUDE.md            this file (keep under 200 lines)
docs/plan.md         master plan, exported from the owner's Claude Doc (owner edits there, re-exports here)
docs/backlog.md      task list; the single source of "what's next"
docs/design/         one spec per system (template: _template.md)
docs/art/            art style guide and briefs for freelancers
docs/balance/        economy reports from the balancer
content/             game data as JSON (genres, topics, traits, events, consoles, balance numbers)
content/schemas/     JSON schemas for every content file
sim/                 pure C# simulation core, a Unity local package (no UnityEngine references)
sim/Runtime/         simulation code + IndieToEmpire.Sim.asmdef (noEngineReferences: true)
sim/Tests~/          .NET test project (NUnit); Unity ignores folders ending in ~
game/                (removed 2026-12-17) future Unity 6 project; references sim via "file:../../sim"
tools/               scripts with short, agent-friendly output
```

## Architecture rules
- All game logic lives in `sim/Runtime`. It must compile without Unity. Deterministic: inject a seeded RNG and a clock.
- Unity (`game/`) only renders state and forwards input. No game rules in MonoBehaviours.
- Content is data. Adding a genre, trait or event must not need code changes. Validate against `content/schemas`.
- Pixel art: isometric tiles 64x32 px, characters ~40 px tall, Pixel Perfect Camera, integer zoom only (2x/3x/4x).
- UI: flat, rounded, rendered at native resolution on top of the pixel scene. Touch targets ≥ 44 pt.
- Ads: rewarded only, never interstitials or banners. Game must be fully finishable without watching an ad.
- No real trademarks: consoles, studios, critics, events are fictional and must not resemble real brands.

## Commands
- Sim tests: `tools/test-sim.sh` (prints only failures and the summary). Never run raw `dotnet test` with full output.
- Unity log errors: `tools/unity-errors.sh <path-to-log>` (prints unique errors only).
- Link the sim package into a Unity project in `game/` (when the client is rebuilt): `python3 tools/link-sim.py`.
- Unity compile errors: `tools/unity-errors.sh game/Logs/Editor.log`.
- Balance batch run: `tools/balance.sh [runs] [years]` → `docs/balance/latest-run.md` (bots play many campaigns).
- Content check: `python3 tools/validate-content.py` after every change in `content/` (schemas + cross-references).
- Windows: run scripts from Git Bash.


## How we work
- One task per session. Start by reading the task in `docs/backlog.md`, then only the files it names.
- Each task has acceptance criteria. Done = criteria met + tests pass + `qa-reviewer` approved.
- The agent that writes code never reviews it. `qa-reviewer` reviews; it reports, it does not fix.
- Keep files small (< 300 lines) and focused, so later sessions read less.
- Do not add packages, change `game/ProjectSettings`, or touch store/ads account settings unless the task says so.
- Ask the owner before anything that costs money, publishes, or deletes files.
- Code, comments, specs and player-facing text: English. Messages and summaries to the owner: Vietnamese, short.

## Token budget (owner is on the Claude Pro plan)
- Default model is Sonnet. Use Opus only via `game-designer` for big design decisions.
- Do not explore the whole repo. Use Grep/Glob with precise patterns; read the specific file.
- Never paste long logs into context; use the tools/ scripts.
- When a task is done, summarise in ≤ 5 lines and stop. The owner will `/clear` before the next task.

## Agents (.claude/agents/)
producer · game-designer · sim-programmer · client-programmer · content-writer · economy-balancer · qa-reviewer · release
