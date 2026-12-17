# Staff

**Pillar served:** 1 People
**Status:** draft
**Scope:** prototype

## Purpose
Staff are the heart of the game. Each one has skills, one or two traits, energy, relationships and sometimes a dream.
The player wins by building a team whose quirks fit together, not just by hiring the highest numbers.

## Rules

### Data per staff member
1. `id`, `name`, `role` (one of `programmer`, `artist`, `sound`, `designer`, `writer`), `level`, `xp`.
2. Skills `code`, `art`, `sound`, `design`, `writing`, each a float in [`staff.skillMin`, `staff.skillMax`].
3. `salary` per month (money), `energy` in [0, `staff.energy.max`], `loyalty` in [`staff.loyalty.min`, `staff.loyalty.max`], start `staff.loyalty.start`.
4. `traits`: 1 or 2 trait ids from `content/traits.json`.
5. `dream`: optional genre id. `dreamSince`: day the dream started.
6. `burnoutUntil`: day number, or none.

### Points produced per day (while assigned to a project in development)
7. For each output stat `s` in {gameplay, visuals, story, audio}:
   `base_s = Σ_skill skill × staff.skillToStat[s][skill]`
   `points_s = base_s × focus_s × staff.pointsPerSkillPerDay × energyFactor × relationshipFactor × traitPoints × crunchFactor × dreamFactor × variance`
   - `focus_s`: the project's current focus share for stat `s` (shares sum to 1, see game-project.md).
   - `energyFactor = staff.energy.lowEnergyFactorMin + (1 − staff.energy.lowEnergyFactorMin) × energy / staff.energy.max`.
   - `relationshipFactor = 1 + staff.relationship.effect × (average relationship with teammates on the project) / staff.relationship.max`. Solo staff: 1.
   - `traitPoints`: product of trait `pointsMult`; `soloPointsMult` if team size ≤ `staff.soloTeamMax`; `largeTeamPointsMult` if team size ≥ `staff.largeTeamMin`; `crunchPointsMult` while crunching.
   - `crunchFactor = project.crunch.pointsMult` while crunch is on, else 1.
   - `dreamFactor = staff.dream.dreamProjectPointsMult` if the project's genre equals the staff's dream, else 1.
   - `variance`: uniform in [1 − v, 1 + v], `v = staff.dailyVariance × product of trait varianceMult`, drawn from the seeded RNG.
8. Bugs per day (prototype and production phases only):
   `bugs = staff.bugsPerDayBase × (1 − code × staff.bugsCodeReduction) × traitBugs × (project.crunch.bugsMult if crunching)`.
9. Bug fixing per day (polish phase only): `fix = staff.bugFixPerDayBase + code × staff.bugFixPerCode`. Bugs never go below 0.
10. Research points per day: `project.researchPointsPerDayPerStaff` per assigned staff.

### Energy and burnout
11. Assigned staff lose `staff.energy.drainPerDay × traitEnergyDrain` per day; while crunching multiply by `staff.energy.crunchDrainMult × traitCrunchEnergy`.
12. Unassigned staff regain `staff.energy.restPerDay × traitRest` per day, up to max.
13. At energy 0 the staff burns out: removed from the project, unavailable for `staff.energy.burnoutDays`, then returns with energy = max / 2. Loyalty −= `staff.energy.burnoutLoyaltyLoss`.

### Experience
14. Assigned staff gain `staff.xpPerDay` xp per day (× `teamXpMult` of each *other* teammate with a mentor-type trait).
15. Every `staff.xpPerLevel` xp: level +1, gain `staff.levelUpSkillPoints` skill points. Share `staff.roleSkillBias` goes to the role's primary skill
    (programmer→code, artist→art, sound→sound, designer→design, writer→writing); the rest goes to one other random skill. Capped at skillMax.

### Relationships
16. Every pair of staff assigned to the same project gains `staff.relationship.gainPerDayTogether × relationshipGainMult` (product of both staff's trait values) per day.
17. Each day, each such pair has `staff.relationship.clashChancePerDay` to clash: relationship += `staff.relationship.clashAmount`.
18. Relationships clamp to [`staff.relationship.min`, `staff.relationship.max`] and start at 0.

### Dreams
19. When a project with the dream genre is released while the staff worked on it: dream fulfilled, loyalty += `staff.dream.satisfiedLoyalty`, dream cleared.
20. If a dream is older than `staff.dream.patienceDays`, each day the staff quits with chance `staff.dream.quitChancePerDayAfterPatience × (1 − loyalty / 100)`.
    In the prototype quitting only removes the staff; founding a rival studio comes in 1.0.

### Salary and hiring
21. Payroll every `economy.payrollIntervalDays`: money −= Σ salaries.
22. The hiring board shows `staff.hiring.candidatesPerRefresh` candidates. Refreshing costs `staff.hiring.refreshCost`.
23. Candidate generation (seeded): random role; every skill uniform in [`staff.hiring.candidateSkillMin`, `staff.hiring.candidateSkillMax`];
    primary skill + `staff.hiring.primarySkillBonus` (capped); 1 trait, or 2 with chance `staff.hiring.secondTraitChance`;
    dream = random unlocked genre with chance `staff.hiring.dreamChance`.
24. `salary = staff.hiring.salaryBase + staff.hiring.salaryPerAvgSkill × average skill`, rounded to 10. Hiring costs `staff.hiring.hireFeeMonths × salary`.
25. Team size is limited by the office: garage = `staff.maxStaffGarage`.
26. A new campaign starts with `staff.hiring.foundersAtStart` founders, generated like candidates but hired without a fee.

## Data
- Reads `content/traits.json`, `content/genres.json` (dreams), `content/balance.json` → `staff.*`, `economy.payrollIntervalDays`.
- Names come from a name list added later; the prototype may use generated placeholder names.

## Player-facing UI
- Staff card: portrait, name, role, traits as icons with tooltips, 5 skill bars, energy bar, dream bubble.
- Tapping a staff member in the office opens the card. Relationship shown as a heart or lightning icon between two cards.

## Edge cases
- Skill or energy over the limit: clamp. Division by zero: a team of 1 has relationshipFactor 1.
- Burnout mid-project: the project continues with the remaining team; a project with no team pauses (no points, no bugs, days still pass).
- Save/load: all fields above, plus the RNG state. Offline catch-up runs the same daily rules.

## Rewarded ad hooks
- "Exhausted staff": restore one staff member's energy to max, cooldown `ads.energyRestoreCooldownDays`. Never needed to progress.

## Cut list (not in the prototype)
- Rival studios founded by ex-staff, training, promotions, vacations, legendary hires, staff portraits with expressions.

## Open questions
- Should the player see exact relationship numbers or only icons?
