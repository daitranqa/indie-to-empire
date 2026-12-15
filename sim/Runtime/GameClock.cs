using System;

namespace IndieToEmpire.Sim
{
    /// <summary>Tick clock: one tick is one in-game day. Calendar math uses the time.* keys of balance.json.</summary>
    public sealed class GameClock
    {
        /// <summary>First calendar year of the campaign (time.startYear).</summary>
        public int StartYear { get; }

        /// <summary>Days per month (time.daysPerMonth).</summary>
        public int DaysPerMonth { get; }

        /// <summary>Months per year (time.monthsPerYear).</summary>
        public int MonthsPerYear { get; }

        /// <summary>Days per week (time.daysPerWeek).</summary>
        public int DaysPerWeek { get; }

        /// <summary>Days elapsed since the start of the campaign; day 0 is the first day.</summary>
        public int Day { get; private set; }

        /// <summary>Creates a clock at the given day.</summary>
        public GameClock(int startYear, int daysPerMonth, int monthsPerYear, int daysPerWeek, int day = 0)
        {
            if (daysPerMonth < 1) throw new ArgumentOutOfRangeException(nameof(daysPerMonth));
            if (monthsPerYear < 1) throw new ArgumentOutOfRangeException(nameof(monthsPerYear));
            if (daysPerWeek < 1) throw new ArgumentOutOfRangeException(nameof(daysPerWeek));
            if (day < 0) throw new ArgumentOutOfRangeException(nameof(day));
            StartYear = startYear;
            DaysPerMonth = daysPerMonth;
            MonthsPerYear = monthsPerYear;
            DaysPerWeek = daysPerWeek;
            Day = day;
        }

        /// <summary>Days in one in-game year.</summary>
        public int DaysPerYear => DaysPerMonth * MonthsPerYear;

        /// <summary>Current calendar year.</summary>
        public int Year => StartYear + Day / DaysPerYear;

        /// <summary>Current month, 1-based.</summary>
        public int Month => (Day % DaysPerYear) / DaysPerMonth + 1;

        /// <summary>Current day of the month, 1-based.</summary>
        public int DayOfMonth => Day % DaysPerMonth + 1;

        /// <summary>Whole weeks elapsed.</summary>
        public int Week => Day / DaysPerWeek;

        /// <summary>Advances the clock by the given number of days (default 1).</summary>
        public void Advance(int days = 1)
        {
            if (days < 0) throw new ArgumentOutOfRangeException(nameof(days), "The clock never goes backwards.");
            Day += days;
        }

        /// <summary>True when the current day ends an interval of the given length (e.g. payroll every 30 days). Day 0 never does.</summary>
        public bool IsIntervalBoundary(int intervalDays)
        {
            if (intervalDays < 1) throw new ArgumentOutOfRangeException(nameof(intervalDays));
            return Day > 0 && Day % intervalDays == 0;
        }

        /// <summary>True on the first day of a new week, after day 0.</summary>
        public bool IsNewWeek => IsIntervalBoundary(DaysPerWeek);

        /// <summary>True on the first day of a new month, after day 0.</summary>
        public bool IsNewMonth => IsIntervalBoundary(DaysPerMonth);
    }
}
