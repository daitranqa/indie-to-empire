using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>A staff member (see docs/design/staff.md). Plain data; rules live in StaffSystem.</summary>
    public sealed class Staff
    {
        public int Id;
        public string Name;
        public Role Role;
        public int Level = 1;
        public double Xp;

        /// <summary>Skills indexed by <see cref="Skill"/>.</summary>
        public double[] Skills = new double[Names.SkillCount];

        public double Salary;
        public double Energy;
        public double Loyalty;
        public List<string> TraitIds = new List<string>();

        /// <summary>Dream genre id, or null.</summary>
        public string DreamGenreId;

        public int DreamSinceDay;

        /// <summary>Day the burnout ends; -1 when not burnt out.</summary>
        public int BurnoutUntilDay = -1;

        /// <summary>Project the staff works on; -1 when free.</summary>
        public int ProjectId = -1;

        /// <summary>Relationship with other staff by id, -100..100; missing = 0.</summary>
        public Dictionary<int, double> Relationships = new Dictionary<int, double>();

        /// <summary>Primary skill of the role.</summary>
        public Skill PrimarySkill => (Skill)(int)Role;

        /// <summary>True while burnt out.</summary>
        public bool IsBurntOut => BurnoutUntilDay >= 0;

        /// <summary>Skill value.</summary>
        public double Get(Skill skill) => Skills[(int)skill];

        /// <summary>Relationship with another staff member (0 if unknown).</summary>
        public double RelationshipWith(int otherId) => Relationships.TryGetValue(otherId, out double v) ? v : 0.0;

        /// <summary>Average skill.</summary>
        public double AverageSkill
        {
            get
            {
                double sum = 0;
                foreach (double s in Skills) sum += s;
                return sum / Skills.Length;
            }
        }
    }
}
