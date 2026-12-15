# Game project

**Pillar served:** 1 People (team choice) · 2 Alive games (release and sales; post-launch comes in its own spec)
**Status:** draft
**Scope:** prototype

## Purpose
The core loop: pick a genre and a topic, choose a scale and a team, steer focus through three phases, handle events,
decide when to ship, then watch reviews and sales. Discovering great genre × topic combos is a key joy.

## Rules

### Creating a project
1. Choose an unlocked genre (`content/genres.json`), an unlocked topic (`content/topics.json`), and a scale from `project.scales`.
2. A scale needs at least `minTeam` staff and costs `budget` money up front. The prototype offers `small` and `medium`.
3. Assign available staff (not burnt out, not on another project). Team size ≤ office limit.
4. Duration = `project.scales[scale].durationDays`. Phases split it by `project.phases` shares: prototype, production, polish (rounded; polish takes the remainder).

### Development (one tick = one day)
5. At the start of each phase the player sets focus shares for gameplay, visuals, story, audio in steps of `project.focusStep` percent; they must sum to 100.
   Default focus = the genre's `profile`.
6. Each day every assigned staff member produces points, bugs or fixes and research as in staff.md rules 7–10.
7. Crunch is a toggle the player can switch any day (effects in staff.md).
8. Events: each day, with chance `events.chancePerDay`, trigger one eligible event (see Events), at most `events.maxPerProject` per project.
9. The project tracks the day-weighted average focus actually used, per stat (`avgFocus_s`).
10. When the last polish day ends the player chooses: **Release** now, or **Extend polish** by `project.extendPolishDays` days (salaries keep running).

### Events
11. Eligible = the event's `phases` contains the current phase, current year within [`minYear`, `maxYear`], and the team has enough actors
    (`actors` = 0, 1 or 2 staff; if `requiresTrait` is set, the first actor must have that trait).
12. Pick among eligible events by `weight` (seeded). An event does not repeat within the same project.
13. The player picks a choice. Effects apply immediately: points (`gameplay`, `visuals`, `story`, `audio`), `bugs`, `money`, `fans`, `research`,
    `teamEnergy` (all assigned staff), `delayDays` (adds days to the current phase), `actorsRelationship` (between actor 1 and 2), `actorLoyalty` (actor 1).
14. A `gamble` choice succeeds with its `chance` (seeded) and applies `success` or `failure` effects.

### Release: quality
15. `weightedPoints = 4 × Σ_s genre.profile[s] × points_s`
16. `difficulty = 1 + (year − time.startYear) × release.difficultyPerYear`
17. `q = weightedPoints / (scale.expectedPoints × difficulty)`
18. Combo multiplier: topic lists the genre in `goodWith` → `release.combo.great`; in `badWith` → `release.combo.bad`; else `release.combo.neutral`.
    After release the combo rating becomes known to the player.
19. Focus match: `match = 1 − 0.5 × Σ_s |avgFocus_s − genre.profile[s]|` (0..1); `focusMult = release.focusMatch.min + (release.focusMatch.max − release.focusMatch.min) × match`.
20. Bugs: `bugMult = 1 − release.bugPenaltyMax × min(1, bugs / scale.bugTolerance)`.
21. Repetition: same genre and same topic as one of the last `release.repeatWindow` released games → `release.repeatPenalty`, else 1.
22. `Q = clamp(q × combo × focusMult × bugMult × repeat, 0, release.qualityCap)`.

### Release: reviews
23. One critic per entry in `release.critics.tastes` (a stat each). `share_c` = that stat's share of the project's total points.
24. `score_c = clamp(round(release.reviewScale × Q × (1 + release.critics.tasteWeight × (share_c − 0.25)) + noise), 1, 10)`,
    noise uniform in ±`release.critics.noise × release.reviewScale` (seeded). `avgReview` = mean of scores.

### Sales
25. Week 1 units = `fans × sales.fanBuyRate + sales.marketBaseUnits × scale.marketMult × genre.marketMult × (avgReview / 10) ^ sales.reviewExponent`.
26. Each next week: units × `sales.weeklyDecay`. The game leaves the market after `sales.weeksOnMarketMax` weeks or when weekly units < `sales.minWeeklyUnits`.
27. Revenue per week = units × `scale.price`. Money += revenue at each week's end (every 7 days).
28. Fans gained per week = units × `sales.fanGainPerUnit` if avgReview ≥ `sales.fanGainReviewThreshold`, else 0; × `launchFansMult` of team traits in week 1.
29. Released games stay listed in the studio history with genre, topic, scale, scores, units, revenue.

### Money and failure
30. Starting money `economy.startingMoney`. Money may go negative.
31. Game over when money < 0 at `economy.bankruptcyConsecutivePayrolls` payrolls in a row.

## Data
- `content/genres.json`: `profile` (focus shares, sum 1), `marketMult`, `researchCost`, `unlockYear`.
- `content/topics.json`: `goodWith`, `badWith` (genre ids), `researchCost`, `unlockYear`.
- `content/events.json`, `content/balance.json` → `project.*`, `release.*`, `sales.*`, `events.*`, `economy.*`, `time.*`.

## Player-facing UI
- New game wizard: genre → topic → scale → team → start. Known combo ratings shown as stars on topic chips.
- During development: progress bar with phases, 4 stat counters rising, bug counter, focus sliders at phase start, crunch toggle.
- Release screen: 4 critic cards revealing scores one by one, then a sales chart that updates weekly.

## Edge cases
- No unlocked genre/topic combination left un-tried: repetition penalty still allows releasing.
- Delay effects during polish extend polish. Negative points from events clamp each stat at 0.
- A project whose whole team burnt out pauses; the player can assign new staff.
- Offline catch-up: development continues; events wait for the player (the day pauses at the event).

## Rewarded ad hooks
- "Launch day": double week-1 revenue, once per game (`ads.launchBoostMult`). Never needed to progress.
- "Better option": during an event, one extra choice; once per game (defined in a later spec).

## Cut list (not in the prototype)
- Feature cards, platforms/consoles, marketing campaigns, hype, trends, rival studios, post-launch (patches, DLC), large/AAA scales, research tree UI.

## Open questions
- Should the player see `q` hints during development (e.g. "looks promising")? Proposed: a vague mood icon.
