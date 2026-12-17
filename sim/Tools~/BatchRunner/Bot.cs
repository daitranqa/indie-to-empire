using System;
using System.Collections.Generic;
using IndieToEmpire.Sim;

namespace IndieToEmpire.BatchRunner
{
    /// <summary>Scripted players. Bots use their own RNG so their choices never disturb the simulation's random stream.</summary>
    public enum Strategy { Steady, SteadyWithAds, Random }

    public sealed class Bot
    {
        private readonly Simulation _sim;
        private readonly Strategy _strategy;
        private readonly Pcg32 _rng;

        public Bot(Simulation sim, Strategy strategy, ulong seed)
        {
            _sim = sim;
            _strategy = strategy;
            _rng = new Pcg32(seed, 99UL);
        }

        private bool IsRandom => _strategy == Strategy.Random;

        /// <summary>Makes every decision the player would make today, before the day ticks.</summary>
        public void Act()
        {
            Studio st = _sim.Studio;
            if (st.PendingEvent != null)
            {
                int n = st.PendingEvent.Event.Choices.Count;
                _sim.ChooseEventOption(IsRandom ? _rng.NextInt(0, n) : 0);
                return;
            }

            foreach (Project p in st.Projects.ToArray())
                if (p.State == ProjectState.AwaitingReleaseDecision)
                    _sim.Release(p.Id, _strategy == Strategy.SteadyWithAds);

            Hire();
            Research();
            if (st.Projects.Count == 0) StartProject();
        }

        private void Hire()
        {
            Studio st = _sim.Studio;
            double monthly = 0;
            foreach (Staff s in st.Staff) monthly += s.Salary;
            int target = st.Money > 60000 ? 4 : st.Money > 25000 ? 3 : 2;
            if (st.Staff.Count >= Math.Min(target, _sim.B.Int("staff.maxStaffGarage"))) return;
            if (st.Candidates.Count == 0) return;

            Staff best = st.Candidates[0];
            foreach (Staff c in st.Candidates) if (c.AverageSkill > best.AverageSkill) best = c;
            if (st.Money - best.Salary < monthly * 3 + _sim.B.Scales["small"].Budget) return; // keep a safety buffer
            _sim.Hire(best.Id);
            if (st.Candidates.Count == 0) _sim.RefreshCandidates();
        }

        private void Research()
        {
            foreach (Genre g in _sim.Content.Genres)
                if (!_sim.Studio.UnlockedGenres.Contains(g.Id) && g.UnlockYear <= _sim.Clock.Year && _sim.Studio.Research >= g.ResearchCost)
                    _sim.Unlock(g.Id);
            foreach (Topic t in _sim.Content.Topics)
                if (!_sim.Studio.UnlockedTopics.Contains(t.Id) && t.UnlockYear <= _sim.Clock.Year && _sim.Studio.Research >= t.ResearchCost)
                    _sim.Unlock(t.Id);
        }

        private void StartProject()
        {
            Studio st = _sim.Studio;
            var team = new List<int>();
            foreach (Staff s in st.Staff) if (s.ProjectId < 0 && !s.IsBurntOut) team.Add(s.Id);
            if (team.Count == 0) return;

            ScaleDef medium = _sim.B.Scales["medium"];
            double monthly = 0;
            foreach (Staff s in st.Staff) monthly += s.Salary;
            string scale = team.Count >= medium.MinTeam && st.Money >= medium.Budget + monthly * 6 ? "medium" : "small";

            PickCombo(out string genre, out string topic);
            _sim.StartProject(genre, topic, scale, team);
        }

        /// <summary>Steady bots replay known great combos (avoiding repeats) and otherwise explore; random bots pick anything.</summary>
        private void PickCombo(out string genre, out string topic)
        {
            var genres = Sorted(_sim.Studio.UnlockedGenres);
            var topics = Sorted(_sim.Studio.UnlockedTopics);
            var great = new List<string[]>();
            var unknown = new List<string[]>();
            var neutral = new List<string[]>();
            foreach (string g in genres)
            {
                foreach (string t in topics)
                {
                    var pair = new[] { g, t };
                    if (RecentlyMade(g, t)) continue;
                    if (!_sim.Studio.KnownCombos.TryGetValue(Studio.ComboKey(g, t), out ComboRating r)) unknown.Add(pair);
                    else if (r == ComboRating.Great) great.Add(pair);
                    else if (r == ComboRating.Neutral) neutral.Add(pair);
                }
            }

            List<string[]> pool;
            if (IsRandom) pool = null;
            else if (great.Count > 0) pool = great;
            else if (unknown.Count > 0) pool = unknown;
            else pool = neutral.Count > 0 ? neutral : null;

            if (pool == null)
            {
                genre = genres[_rng.NextInt(0, genres.Count)];
                topic = topics[_rng.NextInt(0, topics.Count)];
                return;
            }
            string[] pick = pool[_rng.NextInt(0, pool.Count)];
            genre = pick[0];
            topic = pick[1];
        }

        private bool RecentlyMade(string genre, string topic)
        {
            List<ReleasedGame> games = _sim.Studio.Games;
            int window = _sim.B.Int("release.repeatWindow");
            for (int i = games.Count - 1; i >= 0 && i >= games.Count - window; i--)
                if (games[i].GenreId == genre && games[i].TopicId == topic) return true;
            return false;
        }

        private static List<string> Sorted(HashSet<string> set)
        {
            var list = new List<string>(set);
            list.Sort(StringComparer.Ordinal);
            return list;
        }
    }
}
