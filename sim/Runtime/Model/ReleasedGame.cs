namespace IndieToEmpire.Sim
{
    /// <summary>A released game in the studio history, including its sales state.</summary>
    public sealed class ReleasedGame
    {
        public int Id;
        public string GenreId;
        public string TopicId;
        public string ScaleId;
        public int ReleaseDay;
        public int ReleaseYear;

        /// <summary>Final quality Q (0..release.qualityCap).</summary>
        public double Quality;

        public ComboRating Combo;

        /// <summary>One score per critic, 1..reviewScale.</summary>
        public int[] Reviews;

        public double AverageReview;

        /// <summary>Points per stat at release, indexed by <see cref="Stat"/>.</summary>
        public double[] Points;

        public double BugsAtRelease;

        /// <summary>Product of the team's launchFansMult, applied in week 1.</summary>
        public double LaunchFansMult = 1.0;

        /// <summary>True if the player used the launch-day rewarded ad.</summary>
        public bool LaunchBoost;

        public bool OnMarket = true;
        public int WeeksOnMarket;
        public double LastWeekUnits;
        public double TotalUnits;
        public double Revenue;
    }
}
