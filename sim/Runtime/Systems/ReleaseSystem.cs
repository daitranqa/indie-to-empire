using System;
using System.Collections.Generic;

namespace IndieToEmpire.Sim
{
    /// <summary>Quality and reviews at release (game-project.md rules 15–24).</summary>
    public static class ReleaseSystem
    {
        /// <summary>Inputs of the quality formula, split out so tests and the UI can show each factor.</summary>
        public sealed class QualityBreakdown
        {
            public double RawQuality;
            public double ComboMult;
            public double FocusMatch;
            public double FocusMult;
            public double BugMult;
            public double RepeatMult;
            public double Quality;
            public ComboRating Combo;
        }

        /// <summary>Computes Q and every factor for a finished project.</summary>
        public static QualityBreakdown ComputeQuality(Simulation sim, Project p)
        {
            Balance b = sim.B;
            Genre genre = sim.Content.Genre(p.GenreId);
            ScaleDef scale = b.Scales[p.ScaleId];
            var r = new QualityBreakdown();

            double weighted = 0;
            for (int s = 0; s < Names.StatCount; s++) weighted += genre.Profile[s] * p.Points[s];
            weighted *= Names.StatCount;
            double difficulty = 1 + (sim.Clock.Year - b.Int("time.startYear")) * b.Num("release.difficultyPerYear");
            r.RawQuality = weighted / (scale.ExpectedPoints * difficulty);

            r.Combo = sim.Content.Topic(p.TopicId).RateWith(p.GenreId);
            r.ComboMult = r.Combo == ComboRating.Great ? b.Num("release.combo.great")
                        : r.Combo == ComboRating.Bad ? b.Num("release.combo.bad")
                        : b.Num("release.combo.neutral");

            double[] avg = p.AverageFocus();
            double distance = 0;
            for (int s = 0; s < Names.StatCount; s++) distance += Math.Abs(avg[s] - genre.Profile[s]);
            r.FocusMatch = Math.Max(0.0, 1 - 0.5 * distance);
            double fMin = b.Num("release.focusMatch.min"), fMax = b.Num("release.focusMatch.max");
            r.FocusMult = fMin + (fMax - fMin) * r.FocusMatch;

            r.BugMult = 1 - b.Num("release.bugPenaltyMax") * Math.Min(1.0, p.Bugs / scale.BugTolerance);

            r.RepeatMult = 1.0;
            List<ReleasedGame> games = sim.Studio.Games;
            int window = b.Int("release.repeatWindow");
            for (int i = games.Count - 1; i >= 0 && i >= games.Count - window; i--)
                if (games[i].GenreId == p.GenreId && games[i].TopicId == p.TopicId) r.RepeatMult = b.Num("release.repeatPenalty");

            double q = r.RawQuality * r.ComboMult * r.FocusMult * r.BugMult * r.RepeatMult;
            r.Quality = Math.Max(0.0, Math.Min(b.Num("release.qualityCap"), q));
            return r;
        }

        /// <summary>Rules 23–24: one score per critic.</summary>
        public static int[] Reviews(Simulation sim, double quality, double[] points)
        {
            Balance b = sim.B;
            double scale = b.Num("release.reviewScale");
            double noise = b.Num("release.critics.noise") * scale;
            double weight = b.Num("release.critics.tasteWeight");
            double total = 0;
            foreach (double v in points) total += v;
            double neutralShare = 1.0 / Names.StatCount;

            var scores = new int[b.CriticTastes.Length];
            for (int c = 0; c < scores.Length; c++)
            {
                double share = total > 0 ? points[(int)b.CriticTastes[c]] / total : neutralShare;
                double raw = scale * quality * (1 + weight * (share - neutralShare));
                if (noise > 0) raw += sim.Rng.Range(-noise, noise);
                scores[c] = (int)Math.Max(1, Math.Min(scale, Math.Round(raw, MidpointRounding.AwayFromZero)));
            }
            return scores;
        }

        /// <summary>Builds the released game record from a finished project.</summary>
        public static ReleasedGame Evaluate(Simulation sim, Project p, IList<Staff> team)
        {
            QualityBreakdown q = ComputeQuality(sim, p);
            int[] reviews = Reviews(sim, q.Quality, p.Points);
            double sum = 0;
            foreach (int r in reviews) sum += r;

            double fansMult = 1.0;
            foreach (Staff s in team) fansMult *= StaffSystem.TraitMult(sim, s, "launchFansMult");

            return new ReleasedGame
            {
                Id = sim.Studio.NextId++,
                GenreId = p.GenreId,
                TopicId = p.TopicId,
                ScaleId = p.ScaleId,
                ReleaseDay = sim.Clock.Day,
                ReleaseYear = sim.Clock.Year,
                Quality = q.Quality,
                Combo = q.Combo,
                Reviews = reviews,
                AverageReview = reviews.Length > 0 ? sum / reviews.Length : 0,
                Points = (double[])p.Points.Clone(),
                BugsAtRelease = p.Bugs,
                LaunchFansMult = fansMult
            };
        }
    }
}
