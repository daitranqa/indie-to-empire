using System;
using System.Collections.Generic;
using IndieToEmpire.Sim.Json;

namespace IndieToEmpire.Sim
{
    /// <summary>One project scale from balance.json → project.scales.</summary>
    public sealed class ScaleDef
    {
        public string Id;
        public int DurationDays;
        public double Budget;
        public double ExpectedPoints;
        public double Price;
        public double MarketMult;
        public double BugTolerance;
        public int MinTeam;
    }

    /// <summary>
    /// Tunable numbers from content/balance.json, read by dotted path exactly as the specs name them
    /// (e.g. "staff.energy.drainPerDay"). Values can be overridden at runtime (tests, remote config).
    /// </summary>
    public sealed class Balance
    {
        private readonly Dictionary<string, object> _root;
        private readonly Dictionary<string, double> _cache = new Dictionary<string, double>();

        /// <summary>Scales by id.</summary>
        public Dictionary<string, ScaleDef> Scales { get; } = new Dictionary<string, ScaleDef>();

        /// <summary>staff.skillToStat as [stat, skill] weights.</summary>
        public double[,] SkillToStat { get; } = new double[Names.StatCount, Names.SkillCount];

        /// <summary>release.critics.tastes: the stat each critic prefers.</summary>
        public Stat[] CriticTastes { get; private set; }

        /// <summary>Parses balance.json.</summary>
        public Balance(string json)
        {
            _root = JsonRead.Obj(MiniJson.Parse(json), "balance.json");
            ReadScales();
            ReadSkillToStat();
            ReadCritics();
        }

        /// <summary>Number at a dotted path. Throws KeyNotFoundException naming the path when missing.</summary>
        public double Num(string path)
        {
            if (_cache.TryGetValue(path, out double cached)) return cached;
            object node = Node(path);
            if (!(node is double d)) throw new FormatException("balance.json " + path + ": expected a number.");
            _cache[path] = d;
            return d;
        }

        /// <summary>Integer at a dotted path (rounded).</summary>
        public int Int(string path) => (int)Math.Round(Num(path));

        /// <summary>Replaces a number for this session only (tests, remote config).</summary>
        public void Override(string path, double value)
        {
            Node(path); // throws if the path does not exist, so typos fail loudly
            _cache[path] = value;
        }

        /// <summary>Raw JSON node at a dotted path.</summary>
        public object Node(string path)
        {
            object current = _root;
            foreach (string part in path.Split('.'))
            {
                if (!(current is Dictionary<string, object> obj) || !obj.TryGetValue(part, out current))
                    throw new KeyNotFoundException("balance.json has no key '" + path + "'.");
            }
            return current;
        }

        private void ReadScales()
        {
            var scales = JsonRead.Obj(Node("project.scales"), "project.scales");
            foreach (var pair in scales)
            {
                string where = "project.scales." + pair.Key;
                var s = JsonRead.Obj(pair.Value, where);
                Scales[pair.Key] = new ScaleDef
                {
                    Id = pair.Key,
                    DurationDays = JsonRead.Int(s, "durationDays", where),
                    Budget = JsonRead.Num(s, "budget", where),
                    ExpectedPoints = JsonRead.Num(s, "expectedPoints", where),
                    Price = JsonRead.Num(s, "price", where),
                    MarketMult = JsonRead.Num(s, "marketMult", where),
                    BugTolerance = JsonRead.Num(s, "bugTolerance", where),
                    MinTeam = JsonRead.Int(s, "minTeam", where)
                };
            }
        }

        private void ReadSkillToStat()
        {
            var map = JsonRead.Obj(Node("staff.skillToStat"), "staff.skillToStat");
            foreach (var statPair in map)
            {
                int stat = Names.IndexOf(Names.Stats, statPair.Key, "stat");
                var skills = JsonRead.Obj(statPair.Value, "staff.skillToStat." + statPair.Key);
                foreach (var skillPair in skills)
                {
                    int skill = Names.IndexOf(Names.Skills, skillPair.Key, "skill");
                    if (!(skillPair.Value is double w))
                        throw new FormatException("staff.skillToStat." + statPair.Key + "." + skillPair.Key + ": expected a number.");
                    SkillToStat[stat, skill] = w;
                }
            }
        }

        private void ReadCritics()
        {
            var tastes = JsonRead.Arr(Node("release.critics.tastes"), "release.critics.tastes");
            CriticTastes = new Stat[tastes.Count];
            for (int i = 0; i < tastes.Count; i++)
            {
                string name = tastes[i] as string;
                CriticTastes[i] = (Stat)Names.IndexOf(Names.Stats, name, "stat");
            }
        }
    }
}
