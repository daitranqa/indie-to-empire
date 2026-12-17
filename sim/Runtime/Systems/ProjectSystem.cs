using System;
using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>Project lifecycle: start, daily work, phases, polish extension, release. See docs/design/game-project.md.</summary>
    public static class ProjectSystem
    {
        /// <summary>Rules 1–4: validates and starts a project.</summary>
        public static Project Start(Simulation sim, string genreId, string topicId, string scaleId, IList<int> staffIds)
        {
            Studio st = sim.Studio;
            Balance b = sim.B;
            if (!st.UnlockedGenres.Contains(genreId)) throw new InvalidOperationException("Genre '" + genreId + "' is not unlocked.");
            if (!st.UnlockedTopics.Contains(topicId)) throw new InvalidOperationException("Topic '" + topicId + "' is not unlocked.");
            if (!b.Scales.TryGetValue(scaleId ?? "", out ScaleDef scale)) throw new InvalidOperationException("Unknown scale '" + scaleId + "'.");
            if (staffIds == null || staffIds.Count < scale.MinTeam)
                throw new InvalidOperationException("This scale needs at least " + scale.MinTeam + " staff.");

            var team = new List<Staff>();
            foreach (int id in staffIds)
            {
                Staff s = st.FindStaff(id) ?? throw new InvalidOperationException("No staff with id " + id + ".");
                if (s.ProjectId >= 0) throw new InvalidOperationException(s.Name + " is already on a project.");
                if (s.IsBurntOut) throw new InvalidOperationException(s.Name + " is burnt out.");
                if (team.Contains(s)) throw new InvalidOperationException(s.Name + " is listed twice.");
                team.Add(s);
            }

            Genre genre = sim.Content.Genre(genreId);
            var p = new Project
            {
                Id = st.NextId++,
                GenreId = genreId,
                TopicId = topicId,
                ScaleId = scaleId,
                StartDay = sim.Clock.Day
            };
            int total = scale.DurationDays;
            p.PhaseDays[0] = (int)Math.Round(total * b.Num("project.phases.prototype"));
            p.PhaseDays[1] = (int)Math.Round(total * b.Num("project.phases.production"));
            p.PhaseDays[2] = Math.Max(1, total - p.PhaseDays[0] - p.PhaseDays[1]);
            Array.Copy(genre.Profile, p.Focus, Names.StatCount);
            foreach (Staff s in team)
            {
                s.ProjectId = p.Id;
                p.TeamIds.Add(s.Id);
            }
            st.Money -= scale.Budget;
            st.Projects.Add(p);
            return p;
        }

        /// <summary>Rule 5: sets focus shares; each a multiple of project.focusStep percent, summing to 100%.</summary>
        public static void SetFocus(Simulation sim, Project p, double[] shares)
        {
            if (shares == null || shares.Length != Names.StatCount) throw new InvalidOperationException("Focus needs 4 shares.");
            double step = sim.B.Num("project.focusStep") / 100.0;
            double sum = 0;
            foreach (double v in shares)
            {
                if (v < 0) throw new InvalidOperationException("Focus shares cannot be negative.");
                double steps = v / step;
                if (Math.Abs(steps - Math.Round(steps)) > 1e-6) throw new InvalidOperationException("Focus shares must be multiples of the focus step.");
                sum += v;
            }
            if (Math.Abs(sum - 1.0) > 1e-6) throw new InvalidOperationException("Focus shares must sum to 100%.");
            Array.Copy(shares, p.Focus, Names.StatCount);
            p.FocusPending = false;
        }

        /// <summary>Rules 6–10: one day of development.</summary>
        public static void WorkDay(Simulation sim, Project p)
        {
            var team = new List<Staff>();
            foreach (int id in p.TeamIds)
            {
                Staff s = sim.Studio.FindStaff(id);
                if (s != null) team.Add(s);
            }
            if (team.Count == 0) return; // paused: no progress until staff are assigned

            for (int s = 0; s < Names.StatCount; s++) p.FocusDaySum[s] += p.Focus[s];
            p.FocusDays++;

            StaffSystem.WorkDay(sim, p, team);
            EventSystem.MaybeTrigger(sim, p);

            p.DayInPhase++;
            if (p.DayInPhase < p.PhaseDays[(int)p.Phase]) return;
            if (p.Phase == Phase.Polish)
            {
                p.State = ProjectState.AwaitingReleaseDecision;
                return;
            }
            p.Phase = (Phase)((int)p.Phase + 1);
            p.DayInPhase = 0;
            p.FocusPending = true;
        }

        /// <summary>Assigns more free staff to a running project (e.g. after a burnout).</summary>
        public static void AddStaff(Simulation sim, Project p, int staffId)
        {
            Staff s = sim.Studio.FindStaff(staffId) ?? throw new InvalidOperationException("No staff with id " + staffId + ".");
            if (s.ProjectId >= 0 || s.IsBurntOut) throw new InvalidOperationException(s.Name + " is not available.");
            s.ProjectId = p.Id;
            p.TeamIds.Add(s.Id);
        }

        /// <summary>Rule 10: more polish instead of releasing now.</summary>
        public static void ExtendPolish(Simulation sim, Project p)
        {
            if (p.State != ProjectState.AwaitingReleaseDecision) throw new InvalidOperationException("The project is still in development.");
            p.PhaseDays[(int)Phase.Polish] += sim.B.Int("project.extendPolishDays");
            p.State = ProjectState.Developing;
        }

        /// <summary>Rules 15–29: evaluates, reviews and lists the game; frees the team.</summary>
        public static ReleasedGame Release(Simulation sim, Project p, bool launchBoost)
        {
            if (p.State != ProjectState.AwaitingReleaseDecision) throw new InvalidOperationException("The project is not finished yet.");
            if (sim.Studio.PendingEvent != null && sim.Studio.PendingEvent.ProjectId == p.Id)
                throw new InvalidOperationException("Resolve the pending event first.");

            var team = new List<Staff>();
            foreach (int id in p.TeamIds)
            {
                Staff s = sim.Studio.FindStaff(id);
                if (s != null) team.Add(s);
            }

            ReleasedGame game = ReleaseSystem.Evaluate(sim, p, team);
            game.LaunchBoost = launchBoost;
            sim.Studio.Games.Add(game);
            sim.Studio.KnownCombos[Studio.ComboKey(p.GenreId, p.TopicId)] = game.Combo;

            StaffSystem.FulfilDreams(sim, team, p.GenreId);
            foreach (Staff s in team) s.ProjectId = -1;
            sim.Studio.Projects.Remove(p);
            return game;
        }
    }
}
