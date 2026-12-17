using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>A genre from content/genres.json.</summary>
    public sealed class Genre
    {
        public string Id;
        public string Name;

        /// <summary>Ideal focus shares and quality weights, indexed by <see cref="Stat"/>; sums to 1.</summary>
        public double[] Profile = new double[Names.StatCount];

        public double MarketMult;
        public int ResearchCost;
        public int UnlockYear;
    }

    /// <summary>A topic from content/topics.json.</summary>
    public sealed class Topic
    {
        public string Id;
        public string Name;
        public HashSet<string> GoodWith = new HashSet<string>();
        public HashSet<string> BadWith = new HashSet<string>();
        public int ResearchCost;
        public int UnlockYear;

        /// <summary>Combo rating of this topic with a genre.</summary>
        public ComboRating RateWith(string genreId)
        {
            if (GoodWith.Contains(genreId)) return ComboRating.Great;
            if (BadWith.Contains(genreId)) return ComboRating.Bad;
            return ComboRating.Neutral;
        }
    }

    /// <summary>A staff trait from content/traits.json. Missing effect keys mean 1.0.</summary>
    public sealed class Trait
    {
        public string Id;
        public string Name;
        public string Description;
        public Dictionary<string, double> Effects = new Dictionary<string, double>();

        /// <summary>Multiplier for an effect key, 1.0 when the trait does not have it.</summary>
        public double Mult(string key) => Effects.TryGetValue(key, out double v) ? v : 1.0;
    }

    /// <summary>Integer effects of an event choice (keys from events.schema.json). Missing keys mean 0.</summary>
    public sealed class Effects
    {
        public Dictionary<string, int> Values = new Dictionary<string, int>();

        /// <summary>Value of a key, 0 when absent.</summary>
        public int Get(string key) => Values.TryGetValue(key, out int v) ? v : 0;
    }

    /// <summary>One choice of a development event.</summary>
    public sealed class EventChoice
    {
        public string Label;

        /// <summary>Fixed effects; null when the choice is a gamble.</summary>
        public Effects Effects;

        /// <summary>True when the outcome is rolled.</summary>
        public bool IsGamble;

        public double GambleChance;
        public Effects Success;
        public Effects Failure;
    }

    /// <summary>A development event from content/events.json.</summary>
    public sealed class GameEvent
    {
        public string Id;
        public string Title;
        public string Body;
        public HashSet<Phase> Phases = new HashSet<Phase>();
        public int MinYear;
        public int MaxYear;
        public double Weight;
        public int Actors;

        /// <summary>Trait id actor 1 must have, or null.</summary>
        public string RequiresTrait;

        public List<EventChoice> Choices = new List<EventChoice>();
    }
}
