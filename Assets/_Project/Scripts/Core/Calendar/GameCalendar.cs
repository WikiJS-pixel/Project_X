using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Календарь игры. Хранится только номер недели (с 1), а месяц и этап считаются по нему:
    /// месяц = (неделя - 1) / недель в месяце + 1 (Docs/data-model.md, раздел 5).
    /// Этап компании определяется строго по календарю.
    /// </summary>
    public sealed class GameCalendar
    {
        public const int FirstWeek = 1;
        public const int FirstMonth = 1;
        public const int FirstStage = 1;
        public const int MaxStage = 4;

        public GameCalendar(int weeksPerMonth, int monthsPerStage)
        {
            if (weeksPerMonth < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(weeksPerMonth), "В месяце должна быть хотя бы одна неделя.");
            }

            if (monthsPerStage < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(monthsPerStage), "Этап должен длиться хотя бы один месяц.");
            }

            WeeksPerMonth = weeksPerMonth;
            MonthsPerStage = monthsPerStage;
        }

        public int WeeksPerMonth { get; }

        public int MonthsPerStage { get; }

        public int GetMonth(int week)
        {
            CheckWeek(week);
            return (week - FirstWeek) / WeeksPerMonth + FirstMonth;
        }

        /// <summary>Номер недели внутри месяца: от 1 до WeeksPerMonth.</summary>
        public int GetWeekOfMonth(int week)
        {
            CheckWeek(week);
            return (week - FirstWeek) % WeeksPerMonth + FirstWeek;
        }

        public bool IsFirstWeekOfMonth(int week)
        {
            return GetWeekOfMonth(week) == FirstWeek;
        }

        public bool IsLastWeekOfMonth(int week)
        {
            return GetWeekOfMonth(week) == WeeksPerMonth;
        }

        /// <summary>Этап компании (1–4). После последнего этапа остаётся максимальным.</summary>
        public int GetStage(int week)
        {
            int stage = (GetMonth(week) - FirstMonth) / MonthsPerStage + FirstStage;
            return Math.Min(stage, MaxStage);
        }

        private static void CheckWeek(int week)
        {
            if (week < FirstWeek)
            {
                throw new ArgumentOutOfRangeException(nameof(week), $"Номер недели начинается с {FirstWeek}, получено {week}.");
            }
        }
    }
}
