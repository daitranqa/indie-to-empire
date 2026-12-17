using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>The player's studio: money, people, projects and history. Plain data.</summary>
    public sealed class Studio
    {
        public double Money;
        public double Fans;
        public double Research;

        public List<Staff> Staff = new List<Staff>();
        public List<Staff> Candidates = new List<Staff>();
        public List<Project> Projects = new List<Project>();
        public List<ReleasedGame> Games = new List<ReleasedGame>();

        public HashSet<string> UnlockedGenres = new HashSet<string>();
        public HashSet<string> UnlockedTopics = new HashSet<string>();

        /// <summary>Combo ratings the player has discovered, keyed "genre|topic".</summary>
        public Dictionary<string, ComboRating> KnownCombos = new Dictionary<string, ComboRating>();

        public PendingEvent PendingEvent;
        public int NegativePayrollStreak;
        public bool GameOver;

        /// <summary>Next id for staff, projects and games.</summary>
        public int NextId = 1;

        /// <summary>Key for <see cref="KnownCombos"/>.</summary>
        public static string ComboKey(string genreId, string topicId) => genreId + "|" + topicId;

        /// <summary>Staff by id, or null.</summary>
        public Staff FindStaff(int id) => Staff.Find(s => s.Id == id);

        /// <summary>Project by id, or null.</summary>
        public Project FindProject(int id) => Projects.Find(p => p.Id == id);
    }
}
