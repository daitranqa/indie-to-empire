using System;

namespace IndieToEmpire.Sim
{
    /// <summary>Output stats a game project accumulates.</summary>
    public enum Stat { Gameplay = 0, Visuals = 1, Story = 2, Audio = 3 }

    /// <summary>Staff skills.</summary>
    public enum Skill { Code = 0, Art = 1, Sound = 2, Design = 3, Writing = 4 }

    /// <summary>Staff roles; the role's primary skill has the same index in <see cref="Skill"/>.</summary>
    public enum Role { Programmer = 0, Artist = 1, SoundDesigner = 2, Designer = 3, Writer = 4 }

    /// <summary>Development phases of a project.</summary>
    public enum Phase { Prototype = 0, Production = 1, Polish = 2 }

    /// <summary>How well a genre and topic fit together.</summary>
    public enum ComboRating { Bad = 0, Neutral = 1, Great = 2 }

    /// <summary>Lifecycle of a project in development.</summary>
    public enum ProjectState { Developing = 0, AwaitingReleaseDecision = 1 }

    /// <summary>String names used in content JSON for the enums above.</summary>
    public static class Names
    {
        /// <summary>Number of stats.</summary>
        public const int StatCount = 4;

        /// <summary>Number of skills.</summary>
        public const int SkillCount = 5;

        /// <summary>JSON names of stats, indexed by <see cref="Stat"/>.</summary>
        public static readonly string[] Stats = { "gameplay", "visuals", "story", "audio" };

        /// <summary>JSON names of skills, indexed by <see cref="Skill"/>.</summary>
        public static readonly string[] Skills = { "code", "art", "sound", "design", "writing" };

        /// <summary>JSON names of phases, indexed by <see cref="Phase"/>.</summary>
        public static readonly string[] Phases = { "prototype", "production", "polish" };

        /// <summary>Finds the index of a name or throws.</summary>
        public static int IndexOf(string[] names, string name, string what)
        {
            int i = Array.IndexOf(names, name);
            if (i < 0) throw new FormatException("Unknown " + what + " '" + name + "'.");
            return i;
        }
    }
}
