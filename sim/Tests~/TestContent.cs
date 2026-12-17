using System;
using System.IO;
using NUnit.Framework;

namespace IndieToEmpire.Sim.Tests
{
    /// <summary>Loads the real content/ files and builds test fixtures.</summary>
    internal static class TestContent
    {
        private static string _root;

        /// <summary>Repo root, found by walking up from the test binaries until content/balance.json exists.</summary>
        public static string Root
        {
            get
            {
                if (_root != null) return _root;
                var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
                while (dir != null && !File.Exists(Path.Combine(dir.FullName, "content", "balance.json"))) dir = dir.Parent;
                if (dir == null) throw new InvalidOperationException("Could not find content/balance.json above the test directory.");
                _root = dir.FullName;
                return _root;
            }
        }

        public static string Read(string file) => File.ReadAllText(Path.Combine(Root, "content", file));

        public static ContentDb Load() =>
            ContentDb.FromJson(Read("genres.json"), Read("topics.json"), Read("traits.json"), Read("events.json"), Read("balance.json"));

        /// <summary>A new campaign with real content.</summary>
        public static Simulation NewSim(ulong seed = 1) => new Simulation(Load(), seed);

        /// <summary>A new campaign with randomness and events switched off, for exact formula checks.</summary>
        public static Simulation QuietSim(ulong seed = 1)
        {
            Simulation sim = NewSim(seed);
            sim.B.Override("staff.dailyVariance", 0);
            sim.B.Override("staff.relationship.clashChancePerDay", 0);
            sim.B.Override("events.chancePerDay", 0);
            sim.B.Override("release.critics.noise", 0);
            sim.B.Override("staff.dream.quitChancePerDayAfterPatience", 0);
            return sim;
        }

        /// <summary>Adds a hand-made staff member with no traits and no dream.</summary>
        public static Staff AddStaff(Simulation sim, double code, double art, double sound, double design, double writing,
                                     Role role = Role.Programmer)
        {
            var s = new Staff
            {
                Id = sim.Studio.NextId++,
                Name = "Test",
                Role = role,
                Energy = sim.B.Num("staff.energy.max"),
                Loyalty = sim.B.Num("staff.loyalty.start"),
                Salary = 1000
            };
            s.Skills[0] = code;
            s.Skills[1] = art;
            s.Skills[2] = sound;
            s.Skills[3] = design;
            s.Skills[4] = writing;
            sim.Studio.Staff.Add(s);
            return s;
        }

        /// <summary>A bare project (not started through ProjectSystem) for formula tests.</summary>
        public static Project BareProject(Simulation sim, string genre, string topic, string scale = "small")
        {
            var p = new Project { Id = sim.Studio.NextId++, GenreId = genre, TopicId = topic, ScaleId = scale };
            Array.Copy(sim.Content.Genre(genre).Profile, p.Focus, Names.StatCount);
            p.PhaseDays[0] = 18;
            p.PhaseDays[1] = 54;
            p.PhaseDays[2] = 18;
            return p;
        }
    }
}
