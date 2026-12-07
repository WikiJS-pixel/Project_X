using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Расчёт месяца: Выручка = min(Продано, Отгружено) × Цена (GDD, раздел 10).
    /// Отличный Sales при слабом складе не спасёт, и наоборот.
    /// </summary>
    public sealed class SettlementCalculator
    {
        private readonly EconomyParameters _parameters;

        public SettlementCalculator(EconomyParameters parameters)
        {
            _parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
        }

        /// <param name="production">Накопленный за месяц выпуск.</param>
        /// <param name="salaries">Сумма зарплат за месяц.</param>
        /// <param name="weeksInMonth">Недель в месяце: аренда платится за каждую.</param>
        public MonthSettlement Calculate(WeeklyProduction production, int salaries, int weeksInMonth)
        {
            if (salaries < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(salaries), "Зарплаты не могут быть отрицательными.");
            }

            if (weeksInMonth < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(weeksInMonth), "В месяце должна быть хотя бы одна неделя.");
            }

            int sold = ToWholeOrders(production.SoldOrders);
            int shipped = ToWholeOrders(production.ShippedOrders);
            int delivered = Math.Min(sold, shipped);

            int revenue = ClampToInt((long)delivered * _parameters.OrderPrice);
            int rent = ClampToInt((long)_parameters.WeeklyRent * weeksInMonth);

            return new MonthSettlement(sold, shipped, delivered, revenue, salaries, rent);
        }

        // Неполный заказ не считается: округляем вниз.
        private static int ToWholeOrders(float orders)
        {
            return ClampToInt((long)Math.Floor(Math.Max(0f, orders)));
        }

        private static int ClampToInt(long value)
        {
            return (int)Math.Clamp(value, int.MinValue, int.MaxValue);
        }
    }
}
