using NUnit.Framework;

namespace IndieToEmpire.Sim.Tests
{
    public class FounderTests
    {
        [Test]
        public void FoundersJoinForFree()
        {
            Simulation sim = TestContent.NewSim();
            double money = sim.Studio.Money;
            var founders = sim.AddFounders();
            Assert.AreEqual(2, founders.Count);
            Assert.AreEqual(2, sim.Studio.Staff.Count);
            Assert.AreEqual(money, sim.Studio.Money, 1e-9, "no hire fee for founders");
            Assert.AreEqual(3, sim.Studio.Candidates.Count, "the hiring board is untouched");
        }

        [Test]
        public void FoundersRespectTheOfficeLimit()
        {
            Simulation sim = TestContent.NewSim();
            sim.B.Override("staff.hiring.foundersAtStart", 10);
            sim.AddFounders();
            Assert.AreEqual(4, sim.Studio.Staff.Count);
        }
    }
}
