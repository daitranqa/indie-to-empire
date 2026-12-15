using System;
using NUnit.Framework;

namespace IndieToEmpire.Sim.Tests
{
    public class Pcg32Tests
    {
        [Test]
        public void MatchesReferenceSequence()
        {
            // Reference output of pcg32-demo: pcg32_srandom_r(&rng, 42u, 54u).
            var rng = new Pcg32(42UL, 54UL);
            uint[] expected = { 0xa15c02b7u, 0x7b47f409u, 0xba1d3330u, 0x83d2f293u, 0xbfa4784bu, 0xcbed606eu };
            foreach (uint e in expected)
                Assert.AreEqual(e, rng.NextUInt());
        }

        [Test]
        public void SameSeedSameSequence()
        {
            var a = new Pcg32(1234UL);
            var b = new Pcg32(1234UL);
            for (int i = 0; i < 1000; i++)
                Assert.AreEqual(a.NextUInt(), b.NextUInt());
        }

        [Test]
        public void RestoreContinuesTheSameSequence()
        {
            var a = new Pcg32(99UL);
            for (int i = 0; i < 10; i++) a.NextUInt();
            var b = Pcg32.Restore(a.State, a.Increment);
            for (int i = 0; i < 100; i++)
                Assert.AreEqual(a.NextUInt(), b.NextUInt());
        }

        [Test]
        public void NextIntStaysInRange()
        {
            var rng = new Pcg32(7UL);
            for (int i = 0; i < 10000; i++)
            {
                int v = rng.NextInt(-3, 5);
                Assert.That(v, Is.InRange(-3, 4));
            }
        }

        [Test]
        public void NextIntRejectsEmptyRange()
        {
            var rng = new Pcg32(7UL);
            Assert.Throws<ArgumentOutOfRangeException>(() => rng.NextInt(5, 5));
        }

        [Test]
        public void NextDoubleIsInUnitInterval()
        {
            var rng = new Pcg32(11UL);
            for (int i = 0; i < 10000; i++)
            {
                double d = rng.NextDouble();
                Assert.That(d, Is.GreaterThanOrEqualTo(0.0).And.LessThan(1.0));
            }
        }

        [Test]
        public void PickWeightedNeverPicksZeroWeight()
        {
            var rng = new Pcg32(5UL);
            double[] weights = { 0, 1, 0, 3 };
            for (int i = 0; i < 5000; i++)
            {
                int idx = rng.PickWeighted(weights);
                Assert.That(idx == 1 || idx == 3);
            }
        }

        [Test]
        public void PickWeightedFollowsWeightsRoughly()
        {
            var rng = new Pcg32(5UL);
            double[] weights = { 1, 3 };
            int ones = 0;
            const int n = 20000;
            for (int i = 0; i < n; i++)
                if (rng.PickWeighted(weights) == 1) ones++;
            Assert.That(ones / (double)n, Is.EqualTo(0.75).Within(0.02));
        }

        [Test]
        public void PickWeightedRejectsBadWeights()
        {
            var rng = new Pcg32(5UL);
            Assert.Throws<ArgumentException>(() => rng.PickWeighted(new double[0]));
            Assert.Throws<ArgumentException>(() => rng.PickWeighted(new double[] { 0, 0 }));
            Assert.Throws<ArgumentException>(() => rng.PickWeighted(new double[] { 1, -1 }));
        }
    }
}
