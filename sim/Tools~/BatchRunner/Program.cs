using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using IndieToEmpire.Sim;

namespace IndieToEmpire.BatchRunner
{
    /// <summary>
    /// Plays many campaigns with scripted bots and prints aggregate numbers as Markdown (docs/balance reports).
    /// Usage: dotnet run -c Release -- [--runs 200] [--years 10]
    /// </summary>
    public static class Program
    {
        private static readonly int[] Checkpoints = { 1, 3, 5, 10, 20 };

        private sealed class RunResult
        {
            public bool Bankrupt;
            public int BankruptYear;
            public readonly Dictionary<int, double> MoneyAtYear = new Dictionary<int, double>();
            public int Games;
            public double AvgReview;
            public double GreatShare;
            public double Fans;
            public int Staff;
            public int Burnouts;
            public int Quits;
            public double FirstGameReview;
        }

        public static int Main(string[] args)
        {
            int runs = IntArg(args, "--runs", 200);
            int years = IntArg(args, "--years", 10);
            ContentDb content = LoadContent();
            int daysPerYear = content.Balance.Int("time.daysPerMonth") * content.Balance.Int("time.monthsPerYear");
            double secondsPerDay = content.Balance.Num("time.secondsPerDay");

            var sb = new StringBuilder();
            sb.AppendLine($"# Batch run — {runs} campaigns × {years} years per strategy");
            sb.AppendLine();
            sb.AppendLine($"Real time per in-game year at 1x speed: {daysPerYear * secondsPerDay / 60:F0} min. Bots answer every event with the first choice (random bot: random choice).");
            sb.AppendLine();

            var all = new Dictionary<Strategy, List<RunResult>>();
            foreach (Strategy strategy in new[] { Strategy.Steady, Strategy.SteadyWithAds, Strategy.Random })
            {
                var results = new List<RunResult>();
                for (int i = 0; i < runs; i++) results.Add(Play(content, strategy, (ulong)(1000 + i), years, daysPerYear));
                all[strategy] = results;
            }

            sb.AppendLine("| Metric | Steady | Steady + ads | Random |");
            sb.AppendLine("| --- | --- | --- | --- |");
            Row(sb, all, "Bankrupt", r => r.Bankrupt ? 1 : 0, Pct);
            Row(sb, all, "Median bankrupt year (if bankrupt)", r => r.Bankrupt ? r.BankruptYear : double.NaN, v => v.ToString("F0"), median: true);
            foreach (int y in Checkpoints)
                if (y <= years)
                    Row(sb, all, $"Money year {y} (p10 / p50 / p90)", r => r.MoneyAtYear.TryGetValue(y, out double m) ? m : double.NaN, null, spread: true);
            Row(sb, all, "Games released", r => r.Games, v => v.ToString("F1"));
            Row(sb, all, "Games per year", r => r.Games / (double)years, v => v.ToString("F2"));
            Row(sb, all, "First game review", r => r.FirstGameReview, v => v.ToString("F2"));
            Row(sb, all, "Average review", r => r.AvgReview, v => v.ToString("F2"));
            Row(sb, all, "Share of great combos", r => r.GreatShare, Pct);
            Row(sb, all, "Fans at end (median)", r => r.Fans, v => v.ToString("N0"), median: true);
            Row(sb, all, "Staff at end", r => r.Staff, v => v.ToString("F1"));
            Row(sb, all, "Burnouts per campaign", r => r.Burnouts, v => v.ToString("F2"));
            Row(sb, all, "Quits per campaign", r => r.Quits, v => v.ToString("F2"));

            int check = Math.Min(5, years);
            double steady = Median(all[Strategy.Steady], r => r.MoneyAtYear.TryGetValue(check, out double m) ? m : double.NaN);
            double ads = Median(all[Strategy.SteadyWithAds], r => r.MoneyAtYear.TryGetValue(check, out double m) ? m : double.NaN);
            sb.AppendLine();
            sb.AppendLine($"Ads uplift on median money at year {check}: {(steady != 0 ? (ads / steady - 1) * 100 : double.NaN):F0}% (target 20–30%).");

            Console.WriteLine(sb.ToString());
            return 0;
        }

        private static RunResult Play(ContentDb content, Strategy strategy, ulong seed, int years, int daysPerYear)
        {
            var sim = new Simulation(content, seed);
            var bot = new Bot(sim, strategy, seed);
            var result = new RunResult();
            int endDay = years * daysPerYear;
            var burntSeen = new HashSet<int>();
            var everHired = new HashSet<int>();

            for (int guard = 0; sim.Clock.Day < endDay && guard < endDay * 4; guard++)
            {
                bot.Act();
                bool advanced = sim.Tick();
                foreach (Staff s in sim.Studio.Staff)
                {
                    everHired.Add(s.Id);
                    if (s.IsBurntOut && burntSeen.Add(s.Id * 100000 + s.BurnoutUntilDay)) result.Burnouts++;
                }
                if (sim.Studio.GameOver)
                {
                    result.Bankrupt = true;
                    result.BankruptYear = sim.Clock.Day / daysPerYear + 1;
                    break;
                }
                if (advanced && sim.Clock.Day % daysPerYear == 0) result.MoneyAtYear[sim.Clock.Day / daysPerYear] = sim.Studio.Money;
            }

            List<ReleasedGame> games = sim.Studio.Games;
            result.Games = games.Count;
            double sum = 0;
            int great = 0;
            foreach (ReleasedGame g in games)
            {
                sum += g.AverageReview;
                if (g.Combo == ComboRating.Great) great++;
            }
            result.AvgReview = games.Count > 0 ? sum / games.Count : double.NaN;
            result.FirstGameReview = games.Count > 0 ? games[0].AverageReview : double.NaN;
            result.GreatShare = games.Count > 0 ? great / (double)games.Count : double.NaN;
            result.Fans = sim.Studio.Fans;
            result.Staff = sim.Studio.Staff.Count;
            int stillHere = 0;
            foreach (Staff s in sim.Studio.Staff) if (everHired.Contains(s.Id)) stillHere++;
            result.Quits = everHired.Count - stillHere;
            return result;
        }

        private static void Row(StringBuilder sb, Dictionary<Strategy, List<RunResult>> all, string name, Func<RunResult, double> metric,
                                Func<double, string> format, bool median = false, bool spread = false)
        {
            sb.Append("| ").Append(name);
            foreach (Strategy s in new[] { Strategy.Steady, Strategy.SteadyWithAds, Strategy.Random })
            {
                List<double> values = Values(all[s], metric);
                string cell;
                if (values.Count == 0) cell = "—";
                else if (spread) cell = $"{Percentile(values, 0.1):N0} / {Percentile(values, 0.5):N0} / {Percentile(values, 0.9):N0}";
                else if (median) cell = format(Percentile(values, 0.5));
                else cell = format(Mean(values));
                sb.Append(" | ").Append(cell);
            }
            sb.AppendLine(" |");
        }

        private static List<double> Values(List<RunResult> results, Func<RunResult, double> metric)
        {
            var list = new List<double>();
            foreach (RunResult r in results)
            {
                double v = metric(r);
                if (!double.IsNaN(v)) list.Add(v);
            }
            list.Sort();
            return list;
        }

        private static double Median(List<RunResult> results, Func<RunResult, double> metric)
        {
            List<double> v = Values(results, metric);
            return v.Count > 0 ? Percentile(v, 0.5) : double.NaN;
        }

        private static double Mean(List<double> v)
        {
            double s = 0;
            foreach (double x in v) s += x;
            return s / v.Count;
        }

        private static double Percentile(List<double> sorted, double p)
        {
            int i = (int)Math.Round(p * (sorted.Count - 1));
            return sorted[Math.Max(0, Math.Min(sorted.Count - 1, i))];
        }

        private static string Pct(double v) => (v * 100).ToString("F0", CultureInfo.InvariantCulture) + "%";

        private static int IntArg(string[] args, string name, int fallback)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int v) ? v : fallback;
        }

        private static ContentDb LoadContent()
        {
            var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "content", "balance.json"))) dir = dir.Parent;
            if (dir == null) throw new InvalidOperationException("Run from inside the repo: content/balance.json not found.");
            string Read(string f) => File.ReadAllText(Path.Combine(dir.FullName, "content", f));
            return ContentDb.FromJson(Read("genres.json"), Read("topics.json"), Read("traits.json"), Read("events.json"), Read("balance.json"));
        }
    }
}
