using System;
using NUnit.Framework;

namespace IndieToEmpire.Sim.Tests
{
    public class GameClockTests
    {
        private static GameClock NewClock(int day = 0) => new GameClock(1984, 30, 12, 7, day);

        [Test]
        public void StartsOnFirstDayOfStartYear()
        {
            var c = NewClock();
            Assert.AreEqual(1984, c.Year);
            Assert.AreEqual(1, c.Month);
            Assert.AreEqual(1, c.DayOfMonth);
            Assert.AreEqual(0, c.Week);
        }

        [Test]
        public void CalendarRollsOver()
        {
            var c = NewClock();
            c.Advance(29);
            Assert.AreEqual(30, c.DayOfMonth);
            c.Advance();
            Assert.AreEqual(2, c.Month);
            Assert.AreEqual(1, c.DayOfMonth);
            c.Advance(330);
            Assert.AreEqual(1985, c.Year);
            Assert.AreEqual(1, c.Month);
        }

        [Test]
        public void IntervalBoundaries()
        {
            var c = NewClock();
            Assert.IsFalse(c.IsNewWeek, "day 0 is not a boundary");
            Assert.IsFalse(c.IsNewMonth);
            c.Advance(7);
            Assert.IsTrue(c.IsNewWeek);
            c.Advance(23);
            Assert.IsTrue(c.IsNewMonth);
            Assert.IsTrue(c.IsIntervalBoundary(30));
            Assert.IsFalse(c.IsIntervalBoundary(7));
        }

        [Test]
        public void RejectsInvalidInput()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameClock(1984, 0, 12, 7));
            Assert.Throws<ArgumentOutOfRangeException>(() => NewClock().Advance(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => NewClock().IsIntervalBoundary(0));
        }

        [Test]
        public void CanStartFromSavedDay()
        {
            var c = NewClock(365);
            Assert.AreEqual(1985, c.Year);
            Assert.AreEqual(1, c.Month);
            Assert.AreEqual(6, c.DayOfMonth);
        }
    }
}
