using System;
using System.Collections.Generic;
using IndieToEmpire.Sim.Json;

namespace IndieToEmpire.Sim
{
    /// <summary>All game content, parsed from the JSON files in content/. Read-only after loading.</summary>
    public sealed class ContentDb
    {
        public List<Genre> Genres { get; } = new List<Genre>();
        public List<Topic> Topics { get; } = new List<Topic>();
        public List<Trait> Traits { get; } = new List<Trait>();
        public List<GameEvent> Events { get; } = new List<GameEvent>();
        public Balance Balance { get; private set; }

        private readonly Dictionary<string, Genre> _genres = new Dictionary<string, Genre>();
        private readonly Dictionary<string, Topic> _topics = new Dictionary<string, Topic>();
        private readonly Dictionary<string, Trait> _traits = new Dictionary<string, Trait>();

        /// <summary>Builds the database from the text of each content file. Unity passes TextAsset.text; tests read files.</summary>
        public static ContentDb FromJson(string genresJson, string topicsJson, string traitsJson, string eventsJson, string balanceJson)
        {
            var db = new ContentDb { Balance = new Balance(balanceJson) };
            foreach (object o in JsonRead.Arr(MiniJson.Parse(genresJson), "genres.json")) db.AddGenre(JsonRead.Obj(o, "genres.json"));
            foreach (object o in JsonRead.Arr(MiniJson.Parse(topicsJson), "topics.json")) db.AddTopic(JsonRead.Obj(o, "topics.json"));
            foreach (object o in JsonRead.Arr(MiniJson.Parse(traitsJson), "traits.json")) db.AddTrait(JsonRead.Obj(o, "traits.json"));
            foreach (object o in JsonRead.Arr(MiniJson.Parse(eventsJson), "events.json")) db.AddEvent(JsonRead.Obj(o, "events.json"));
            return db;
        }

        /// <summary>Genre by id or throws.</summary>
        public Genre Genre(string id) => Lookup(_genres, id, "genre");

        /// <summary>Topic by id or throws.</summary>
        public Topic Topic(string id) => Lookup(_topics, id, "topic");

        /// <summary>Trait by id or throws.</summary>
        public Trait Trait(string id) => Lookup(_traits, id, "trait");

        /// <summary>True if the genre id exists.</summary>
        public bool HasGenre(string id) => id != null && _genres.ContainsKey(id);

        /// <summary>True if the topic id exists.</summary>
        public bool HasTopic(string id) => id != null && _topics.ContainsKey(id);

        private static T Lookup<T>(Dictionary<string, T> map, string id, string what)
        {
            if (id != null && map.TryGetValue(id, out T v)) return v;
            throw new KeyNotFoundException("Unknown " + what + " '" + id + "'.");
        }

        private void AddGenre(Dictionary<string, object> o)
        {
            string where = "genres.json";
            var g = new Genre
            {
                Id = JsonRead.Str(o, "id", where),
                Name = JsonRead.Str(o, "name", where),
                MarketMult = JsonRead.Num(o, "marketMult", where),
                ResearchCost = JsonRead.Int(o, "researchCost", where),
                UnlockYear = JsonRead.Int(o, "unlockYear", where)
            };
            where = "genres.json " + g.Id;
            var profile = JsonRead.Obj(JsonRead.Field(o, "profile", where), where + ".profile");
            for (int s = 0; s < Names.StatCount; s++) g.Profile[s] = JsonRead.Num(profile, Names.Stats[s], where + ".profile");
            _genres.Add(g.Id, g);
            Genres.Add(g);
        }

        private void AddTopic(Dictionary<string, object> o)
        {
            string where = "topics.json";
            var t = new Topic
            {
                Id = JsonRead.Str(o, "id", where),
                Name = JsonRead.Str(o, "name", where),
                ResearchCost = JsonRead.Int(o, "researchCost", where),
                UnlockYear = JsonRead.Int(o, "unlockYear", where)
            };
            where = "topics.json " + t.Id;
            foreach (string id in JsonRead.StrList(o, "goodWith", where)) t.GoodWith.Add(id);
            foreach (string id in JsonRead.StrList(o, "badWith", where)) t.BadWith.Add(id);
            _topics.Add(t.Id, t);
            Topics.Add(t);
        }

        private void AddTrait(Dictionary<string, object> o)
        {
            string where = "traits.json";
            var t = new Trait
            {
                Id = JsonRead.Str(o, "id", where),
                Name = JsonRead.Str(o, "name", where),
                Description = JsonRead.Str(o, "description", where)
            };
            where = "traits.json " + t.Id;
            foreach (var pair in JsonRead.Obj(JsonRead.Field(o, "effects", where), where + ".effects"))
            {
                if (!(pair.Value is double v)) throw new FormatException(where + ".effects." + pair.Key + ": expected a number.");
                t.Effects[pair.Key] = v;
            }
            _traits.Add(t.Id, t);
            Traits.Add(t);
        }

        private void AddEvent(Dictionary<string, object> o)
        {
            string where = "events.json";
            var e = new GameEvent
            {
                Id = JsonRead.Str(o, "id", where),
                Title = JsonRead.Str(o, "title", where),
                Body = JsonRead.Str(o, "body", where),
                MinYear = JsonRead.Int(o, "minYear", where),
                MaxYear = JsonRead.Int(o, "maxYear", where),
                Weight = JsonRead.Num(o, "weight", where),
                Actors = JsonRead.Int(o, "actors", where),
                RequiresTrait = JsonRead.OptStr(o, "requiresTrait")
            };
            where = "events.json " + e.Id;
            foreach (string p in JsonRead.StrList(o, "phases", where))
                e.Phases.Add((Phase)Names.IndexOf(Names.Phases, p, "phase"));
            foreach (object c in JsonRead.Arr(JsonRead.Field(o, "choices", where), where + ".choices"))
                e.Choices.Add(ReadChoice(JsonRead.Obj(c, where + ".choices"), where));
            Events.Add(e);
        }

        private static EventChoice ReadChoice(Dictionary<string, object> o, string where)
        {
            var choice = new EventChoice { Label = JsonRead.Str(o, "label", where) };
            if (o.TryGetValue("gamble", out object g))
            {
                var gamble = JsonRead.Obj(g, where + ".gamble");
                choice.IsGamble = true;
                choice.GambleChance = JsonRead.Num(gamble, "chance", where + ".gamble");
                choice.Success = ReadEffects(JsonRead.Field(gamble, "success", where + ".gamble"), where + ".gamble.success");
                choice.Failure = ReadEffects(JsonRead.Field(gamble, "failure", where + ".gamble"), where + ".gamble.failure");
            }
            else
            {
                choice.Effects = ReadEffects(JsonRead.Field(o, "effects", where), where + ".effects");
            }
            return choice;
        }

        private static Effects ReadEffects(object node, string where)
        {
            var effects = new Effects();
            foreach (var pair in JsonRead.Obj(node, where))
            {
                if (!(pair.Value is double v)) throw new FormatException(where + "." + pair.Key + ": expected a number.");
                effects.Values[pair.Key] = (int)Math.Round(v);
            }
            return effects;
        }
    }
}
