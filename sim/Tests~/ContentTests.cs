using System;
using System.Collections.Generic;
using IndieToEmpire.Sim.Json;
using NUnit.Framework;

namespace IndieToEmpire.Sim.Tests
{
    public class MiniJsonTests
    {
        [Test]
        public void ParsesNestedValues()
        {
            var o = (Dictionary<string, object>)MiniJson.Parse("{\"a\": [1, 2.5, -3e2], \"b\": {\"c\": true, \"d\": null}, \"e\": \"x\\\"y\\u0041\"}");
            var a = (List<object>)o["a"];
            Assert.AreEqual(3, a.Count);
            Assert.AreEqual(2.5, (double)a[1]);
            Assert.AreEqual(-300.0, (double)a[2]);
            var b = (Dictionary<string, object>)o["b"];
            Assert.AreEqual(true, b["c"]);
            Assert.IsNull(b["d"]);
            Assert.AreEqual("x\"yA", o["e"]);
        }

        [Test]
        public void ParsesEmptyContainers()
        {
            Assert.AreEqual(0, ((Dictionary<string, object>)MiniJson.Parse(" { } ")).Count);
            Assert.AreEqual(0, ((List<object>)MiniJson.Parse("[]")).Count);
        }

        [TestCase("{\"a\": 1,}")]
        [TestCase("[1 2]")]
        [TestCase("{\"a\" 1}")]
        [TestCase("\"open")]
        [TestCase("tru")]
        [TestCase("{} extra")]
        public void RejectsInvalidJson(string json)
        {
            Assert.Throws<FormatException>(() => MiniJson.Parse(json));
        }
    }

    public class ContentLoadTests
    {
        [Test]
        public void LoadsRealContent()
        {
            ContentDb db = TestContent.Load();
            Assert.AreEqual(6, db.Genres.Count);
            Assert.AreEqual(12, db.Topics.Count);
            Assert.AreEqual(8, db.Traits.Count);
            Assert.AreEqual(10, db.Events.Count);
        }

        [Test]
        public void ReadsFieldsCorrectly()
        {
            ContentDb db = TestContent.Load();
            Assert.AreEqual(0.6, db.Genre("puzzle").Profile[(int)Stat.Gameplay], 1e-9);
            Assert.AreEqual(ComboRating.Great, db.Topic("robots").RateWith("puzzle"));
            Assert.AreEqual(ComboRating.Bad, db.Topic("robots").RateWith("adventure"));
            Assert.AreEqual(ComboRating.Neutral, db.Topic("robots").RateWith("rpg"));
            Assert.AreEqual(0.6, db.Trait("perfectionist").Mult("bugsMult"), 1e-9);
            Assert.AreEqual(1.0, db.Trait("perfectionist").Mult("launchFansMult"), 1e-9);

            GameEvent cartridge = db.Events.Find(e => e.Id == "cartridge_full");
            Assert.IsTrue(cartridge.Choices[2].IsGamble);
            Assert.AreEqual(0.5, cartridge.Choices[2].GambleChance, 1e-9);
            Assert.AreEqual(-8, cartridge.Choices[0].Effects.Get("story"));
            Assert.AreEqual("perfectionist", db.Events.Find(e => e.Id == "pixel_perfect").RequiresTrait);
        }

        [Test]
        public void ReadsBalance()
        {
            Balance b = TestContent.Load().Balance;
            Assert.AreEqual(1984, b.Int("time.startYear"));
            Assert.AreEqual(0.6, b.Num("staff.energy.drainPerDay"), 1e-9);
            Assert.AreEqual(90, b.Scales["small"].DurationDays);
            Assert.AreEqual(3, b.Scales["medium"].MinTeam);
            Assert.AreEqual(0.8, b.SkillToStat[(int)Stat.Visuals, (int)Skill.Art], 1e-9);
            Assert.AreEqual(0.0, b.SkillToStat[(int)Stat.Audio, (int)Skill.Code], 1e-9);
            Assert.AreEqual(4, b.CriticTastes.Length);
        }

        [Test]
        public void BalanceOverrideAndErrors()
        {
            Balance b = TestContent.Load().Balance;
            b.Override("staff.energy.drainPerDay", 2);
            Assert.AreEqual(2.0, b.Num("staff.energy.drainPerDay"));
            Assert.Throws<KeyNotFoundException>(() => b.Num("staff.energy.typo"));
            Assert.Throws<KeyNotFoundException>(() => b.Override("nope.nope", 1));
            Assert.Throws<FormatException>(() => b.Num("staff.energy"));
        }

        [Test]
        public void UnknownIdsThrow()
        {
            ContentDb db = TestContent.Load();
            Assert.Throws<KeyNotFoundException>(() => db.Genre("mmo"));
            Assert.IsFalse(db.HasTopic("mmo"));
        }
    }
}
