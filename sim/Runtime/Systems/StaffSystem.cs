using System;
using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>Daily staff rules: points, bugs, energy, xp, relationships, dreams. See docs/design/staff.md.</summary>
    public static class StaffSystem
    {
        /// <summary>Product of a trait effect over all of a staff member's traits (1.0 when none has it).</summary>
        public static double TraitMult(Simulation sim, Staff s, string key)
        {
            double m = 1.0;
            foreach (string id in s.TraitIds) m *= sim.Content.Trait(id).Mult(key);
            return m;
        }

        /// <summary>Rule 7: points of one stat a staff member makes today, before variance.</summary>
        public static double PointsBeforeVariance(Simulation sim, Staff s, Project p, Stat stat, IList<Staff> team)
        {
            Balance b = sim.B;
            double basePoints = 0;
            for (int k = 0; k < Names.SkillCount; k++) basePoints += s.Skills[k] * b.SkillToStat[(int)stat, k];

            double minF = b.Num("staff.energy.lowEnergyFactorMin");
            double energyFactor = minF + (1 - minF) * s.Energy / b.Num("staff.energy.max");

            double relationshipFactor = 1.0;
            if (team.Count > 1)
            {
                double sum = 0;
                foreach (Staff other in team) if (other != s) sum += s.RelationshipWith(other.Id);
                double avg = sum / (team.Count - 1);
                relationshipFactor = 1 + b.Num("staff.relationship.effect") * avg / b.Num("staff.relationship.max");
            }

            double traitPoints = TraitMult(sim, s, "pointsMult");
            if (team.Count <= b.Int("staff.soloTeamMax")) traitPoints *= TraitMult(sim, s, "soloPointsMult");
            if (team.Count >= b.Int("staff.largeTeamMin")) traitPoints *= TraitMult(sim, s, "largeTeamPointsMult");
            if (p.Crunch) traitPoints *= TraitMult(sim, s, "crunchPointsMult");

            double crunchFactor = p.Crunch ? b.Num("project.crunch.pointsMult") : 1.0;
            double dreamFactor = s.DreamGenreId != null && s.DreamGenreId == p.GenreId ? b.Num("staff.dream.dreamProjectPointsMult") : 1.0;

            return basePoints * p.Focus[(int)stat] * b.Num("staff.pointsPerSkillPerDay")
                   * energyFactor * relationshipFactor * traitPoints * crunchFactor * dreamFactor;
        }

        /// <summary>Rules 7–15 for one working day of a project team. Burnt-out staff leave the project.</summary>
        public static void WorkDay(Simulation sim, Project p, List<Staff> team)
        {
            Balance b = sim.B;
            int day = sim.Clock.Day;
            var burnt = new List<Staff>();

            foreach (Staff s in team)
            {
                // Points with one variance roll per staff per day.
                double v = b.Num("staff.dailyVariance") * TraitMult(sim, s, "varianceMult");
                double variance = Math.Max(0.0, sim.Rng.Range(1 - v, 1 + v));
                for (int stat = 0; stat < Names.StatCount; stat++)
                    p.Points[stat] += PointsBeforeVariance(sim, s, p, (Stat)stat, team) * variance;

                // Bugs or fixes.
                if (p.Phase != Phase.Polish)
                {
                    double bugs = b.Num("staff.bugsPerDayBase")
                                  * Math.Max(0.0, 1 - s.Get(Skill.Code) * b.Num("staff.bugsCodeReduction"))
                                  * TraitMult(sim, s, "bugsMult");
                    if (p.Crunch) bugs *= b.Num("project.crunch.bugsMult");
                    p.Bugs += bugs;
                }
                else
                {
                    double fix = b.Num("staff.bugFixPerDayBase") + s.Get(Skill.Code) * b.Num("staff.bugFixPerCode");
                    p.Bugs = Math.Max(0.0, p.Bugs - fix);
                }

                sim.Studio.Research += b.Num("project.researchPointsPerDayPerStaff");

                // Energy.
                double drain = b.Num("staff.energy.drainPerDay") * TraitMult(sim, s, "energyDrainMult");
                if (p.Crunch) drain *= b.Num("staff.energy.crunchDrainMult") * TraitMult(sim, s, "crunchEnergyMult");
                s.Energy -= drain;
                if (s.Energy <= 0) burnt.Add(s);

                // Experience, boosted by teammates with teamXpMult.
                double xp = b.Num("staff.xpPerDay");
                foreach (Staff other in team) if (other != s) xp *= TraitMult(sim, other, "teamXpMult");
                GainXp(sim, s, xp);
            }

            UpdateRelationships(sim, team);

            foreach (Staff s in burnt) BurnOut(sim, s, p, day);
        }

        /// <summary>Adds xp and applies level-ups (rule 15).</summary>
        public static void GainXp(Simulation sim, Staff s, double xp)
        {
            Balance b = sim.B;
            s.Xp += xp;
            double perLevel = b.Num("staff.xpPerLevel");
            while (s.Xp >= perLevel)
            {
                s.Xp -= perLevel;
                s.Level++;
                double points = b.Num("staff.levelUpSkillPoints");
                double primary = points * b.Num("staff.roleSkillBias");
                AddSkill(sim, s, (int)s.PrimarySkill, primary);
                int other = sim.Rng.NextInt(0, Names.SkillCount - 1);
                if (other >= (int)s.PrimarySkill) other++; // skip the primary skill
                AddSkill(sim, s, other, points - primary);
            }
        }

        private static void AddSkill(Simulation sim, Staff s, int skill, double amount)
        {
            s.Skills[skill] = Math.Min(sim.B.Num("staff.skillMax"), s.Skills[skill] + amount);
        }

        /// <summary>Rules 16–18 for every pair in the team.</summary>
        public static void UpdateRelationships(Simulation sim, List<Staff> team)
        {
            Balance b = sim.B;
            for (int i = 0; i < team.Count; i++)
            {
                for (int j = i + 1; j < team.Count; j++)
                {
                    Staff a = team[i], c = team[j];
                    double change = b.Num("staff.relationship.gainPerDayTogether")
                                    * TraitMult(sim, a, "relationshipGainMult") * TraitMult(sim, c, "relationshipGainMult");
                    if (sim.Rng.Chance(b.Num("staff.relationship.clashChancePerDay")))
                        change += b.Num("staff.relationship.clashAmount");
                    AddRelationship(sim, a, c, change);
                }
            }
        }

        /// <summary>Changes the relationship between two staff in both directions, clamped.</summary>
        public static void AddRelationship(Simulation sim, Staff a, Staff c, double change)
        {
            double min = sim.B.Num("staff.relationship.min"), max = sim.B.Num("staff.relationship.max");
            double value = Math.Max(min, Math.Min(max, a.RelationshipWith(c.Id) + change));
            a.Relationships[c.Id] = value;
            c.Relationships[a.Id] = value;
        }

        /// <summary>Rule 13: burnout removes the staff from the project for a while.</summary>
        public static void BurnOut(Simulation sim, Staff s, Project p, int day)
        {
            Balance b = sim.B;
            s.Energy = 0;
            s.BurnoutUntilDay = day + b.Int("staff.energy.burnoutDays");
            s.Loyalty = Math.Max(b.Num("staff.loyalty.min"), s.Loyalty - b.Num("staff.energy.burnoutLoyaltyLoss"));
            p.TeamIds.Remove(s.Id);
            s.ProjectId = -1;
        }

        /// <summary>Burnt-out staff whose time is up come back with half energy.</summary>
        public static void EndBurnouts(Simulation sim)
        {
            foreach (Staff s in sim.Studio.Staff)
            {
                if (s.IsBurntOut && sim.Clock.Day >= s.BurnoutUntilDay)
                {
                    s.BurnoutUntilDay = -1;
                    s.Energy = sim.B.Num("staff.energy.max") / 2;
                }
            }
        }

        /// <summary>Rule 12: free staff rest.</summary>
        public static void RestDay(Simulation sim)
        {
            double max = sim.B.Num("staff.energy.max");
            foreach (Staff s in sim.Studio.Staff)
            {
                if (s.ProjectId >= 0 || s.IsBurntOut) continue;
                s.Energy = Math.Min(max, s.Energy + sim.B.Num("staff.energy.restPerDay") * TraitMult(sim, s, "restMult"));
            }
        }

        /// <summary>Rule 20: staff with an old unfulfilled dream may quit.</summary>
        public static void CheckDreams(Simulation sim)
        {
            Balance b = sim.B;
            foreach (Staff s in sim.Studio.Staff.ToArray())
            {
                if (s.DreamGenreId == null) continue;
                if (sim.Clock.Day - s.DreamSinceDay <= b.Int("staff.dream.patienceDays")) continue;
                double chance = b.Num("staff.dream.quitChancePerDayAfterPatience") * (1 - s.Loyalty / b.Num("staff.loyalty.max"));
                if (sim.Rng.Chance(chance)) Quit(sim, s);
            }
        }

        /// <summary>Removes a staff member from the studio and any project.</summary>
        public static void Quit(Simulation sim, Staff s)
        {
            Project p = sim.Studio.FindProject(s.ProjectId);
            if (p != null) p.TeamIds.Remove(s.Id);
            sim.Studio.Staff.Remove(s);
            foreach (Staff other in sim.Studio.Staff) other.Relationships.Remove(s.Id);
        }

        /// <summary>Rule 19: dreams of the team come true when a game of the dream genre ships.</summary>
        public static void FulfilDreams(Simulation sim, IEnumerable<Staff> team, string genreId)
        {
            Balance b = sim.B;
            foreach (Staff s in team)
            {
                if (s.DreamGenreId != genreId) continue;
                s.DreamGenreId = null;
                s.Loyalty = Math.Min(b.Num("staff.loyalty.max"), s.Loyalty + b.Num("staff.dream.satisfiedLoyalty"));
            }
        }
    }
}
