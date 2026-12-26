using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Цели по месяцам. Позиция в списке — номер месяца: первая запись описывает месяц 1.
    /// Если месяцев в игре больше, чем записей, дальше повторяется последняя: для среза
    /// в конфиге хватит одного месяца, а прогон на 3 месяца всё равно не упадёт.
    /// </summary>
    public sealed class MonthGoalsSchedule
    {
        private readonly MonthGoals[] _months;

        public MonthGoalsSchedule(IReadOnlyList<MonthGoals> months)
        {
            if (months == null)
            {
                throw new ArgumentNullException(nameof(months));
            }

            if (months.Count == 0)
            {
                throw new ArgumentException("Нужны цели хотя бы на первый месяц.", nameof(months));
            }

            _months = new MonthGoals[months.Count];

            for (int i = 0; i < months.Count; i++)
            {
                MonthGoals goals = months[i];
                int month = GameCalendar.FirstMonth + i;

                if (goals.SalesPlan < 0)
                {
                    throw new ArgumentException($"Месяц {month}: план продаж не может быть отрицательным.", nameof(months));
                }

                if (goals.ShipmentPlan < 0)
                {
                    throw new ArgumentException($"Месяц {month}: план отгрузок не может быть отрицательным.", nameof(months));
                }

                if (goals.Budget < 0)
                {
                    throw new ArgumentException($"Месяц {month}: бюджет не может быть отрицательным.", nameof(months));
                }

                _months[i] = goals;
            }
        }

        /// <summary>Сколько месяцев описано явно.</summary>
        public int Count => _months.Length;

        public MonthGoals Get(int month)
        {
            if (month < GameCalendar.FirstMonth)
            {
                throw new ArgumentOutOfRangeException(nameof(month), $"Номер месяца начинается с {GameCalendar.FirstMonth}, получено {month}.");
            }

            int index = Math.Min(month - GameCalendar.FirstMonth, _months.Length - 1);
            return _months[index];
        }
    }
}
