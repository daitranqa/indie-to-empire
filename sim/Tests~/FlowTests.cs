using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace IndieToEmpire.Sim.Tests
{
    public class ProjectFlowTests
    {
        /// <summary>Plays one small game to release, answering every event with its first choice.</summary>
        private static ReleasedGame PlayOneGame(Simulation sim, string genre, string topic)
        {
            var ids = new List<int>();
            foreach (Staff s in sim.Studio.Staff) if (s.ProjectId < 0 && !s.IsBurntOut) ids.Add(s.Id);
            Project p = sim.StartProject(genre, topic, "small", ids);
            for (int guard = 0; guard < 2000; guard++)
            {
                if (sim.Studio.PendingEvent != null) sim.ChooseEventOption(0); // may add delay days
                else if (p.State == ProjectState.Developing) sim.Tick();
                else break;
            }
            Assert.AreEqual(ProjectState.AwaitingReleaseDecision, p.State);
            return sim.Release(p.Id);
        }

        private static void HireTwo(Simulation sim)
        {
            sim.Hire(sim.Studio.Candidates[0].Id);
            sim.Hire(sim.Studio.Candidates[0].Id);
        }

        [Test]
        public void FullLoopFromHireToSales()
        {
            Simulation sim = TestContent.NewSim(42);
            HireTwo(sim);
            ReleasedGame g = PlayOneGame(sim, "action", "space");

            Assert.AreEqual(1, sim.Studio.Games.Count);
            Assert.AreEqual(0, sim.Studio.Projects.Count);
            Assert.AreEqual(ComboRating.Great, g.Combo);
            Assert.IsTrue(sim.Studio.KnownCombos.ContainsKey(Studio.ComboKey("action", "space")));
            Assert.That(g.AverageReview, Is.InRange(1.0, 10.0));
            foreach (Staff s in sim.Studio.Staff) Assert.AreEqual(-1, s.ProjectId);

            double moneyAtRelease = sim.Studio.Money;
            sim.Run(14);
            Assert.That(g.TotalUnits, Is.GreaterThan(0));
            Assert.That(sim.Studio.Money, Is.Not.EqualTo(moneyAtRelease));
        }

        [Test]
        public void SameSeedSameStory()
        {
            Simulation a = TestContent.NewSim(7);
            Simulation b = TestContent.NewSim(7);
            HireTwo(a);
            HireTwo(b);
            ReleasedGame ga = PlayOneGame(a, "puzzle", "robots");
            ReleasedGame gb = PlayOneGame(b, "puzzle", "robots");
            a.Run(60);
            b.Run(60);
            CollectionAssert.AreEqual(ga.Reviews, gb.Reviews);
            Assert.AreEqual(a.Studio.Money, b.Studio.Money);
            Assert.AreEqual(a.Clock.Day, b.Clock.Day);
        }

        [Test]
        public void PhasesFollowBalanceShares()
        {
            Simulation sim = TestContent.QuietSim();
            HireTwo(sim);
            var ids = new List<int> { sim.Studio.Staff[0].Id, sim.Studio.Staff[1].Id };
            Project p = sim.StartProject("action", "space", "small", ids);
            CollectionAssert.AreEqual(new[] { 18, 54, 18 }, p.PhaseDays);
            sim.Run(18);
            Assert.AreEqual(Phase.Production, p.Phase);
            Assert.IsTrue(p.FocusPending);
            sim.Run(72);
            Assert.AreEqual(ProjectState.AwaitingReleaseDecision, p.State);
            sim.ExtendPolish(p.Id);
            Assert.AreEqual(ProjectState.Developing, p.State);
            sim.Run(10);
            Assert.AreEqual(ProjectState.AwaitingReleaseDecision, p.State);
        }

        [Test]
        public void StartValidatesInput()
        {
            Simulation sim = TestContent.QuietSim();
            HireTwo(sim);
            var two = new List<int> { sim.Studio.Staff[0].Id, sim.Studio.Staff[1].Id };
            Assert.Throws<InvalidOperationException>(() => sim.StartProject("rpg", "space", "small", two), "rpg is locked");
            Assert.Throws<InvalidOperationException>(() => sim.StartProject("action", "space", "huge", two));
            Assert.Throws<InvalidOperationException>(() => sim.StartProject("action", "space", "medium", two), "medium needs 3");
            Assert.Throws<InvalidOperationException>(() => sim.StartProject("action", "space", "small", new List<int> { two[0], two[0] }));
            sim.StartProject("action", "space", "small", two);
            Assert.Throws<InvalidOperationException>(() => sim.StartProject("puzzle", "robots", "small", two), "already busy");
        }

        [Test]
        public void FocusMustUseStepsAndSumToOne()
        {
            Simulation sim = TestContent.QuietSim();
            HireTwo(sim);
            Project p = sim.StartProject("action", "space", "small", new List<int> { sim.Studio.Staff[0].Id });
            sim.SetFocus(p.Id, new[] { 0.4, 0.3, 0.1, 0.2 });
            Assert.IsFalse(p.FocusPending);
            Assert.Throws<InvalidOperationException>(() => sim.SetFocus(p.Id, new[] { 0.45, 0.25, 0.1, 0.2 }));
            Assert.Throws<InvalidOperationException>(() => sim.SetFocus(p.Id, new[] { 0.5, 0.3, 0.1, 0.2 }));
        }

        [Test]
        public void ReleaseFulfilsDreams()
        {
            Simulation sim = TestContent.QuietSim();
            HireTwo(sim);
            Staff s = sim.Studio.Staff[0];
            s.DreamGenreId = "action";
            double loyalty = s.Loyalty;
            PlayOneGame(sim, "action", "space");
            Assert.IsNull(s.DreamGenreId);
            Assert.AreEqual(Math.Min(100, loyalty + 30), s.Loyalty, 1e-9);
        }
    }

    public class EventFlowTests
    {
        [Test]
        public void EventBlocksUntilChosen()
        {
            Simulation sim = TestContent.NewSim(3);
            sim.B.Override("events.chancePerDay", 1);
            sim.Hire(sim.Studio.Candidates[0].Id);
            sim.Hire(sim.Studio.Candidates[0].Id);
            var ids = new List<int> { sim.Studio.Staff[0].Id, sim.Studio.Staff[1].Id };
            Project p = sim.StartProject("action", "space", "small", ids);

            Assert.IsTrue(sim.Tick());
            Assert.IsNotNull(sim.Studio.PendingEvent);
            Assert.IsTrue(sim.IsBlocked);
            int day = sim.Clock.Day;
            Assert.IsFalse(sim.Tick());
            Assert.AreEqual(day, sim.Clock.Day);

            Assert.Throws<InvalidOperationException>(() => sim.ChooseEventOption(9));
            EventOutcome outcome = sim.ChooseEventOption(0);
            Assert.IsNotNull(outcome.Applied);
            Assert.IsNull(sim.Studio.PendingEvent);
            Assert.AreEqual(1, p.EventsTriggered);
            Assert.IsTrue(sim.Tick());
        }

        [Test]
        public void TraitEventNeedsTheTrait()
        {
            Simulation sim = TestContent.QuietSim();
            Staff s = TestContent.AddStaff(sim, 10, 10, 10, 10, 10);
            Project p = TestContent.BareProject(sim, "action", "space");
            p.Phase = Phase.Polish;
            GameEvent e = sim.Content.Events.Find(x => x.Id == "pixel_perfect");
            var team = new List<Staff> { s };
            Assert.IsFalse(EventSystem.IsEligible(sim, e, p, team));
            s.TraitIds.Add("perfectionist");
            Assert.IsTrue(EventSystem.IsEligible(sim, e, p, team));
            p.SeenEventIds.Add(e.Id);
            Assert.IsFalse(EventSystem.IsEligible(sim, e, p, team), "events do not repeat within a project");
        }

        [Test]
        public void EffectsApplyAndClamp()
        {
            Simulation sim = TestContent.QuietSim();
            Staff a = TestContent.AddStaff(sim, 10, 10, 10, 10, 10);
            Staff b = TestContent.AddStaff(sim, 10, 10, 10, 10, 10);
            Project p = TestContent.BareProject(sim, "action", "space");
            p.TeamIds.Add(a.Id);
            p.TeamIds.Add(b.Id);
            p.Bugs = 2;
            p.Points[2] = 3;
            var fx = new Effects();
            fx.Values["money"] = -500;
            fx.Values["bugs"] = -5;
            fx.Values["story"] = -8;
            fx.Values["visuals"] = 6;
            fx.Values["teamEnergy"] = -20;
            fx.Values["delayDays"] = 3;
            fx.Values["actorsRelationship"] = -15;
            fx.Values["actorLoyalty"] = 70;
            double money = sim.Studio.Money;

            EventSystem.Apply(sim, fx, p, new PendingEvent { ProjectId = p.Id, Actor1 = a.Id, Actor2 = b.Id });

            Assert.AreEqual(money - 500, sim.Studio.Money, 1e-9);
            Assert.AreEqual(0, p.Bugs, 1e-9);
            Assert.AreEqual(0, p.Points[2], 1e-9);
            Assert.AreEqual(6, p.Points[1], 1e-9);
            Assert.AreEqual(80, a.Energy, 1e-9);
            Assert.AreEqual(21, p.PhaseDays[0]);
            Assert.AreEqual(-15, b.RelationshipWith(a.Id), 1e-9);
            Assert.AreEqual(100, a.Loyalty, 1e-9);
        }
    }

    public class StudioTests
    {
        [Test]
        public void StartsWithCandidatesAndUnlockedBasics()
        {
            Simulation sim = TestContent.NewSim();
            Assert.AreEqual(3, sim.Studio.Candidates.Count);
            Assert.IsTrue(sim.Studio.UnlockedGenres.Contains("action"));
            Assert.IsFalse(sim.Studio.UnlockedGenres.Contains("rpg"));
            Assert.IsFalse(sim.Studio.UnlockedGenres.Contains("simulation"), "unlockYear 1985");
            Assert.AreEqual(30000, sim.Studio.Money, 1e-9);
            foreach (Staff c in sim.Studio.Candidates)
            {
                Assert.AreEqual(0, c.Salary % 10, 1e-9);
                Assert.That(c.Get(c.PrimarySkill), Is.GreaterThanOrEqualTo(10 + 15));
                Assert.That(c.TraitIds.Count, Is.InRange(1, 2));
            }
        }

        [Test]
        public void HiringCostsAFeeAndRespectsTheOfficeSize()
        {
            Simulation sim = TestContent.NewSim();
            Staff first = sim.Studio.Candidates[0];
            double money = sim.Studio.Money;
            sim.Hire(first.Id);
            Assert.AreEqual(money - first.Salary, sim.Studio.Money, 1e-9);
            Assert.AreEqual(2, sim.Studio.Candidates.Count);
            sim.Hire(sim.Studio.Candidates[0].Id);
            sim.Hire(sim.Studio.Candidates[0].Id);
            sim.RefreshCandidates();
            sim.Hire(sim.Studio.Candidates[0].Id);
            Assert.Throws<InvalidOperationException>(() => sim.Hire(sim.Studio.Candidates[0].Id), "garage holds 4");
        }

        [Test]
        public void BankruptAfterThreeNegativePayrolls()
        {
            Simulation sim = TestContent.QuietSim();
            sim.Hire(sim.Studio.Candidates[0].Id);
            sim.Studio.Money = -100000;
            int days = sim.Run(365);
            Assert.IsTrue(sim.Studio.GameOver);
            Assert.AreEqual(90, days);
            Assert.IsFalse(sim.Tick());
        }

        [Test]
        public void UnlockSpendsResearch()
        {
            Simulation sim = TestContent.NewSim();
            Assert.Throws<InvalidOperationException>(() => sim.Unlock("rpg"));
            sim.Studio.Research = 25;
            sim.Unlock("rpg");
            Assert.IsTrue(sim.Studio.UnlockedGenres.Contains("rpg"));
            Assert.AreEqual(5, sim.Studio.Research, 1e-9);
            Assert.Throws<InvalidOperationException>(() => sim.Unlock("rpg"));
            Assert.Throws<InvalidOperationException>(() => sim.Unlock("mmo"));
        }
    }
}
