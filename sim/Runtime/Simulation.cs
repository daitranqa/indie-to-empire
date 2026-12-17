using System;
using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>
    /// Entry point of the simulation. Holds content, studio state, clock and RNG, advances one day per <see cref="Tick"/>,
    /// and exposes the player's commands. Deterministic for a given seed and command sequence.
    /// </summary>
    public sealed class Simulation
    {
        public ContentDb Content { get; }
        public Studio Studio { get; }
        public GameClock Clock { get; }
        public Pcg32 Rng { get; }

        /// <summary>Shortcut to the balance numbers.</summary>
        public Balance B => Content.Balance;

        /// <summary>Starts a new campaign.</summary>
        public Simulation(ContentDb content, ulong seed)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
            Rng = new Pcg32(seed);
            Clock = new GameClock(B.Int("time.startYear"), B.Int("time.daysPerMonth"), B.Int("time.monthsPerYear"), B.Int("time.daysPerWeek"));
            Studio = new Studio { Money = B.Num("economy.startingMoney") };
            foreach (Genre g in content.Genres)
                if (g.ResearchCost == 0 && g.UnlockYear <= Clock.Year) Studio.UnlockedGenres.Add(g.Id);
            foreach (Topic t in content.Topics)
                if (t.ResearchCost == 0 && t.UnlockYear <= Clock.Year) Studio.UnlockedTopics.Add(t.Id);
            HiringSystem.RefreshCandidates(this, false);
        }

        /// <summary>True when the simulation cannot advance: an event waits for a choice, or the game is over.</summary>
        public bool IsBlocked => Studio.PendingEvent != null || Studio.GameOver;

        /// <summary>Advances one day. Returns false (and does nothing) when blocked.</summary>
        public bool Tick()
        {
            if (IsBlocked) return false;

            StaffSystem.EndBurnouts(this);
            foreach (Project p in Studio.Projects.ToArray())
                if (p.State == ProjectState.Developing) ProjectSystem.WorkDay(this, p);
            StaffSystem.RestDay(this);
            StaffSystem.CheckDreams(this);

            Clock.Advance();
            if (Clock.IsNewWeek) SalesSystem.WeeklyTick(this);
            if (Clock.IsIntervalBoundary(B.Int("economy.payrollIntervalDays"))) Payroll();
            return true;
        }

        /// <summary>Advances up to the given number of days, stopping early when blocked. Returns days advanced.</summary>
        public int Run(int days)
        {
            int n = 0;
            while (n < days && Tick()) n++;
            return n;
        }

        private void Payroll()
        {
            double total = 0;
            foreach (Staff s in Studio.Staff) total += s.Salary;
            Studio.Money -= total;
            Studio.NegativePayrollStreak = Studio.Money < 0 ? Studio.NegativePayrollStreak + 1 : 0;
            if (Studio.NegativePayrollStreak >= B.Int("economy.bankruptcyConsecutivePayrolls")) Studio.GameOver = true;
        }

        // ---- Player commands -------------------------------------------------------------------------

        /// <summary>Hires a candidate from the board. Throws InvalidOperationException with the reason when not allowed.</summary>
        public Staff Hire(int candidateId) => HiringSystem.Hire(this, candidateId);

        /// <summary>Adds the campaign's free founders (staff.hiring.foundersAtStart). Call once when a new campaign starts.</summary>
        public List<Staff> AddFounders() => HiringSystem.AddFounders(this, B.Int("staff.hiring.foundersAtStart"));

        /// <summary>Pays to refresh the hiring board.</summary>
        public void RefreshCandidates() => HiringSystem.RefreshCandidates(this, true);

        /// <summary>Starts a project. Throws InvalidOperationException with the reason when not allowed.</summary>
        public Project StartProject(string genreId, string topicId, string scaleId, IList<int> staffIds) =>
            ProjectSystem.Start(this, genreId, topicId, scaleId, staffIds);

        /// <summary>Sets focus shares (gameplay, visuals, story, audio) for a project's current phase.</summary>
        public void SetFocus(int projectId, double[] shares) => ProjectSystem.SetFocus(this, RequireProject(projectId), shares);

        /// <summary>Turns crunch on or off.</summary>
        public void SetCrunch(int projectId, bool on) => RequireProject(projectId).Crunch = on;

        /// <summary>Resolves the pending event with the chosen option.</summary>
        public EventOutcome ChooseEventOption(int choiceIndex) => EventSystem.Choose(this, choiceIndex);

        /// <summary>Adds project.extendPolishDays of polish to a project waiting for the release decision.</summary>
        public void ExtendPolish(int projectId) => ProjectSystem.ExtendPolish(this, RequireProject(projectId));

        /// <summary>Releases a finished project. <paramref name="launchBoost"/> = the player watched the launch-day rewarded ad.</summary>
        public ReleasedGame Release(int projectId, bool launchBoost = false) =>
            ProjectSystem.Release(this, RequireProject(projectId), launchBoost);

        /// <summary>Spends research points to unlock a genre or topic.</summary>
        public void Unlock(string genreOrTopicId)
        {
            int cost;
            HashSet<string> target;
            if (Content.HasGenre(genreOrTopicId)) { cost = Content.Genre(genreOrTopicId).ResearchCost; target = Studio.UnlockedGenres; }
            else if (Content.HasTopic(genreOrTopicId)) { cost = Content.Topic(genreOrTopicId).ResearchCost; target = Studio.UnlockedTopics; }
            else throw new InvalidOperationException("Unknown genre or topic '" + genreOrTopicId + "'.");
            if (target.Contains(genreOrTopicId)) throw new InvalidOperationException("Already unlocked.");
            if (Studio.Research < cost) throw new InvalidOperationException("Not enough research points.");
            Studio.Research -= cost;
            target.Add(genreOrTopicId);
        }

        private Project RequireProject(int projectId) =>
            Studio.FindProject(projectId) ?? throw new InvalidOperationException("No project with id " + projectId + ".");
    }
}
