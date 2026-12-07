using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Числа баланса, нужные формулам экономики. Значения берутся из BalanceConfig
    /// (его собирает Bootstrap), а в тестах задаются прямо.
    /// </summary>
    public sealed class EconomyParameters
    {
        public EconomyParameters(
            float moraleFactorAtZero,
            float moraleFactorAtHundred,
            float ordersPerProductivityPoint,
            int orderPrice,
            int weeklyRent)
        {
            if (moraleFactorAtZero < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(moraleFactorAtZero), "Множитель морали не может быть отрицательным.");
            }

            if (moraleFactorAtHundred < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(moraleFactorAtHundred), "Множитель морали не может быть отрицательным.");
            }

            if (ordersPerProductivityPoint < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(ordersPerProductivityPoint), "Заказы на единицу продуктивности не могут быть отрицательными.");
            }

            if (orderPrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(orderPrice), "Цена заказа не может быть отрицательной.");
            }

            if (weeklyRent < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weeklyRent), "Аренда не может быть отрицательной.");
            }

            MoraleFactorAtZero = moraleFactorAtZero;
            MoraleFactorAtHundred = moraleFactorAtHundred;
            OrdersPerProductivityPoint = ordersPerProductivityPoint;
            OrderPrice = orderPrice;
            WeeklyRent = weeklyRent;
        }

        /// <summary>Множитель продуктивности при морали 0.</summary>
        public float MoraleFactorAtZero { get; }

        /// <summary>Множитель продуктивности при морали 100.</summary>
        public float MoraleFactorAtHundred { get; }

        /// <summary>Сколько заказов в неделю даёт сотрудник с продуктивностью 1.</summary>
        public float OrdersPerProductivityPoint { get; }

        /// <summary>Выручка с одного отгруженного заказа.</summary>
        public int OrderPrice { get; }

        public int WeeklyRent { get; }
    }
}
