using System.Collections.Generic;
using NUnit.Framework;

namespace IndieToEmpire.Sim.Tests
{
    public class StaffFormulaTests
    {
        [Test]
        public void PointsMatchSpecFormula()
        {
            Simulation sim = TestContent.QuietSim();
            Staff s = TestContent.AddStaff(sim, 40, 20, 10, 30, 10);
            Project p = TestContent.BareProject(sim, "action", "space"); // focus .5/.3/.05/.15
            var team = new List<Staff> { s };
            // gameplay base = .5*40 + .5*30 = 35 -> 35 * .5 * .05 = 0.875
            Assert.AreEqual(0.875, StaffSystem.PointsBeforeVariance(sim, s, p, Stat.Gameplay, team), 1e-9);
            // visuals base = .8*20 + .2*40 = 24 -> 24 * .3 * .05 = 0.36
            Assert.AreEqual(0.36, StaffSystem.PointsBeforeVariance(sim, s, p, Stat.Visuals, team), 1e-9);
        }

        [Test]
        public void EnergyTraitsCrunchAndDreamScalePoints()
        {
            Simulation sim = TestContent.QuietSim();
            Staff s = TestContent.AddStaff(sim, 40, 20, 10, 30, 10);
            Project p = TestContent.BareProject(sim, "action", "space");
            var team = new List<Staff> { s };

            s.Energy = 50; // factor .5 + .5 * .5 = .75
            Assert.AreEqual(0.875 * 0.75, StaffSystem.PointsBeforeVariance(sim, s, p, Stat.Gameplay, team), 1e-9);

            s.Energy = 100;
            s.TraitIds.Add("perfectionist"); // pointsMult .9
            Assert.AreEqual(0.875 * 0.9, StaffSystem.PointsBeforeVariance(sim, s, p, Stat.Gameplay, team), 1e-9);

            s.TraitIds.Clear();
            p.Crunch = true; // 1.3
            Assert.AreEqual(0.875 * 1.3, StaffSystem.PointsBeforeVariance(sim, s, p, Stat.Gameplay, team), 1e-9);

            p.Crunch = false;
            s.DreamGenreId = "action"; // 1.15
            Assert.AreEqual(0.875 * 1.15, StaffSystem.PointsBeforeVariance(sim, s, p, Stat.Gameplay, team), 1e-9);
        }

        [Test]
        public void RelationshipsScalePoints()
        {
            Simulation sim = TestContent.QuietSim();
            Staff a = TestContent.AddStaff(sim, 40, 20, 10, 30, 10);
            Staff b = TestContent.AddStaff(sim, 40, 20, 10, 30, 10);
            Project p = TestContent.BareProject(sim, "action", "space");
            StaffSystem.AddRelationship(sim, a, b, 50); // 1 + .2 * 50/100 = 1.1
            var team = new List<Staff> { a, b };
            Assert.AreEqual(0.875 * 1.1, StaffSystem.PointsBeforeVariance(sim, a, p, Stat.Gameplay, team), 1e-9);
            Assert.AreEqual(50, b.RelationshipWith(a.Id), 1e-9);
        }

        [Test]
        public void WorkDayDrainsEnergyAndMakesBugsAndResearch()
        {
            Simulation sim = TestContent.QuietSim();
            Staff s = TestContent.AddStaff(sim, 40, 20, 10, 30, 10);
            Project p = TestContent.BareProject(sim, "action", "space");
            StaffSystem.WorkDay(sim, p, new List<Staff> { s });
            Assert.AreEqual(99.4, s.Energy, 1e-9);
            Assert.AreEqual(0.25 * (1 - 40 * 0.005), p.Bugs, 1e-9);
            Assert.AreEqual(0.2, sim.Studio.Research, 1e-9);
            Assert.AreEqual(0.875 + 0.36, p.Points[0] + p.Points[1], 1e-9);
        }

        [Test]
        public void PolishFixesBugs()
        {
            Simulation sim = TestContent.QuietSim();
            Staff s = TestContent.AddStaff(sim, 50, 20, 10, 30, 10);
            Project p = TestContent.BareProject(sim, "action", "space");
            p.Phase = Phase.Polish;
            p.Bugs = 5;
            StaffSystem.WorkDay(sim, p, new List<Staff> { s });
            Assert.AreEqual(5 - (0.3 + 50 * 0.01), p.Bugs, 1e-9);
        }

        [Test]
        public void BurnoutRemovesStaffFromProject()
        {
            Simulation sim = TestContent.QuietSim();
            Staff s = TestContent.AddStaff(sim, 40, 20, 10, 30, 10);
            Project p = TestContent.BareProject(sim, "action", "space");
            p.TeamIds.Add(s.Id);
            s.ProjectId = p.Id;
            s.Energy = 0.5;
            StaffSystem.WorkDay(sim, p, new List<Staff> { s });
            Assert.IsTrue(s.IsBurntOut);
            Assert.AreEqual(-1, s.ProjectId);
            Assert.IsFalse(p.TeamIds.Contains(s.Id));
            Assert.AreEqual(14, s.BurnoutUntilDay);
            Assert.AreEqual(40, s.Loyalty, 1e-9);
        }

        [Test]
        public void LevelUpAddsSkillPoints()
        {
            Simulation sim = TestContent.QuietSim();
            Staff s = TestContent.AddStaff(sim, 40, 20, 10, 30, 10, Role.Artist);
            double before = 0;
            foreach (double v in s.Skills) before += v;
            StaffSystem.GainXp(sim, s, 60);
            double after = 0;
            foreach (double v in s.Skills) after += v;
            Assert.AreEqual(2, s.Level);
            Assert.AreEqual(4.0, after - before, 1e-9);
            Assert.AreEqual(20 + 2.4, s.Get(Skill.Art), 1e-9);
        }

        [Test]
        public void TogetherDaysBuildRelationships()
        {
            Simulation sim = TestContent.QuietSim();
            Staff a = TestContent.AddStaff(sim, 10, 10, 10, 10, 10);
            Staff b = TestContent.AddStaff(sim, 10, 10, 10, 10, 10);
            b.TraitIds.Add("team_player"); // relationshipGainMult 2
            StaffSystem.UpdateRelationships(sim, new List<Staff> { a, b });
            Assert.AreEqual(1.0, a.RelationshipWith(b.Id), 1e-9);
        }
    }

    public class ReleaseFormulaTests
    {
        private static Project PuzzleRobots(Simulation sim)
        {
            Project p = TestContent.BareProject(sim, "puzzle", "robots"); // great combo
            p.Points[0] = 60; p.Points[1] = 20; p.Points[2] = 5; p.Points[3] = 15;
            return p;
        }

        [Test]
        public void QualityMatchesSpec()
        {
            Simulation sim = TestContent.QuietSim();
            ReleaseSystem.QualityBreakdown q = ReleaseSystem.ComputeQuality(sim, PuzzleRobots(sim));
            // weighted = 4 * (.6*60 + .2*20 + .05*5 + .15*15) = 170; raw = 170 / 400 = .425
            Assert.AreEqual(0.425, q.RawQuality, 1e-9);
            Assert.AreEqual(1.25, q.ComboMult, 1e-9);
            Assert.AreEqual(1.15, q.FocusMult, 1e-9);
            Assert.AreEqual(0.425 * 1.25 * 1.15, q.Quality, 1e-9);
        }

        [Test]
        public void BugsFocusAndRepetitionLowerQuality()
        {
            Simulation sim = TestContent.QuietSim();
            Project p = PuzzleRobots(sim);
            p.Bugs = 15; // 1 - .5 * 15/30 = .75
            p.Focus = new[] { 0.25, 0.25, 0.25, 0.25 }; // distance .7 -> match .65 -> .85 + .3 * .65
            sim.Studio.Games.Add(new ReleasedGame { GenreId = "puzzle", TopicId = "robots", ScaleId = "small" });
            ReleaseSystem.QualityBreakdown q = ReleaseSystem.ComputeQuality(sim, p);
            Assert.AreEqual(0.75, q.BugMult, 1e-9);
            Assert.AreEqual(0.65, q.FocusMatch, 1e-9);
            Assert.AreEqual(1.045, q.FocusMult, 1e-9);
            Assert.AreEqual(0.85, q.RepeatMult, 1e-9);
        }

        [Test]
        public void QualityIsCapped()
        {
            Simulation sim = TestContent.QuietSim();
            Project p = PuzzleRobots(sim);
            for (int s = 0; s < 4; s++) p.Points[s] *= 100;
            Assert.AreEqual(1.2, ReleaseSystem.ComputeQuality(sim, p).Quality, 1e-9);
        }

        [Test]
        public void ReviewsFollowCriticTastes()
        {
            Simulation sim = TestContent.QuietSim();
            CollectionAssert.AreEqual(new[] { 6, 6, 6, 6 }, ReleaseSystem.Reviews(sim, 0.6, new double[] { 10, 10, 10, 10 }));
            // gameplay critic: 6 * (1 + .8 * .75) = 9.6 -> 10; others: 6 * (1 - .2) = 4.8 -> 5
            CollectionAssert.AreEqual(new[] { 10, 5, 5, 5 }, ReleaseSystem.Reviews(sim, 0.6, new double[] { 40, 0, 0, 0 }));
            CollectionAssert.AreEqual(new[] { 1, 1, 1, 1 }, ReleaseSystem.Reviews(sim, 0.0, new double[] { 10, 10, 10, 10 }));
        }
    }

    public class SalesFormulaTests
    {
        [Test]
        public void FirstWeekDecayAndLeavingTheMarket()
        {
            Simulation sim = TestContent.QuietSim();
            var g = new ReleasedGame { GenreId = "puzzle", TopicId = "robots", ScaleId = "small", AverageReview = 5 };
            sim.Studio.Games.Add(g);
            double money = sim.Studio.Money;

            // 800 * 1.0 * 0.9 * (5/10)^2 = 180 units at $20
            SalesSystem.WeeklyTick(sim);
            Assert.AreEqual(180, g.LastWeekUnits, 1e-9);
            Assert.AreEqual(money + 3600, sim.Studio.Money, 1e-6);
            Assert.AreEqual(0, sim.Studio.Fans, 1e-9, "review below the fan threshold");

            SalesSystem.WeeklyTick(sim);
            Assert.AreEqual(180 * 0.82, g.LastWeekUnits, 1e-9);

            for (int i = 0; i < 10; i++) SalesSystem.WeeklyTick(sim);
            Assert.IsFalse(g.OnMarket);
            Assert.AreEqual(7, g.WeeksOnMarket, "180 * .82^7 < 50");
        }

        [Test]
        public void LaunchBoostAndFans()
        {
            Simulation sim = TestContent.QuietSim();
            var g = new ReleasedGame { GenreId = "puzzle", TopicId = "robots", ScaleId = "small", AverageReview = 8, LaunchBoost = true, LaunchFansMult = 1.3 };
            sim.Studio.Games.Add(g);
            double money = sim.Studio.Money;
            SalesSystem.WeeklyTick(sim);
            double units = 800 * 0.9 * 0.64; // 460.8
            Assert.AreEqual(units, g.LastWeekUnits, 1e-9);
            Assert.AreEqual(money + units * 20 * 2, sim.Studio.Money, 1e-6);
            Assert.AreEqual(units * 0.2 * 1.3, sim.Studio.Fans, 1e-9);
        }
    }
}
