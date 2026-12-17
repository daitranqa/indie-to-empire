using System;
using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>Result of an event choice.</summary>
    public sealed class EventOutcome
    {
        /// <summary>Effects that were applied.</summary>
        public Effects Applied;

        /// <summary>True when the choice was a gamble.</summary>
        public bool WasGamble;

        /// <summary>True when a gamble succeeded (false for non-gambles).</summary>
        public bool GambleWon;
    }

    /// <summary>Development events (game-project.md rules 8, 11–14).</summary>
    public static class EventSystem
    {
        /// <summary>Rule 8: maybe triggers one event for the project today.</summary>
        public static void MaybeTrigger(Simulation sim, Project p)
        {
            if (sim.Studio.PendingEvent != null) return;
            if (p.EventsTriggered >= sim.B.Int("events.maxPerProject")) return;
            if (!sim.Rng.Chance(sim.B.Num("events.chancePerDay"))) return;
            Trigger(sim, p);
        }

        /// <summary>Picks an eligible event by weight and makes it pending. Returns false when none is eligible.</summary>
        public static bool Trigger(Simulation sim, Project p)
        {
            var team = new List<Staff>();
            foreach (int id in p.TeamIds)
            {
                Staff s = sim.Studio.FindStaff(id);
                if (s != null) team.Add(s);
            }

            var eligible = new List<GameEvent>();
            foreach (GameEvent e in sim.Content.Events)
                if (IsEligible(sim, e, p, team)) eligible.Add(e);
            if (eligible.Count == 0) return false;

            var weights = new double[eligible.Count];
            for (int i = 0; i < weights.Length; i++) weights[i] = eligible[i].Weight;
            GameEvent chosen = eligible[sim.Rng.PickWeighted(weights)];

            var pending = new PendingEvent { Event = chosen, ProjectId = p.Id };
            if (chosen.Actors >= 1)
            {
                var candidates = new List<Staff>();
                foreach (Staff s in team)
                    if (chosen.RequiresTrait == null || s.TraitIds.Contains(chosen.RequiresTrait)) candidates.Add(s);
                Staff actor1 = candidates[sim.Rng.NextInt(0, candidates.Count)];
                pending.Actor1 = actor1.Id;
                if (chosen.Actors >= 2)
                {
                    var others = new List<Staff>();
                    foreach (Staff s in team) if (s != actor1) others.Add(s);
                    pending.Actor2 = others[sim.Rng.NextInt(0, others.Count)].Id;
                }
            }

            p.SeenEventIds.Add(chosen.Id);
            p.EventsTriggered++;
            sim.Studio.PendingEvent = pending;
            return true;
        }

        /// <summary>Rule 11.</summary>
        public static bool IsEligible(Simulation sim, GameEvent e, Project p, List<Staff> team)
        {
            if (p.SeenEventIds.Contains(e.Id)) return false;
            if (!e.Phases.Contains(p.Phase)) return false;
            int year = sim.Clock.Year;
            if (year < e.MinYear || year > e.MaxYear) return false;
            if (team.Count < e.Actors) return false;
            if (e.RequiresTrait != null)
            {
                bool found = false;
                foreach (Staff s in team) if (s.TraitIds.Contains(e.RequiresTrait)) found = true;
                if (!found) return false;
            }
            return true;
        }

        /// <summary>Text with {staff} and {staff2} replaced by the actors' names.</summary>
        public static string Fill(Simulation sim, PendingEvent pending, string text)
        {
            Staff a1 = sim.Studio.FindStaff(pending.Actor1);
            Staff a2 = sim.Studio.FindStaff(pending.Actor2);
            if (a2 != null) text = text.Replace("{staff2}", a2.Name);
            if (a1 != null) text = text.Replace("{staff}", a1.Name);
            return text;
        }

        /// <summary>Rules 13–14: applies the chosen option and clears the pending event.</summary>
        public static EventOutcome Choose(Simulation sim, int choiceIndex)
        {
            PendingEvent pending = sim.Studio.PendingEvent ?? throw new InvalidOperationException("No event is waiting for a choice.");
            List<EventChoice> choices = pending.Event.Choices;
            if (choiceIndex < 0 || choiceIndex >= choices.Count) throw new InvalidOperationException("No choice " + choiceIndex + ".");
            EventChoice choice = choices[choiceIndex];

            var outcome = new EventOutcome { WasGamble = choice.IsGamble };
            if (choice.IsGamble)
            {
                outcome.GambleWon = sim.Rng.Chance(choice.GambleChance);
                outcome.Applied = outcome.GambleWon ? choice.Success : choice.Failure;
            }
            else
            {
                outcome.Applied = choice.Effects;
            }

            Project p = sim.Studio.FindProject(pending.ProjectId);
            Apply(sim, outcome.Applied, p, pending);
            sim.Studio.PendingEvent = null;
            return outcome;
        }

        /// <summary>Applies integer effects to the studio, the project and its people.</summary>
        public static void Apply(Simulation sim, Effects fx, Project p, PendingEvent pending)
        {
            Balance b = sim.B;
            Studio st = sim.Studio;
            st.Money += fx.Get("money");
            st.Fans = Math.Max(0.0, st.Fans + fx.Get("fans"));
            st.Research = Math.Max(0.0, st.Research + fx.Get("research"));
            if (p == null) return;

            p.Bugs = Math.Max(0.0, p.Bugs + fx.Get("bugs"));
            for (int s = 0; s < Names.StatCount; s++)
                p.Points[s] = Math.Max(0.0, p.Points[s] + fx.Get(Names.Stats[s]));

            int delay = fx.Get("delayDays");
            if (delay > 0)
            {
                p.PhaseDays[(int)p.Phase] += delay;
                if (p.State == ProjectState.AwaitingReleaseDecision) p.State = ProjectState.Developing;
            }

            int energy = fx.Get("teamEnergy");
            if (energy != 0)
            {
                double max = b.Num("staff.energy.max");
                foreach (int id in p.TeamIds)
                {
                    Staff s = st.FindStaff(id);
                    if (s != null) s.Energy = Math.Max(0.0, Math.Min(max, s.Energy + energy));
                }
            }

            Staff a1 = st.FindStaff(pending.Actor1);
            Staff a2 = st.FindStaff(pending.Actor2);
            int rel = fx.Get("actorsRelationship");
            if (rel != 0 && a1 != null && a2 != null) StaffSystem.AddRelationship(sim, a1, a2, rel);
            int loyalty = fx.Get("actorLoyalty");
            if (loyalty != 0 && a1 != null)
                a1.Loyalty = Math.Max(b.Num("staff.loyalty.min"), Math.Min(b.Num("staff.loyalty.max"), a1.Loyalty + loyalty));
        }
    }
}
