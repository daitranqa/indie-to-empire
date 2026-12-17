using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>A game in development (see docs/design/game-project.md).</summary>
    public sealed class Project
    {
        public int Id;
        public string GenreId;
        public string TopicId;
        public string ScaleId;
        public int StartDay;
        public List<int> TeamIds = new List<int>();

        public ProjectState State = ProjectState.Developing;
        public Phase Phase = Phase.Prototype;

        /// <summary>Length of each phase in days, indexed by <see cref="Phase"/>. Events and polish extensions add days.</summary>
        public int[] PhaseDays = new int[3];

        /// <summary>Days completed in the current phase.</summary>
        public int DayInPhase;

        /// <summary>Current focus shares, indexed by <see cref="Stat"/>; sum 1.</summary>
        public double[] Focus = new double[Names.StatCount];

        /// <summary>True at the start of a new phase until the player confirms focus (UI hint only).</summary>
        public bool FocusPending = true;

        /// <summary>Sum of daily focus shares, for the day-weighted average.</summary>
        public double[] FocusDaySum = new double[Names.StatCount];

        /// <summary>Number of working days summed in <see cref="FocusDaySum"/>.</summary>
        public int FocusDays;

        /// <summary>Points per stat, indexed by <see cref="Stat"/>.</summary>
        public double[] Points = new double[Names.StatCount];

        public double Bugs;
        public bool Crunch;
        public HashSet<string> SeenEventIds = new HashSet<string>();
        public int EventsTriggered;

        /// <summary>Total days across all phases.</summary>
        public int TotalDays => PhaseDays[0] + PhaseDays[1] + PhaseDays[2];

        /// <summary>Sum of all stat points.</summary>
        public double TotalPoints => Points[0] + Points[1] + Points[2] + Points[3];

        /// <summary>Day-weighted average focus actually used; falls back to current focus before any working day.</summary>
        public double[] AverageFocus()
        {
            var avg = new double[Names.StatCount];
            for (int s = 0; s < Names.StatCount; s++)
                avg[s] = FocusDays > 0 ? FocusDaySum[s] / FocusDays : Focus[s];
            return avg;
        }
    }

    /// <summary>An event waiting for the player's choice. The simulation does not advance while one is pending.</summary>
    public sealed class PendingEvent
    {
        public GameEvent Event;
        public int ProjectId;

        /// <summary>Staff id for {staff}, or -1.</summary>
        public int Actor1 = -1;

        /// <summary>Staff id for {staff2}, or -1.</summary>
        public int Actor2 = -1;
    }
}
