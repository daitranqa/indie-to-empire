using System;

namespace IndieToEmpire.Sim
{
    /// <summary>Weekly sales of released games (game-project.md rules 25–28).</summary>
    public static class SalesSystem
    {
        /// <summary>Units sold in the first week.</summary>
        public static double FirstWeekUnits(Simulation sim, ReleasedGame g)
        {
            Balance b = sim.B;
            ScaleDef scale = b.Scales[g.ScaleId];
            Genre genre = sim.Content.Genre(g.GenreId);
            double reviewFactor = Math.Pow(g.AverageReview / b.Num("release.reviewScale"), b.Num("sales.reviewExponent"));
            return sim.Studio.Fans * b.Num("sales.fanBuyRate")
                   + b.Num("sales.marketBaseUnits") * scale.MarketMult * genre.MarketMult * reviewFactor;
        }

        /// <summary>Runs one week of sales for every game on the market.</summary>
        public static void WeeklyTick(Simulation sim)
        {
            Balance b = sim.B;
            foreach (ReleasedGame g in sim.Studio.Games)
            {
                if (!g.OnMarket) continue;
                bool firstWeek = g.WeeksOnMarket == 0;
                double units = firstWeek ? FirstWeekUnits(sim, g) : g.LastWeekUnits * b.Num("sales.weeklyDecay");

                if (!firstWeek && units < b.Num("sales.minWeeklyUnits"))
                {
                    g.OnMarket = false;
                    continue;
                }

                double revenue = units * b.Scales[g.ScaleId].Price;
                if (firstWeek && g.LaunchBoost) revenue *= b.Num("ads.launchBoostMult");

                double fans = g.AverageReview >= b.Num("sales.fanGainReviewThreshold") ? units * b.Num("sales.fanGainPerUnit") : 0;
                if (firstWeek) fans *= g.LaunchFansMult;

                g.LastWeekUnits = units;
                g.TotalUnits += units;
                g.Revenue += revenue;
                g.WeeksOnMarket++;
                sim.Studio.Money += revenue;
                sim.Studio.Fans += fans;

                if (g.WeeksOnMarket >= b.Int("sales.weeksOnMarketMax")) g.OnMarket = false;
            }
        }
    }
}
