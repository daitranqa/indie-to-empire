using System;
using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>Hiring board and candidate generation (staff.md rules 22–25).</summary>
    public static class HiringSystem
    {
        /// <summary>Replaces the hiring board. Paid refreshes cost staff.hiring.refreshCost.</summary>
        public static void RefreshCandidates(Simulation sim, bool paid)
        {
            Balance b = sim.B;
            if (paid) sim.Studio.Money -= b.Num("staff.hiring.refreshCost");
            sim.Studio.Candidates.Clear();
            int n = b.Int("staff.hiring.candidatesPerRefresh");
            for (int i = 0; i < n; i++) sim.Studio.Candidates.Add(Generate(sim));
        }

        /// <summary>Rule 23–24: a random candidate.</summary>
        public static Staff Generate(Simulation sim)
        {
            Balance b = sim.B;
            Pcg32 rng = sim.Rng;
            int id = sim.Studio.NextId++;
            var s = new Staff
            {
                Id = id,
                Name = "Dev " + id,
                Role = (Role)rng.NextInt(0, Names.SkillCount),
                Energy = b.Num("staff.energy.max"),
                Loyalty = b.Num("staff.loyalty.start"),
                DreamSinceDay = sim.Clock.Day
            };

            double min = b.Num("staff.hiring.candidateSkillMin"), max = b.Num("staff.hiring.candidateSkillMax");
            for (int k = 0; k < Names.SkillCount; k++) s.Skills[k] = Math.Round(rng.Range(min, max));
            int primary = (int)s.PrimarySkill;
            s.Skills[primary] = Math.Min(b.Num("staff.skillMax"), s.Skills[primary] + b.Num("staff.hiring.primarySkillBonus"));

            List<Trait> traits = sim.Content.Traits;
            if (traits.Count > 0)
            {
                int first = rng.NextInt(0, traits.Count);
                s.TraitIds.Add(traits[first].Id);
                if (traits.Count > 1 && rng.Chance(b.Num("staff.hiring.secondTraitChance")))
                {
                    int second = rng.NextInt(0, traits.Count - 1);
                    if (second >= first) second++;
                    s.TraitIds.Add(traits[second].Id);
                }
            }

            if (sim.Studio.UnlockedGenres.Count > 0 && rng.Chance(b.Num("staff.hiring.dreamChance")))
            {
                var genres = new List<string>(sim.Studio.UnlockedGenres);
                genres.Sort(StringComparer.Ordinal); // HashSet order is not guaranteed; sort for determinism
                s.DreamGenreId = genres[rng.NextInt(0, genres.Count)];
            }

            double salary = b.Num("staff.hiring.salaryBase") + b.Num("staff.hiring.salaryPerAvgSkill") * s.AverageSkill;
            s.Salary = Math.Round(salary / 10.0) * 10.0;
            return s;
        }

        /// <summary>Rule 26: founders join for free at the start of a campaign (up to the office limit).</summary>
        public static List<Staff> AddFounders(Simulation sim, int count)
        {
            var founders = new List<Staff>();
            int limit = sim.B.Int("staff.maxStaffGarage");
            for (int i = 0; i < count && sim.Studio.Staff.Count < limit; i++)
            {
                Staff s = Generate(sim);
                sim.Studio.Staff.Add(s);
                founders.Add(s);
            }
            return founders;
        }

        /// <summary>Rules 24–25: moves a candidate into the studio.</summary>
        public static Staff Hire(Simulation sim, int candidateId)
        {
            Studio st = sim.Studio;
            Staff s = st.Candidates.Find(c => c.Id == candidateId) ?? throw new InvalidOperationException("No candidate with id " + candidateId + ".");
            if (st.Staff.Count >= sim.B.Int("staff.maxStaffGarage")) throw new InvalidOperationException("The office is full.");
            st.Money -= sim.B.Num("staff.hiring.hireFeeMonths") * s.Salary;
            st.Candidates.Remove(s);
            s.DreamSinceDay = sim.Clock.Day;
            st.Staff.Add(s);
            return s;
        }
    }
}
