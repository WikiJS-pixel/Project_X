using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Условия поражения (GDD, раздел 10): касса ниже нуля в нескольких месячных отчётах
    /// подряд или доверие босса = 0. Чистая функция: решает по состоянию, ничего не меняет.
    /// </summary>
    public static class DefeatRules
    {
        /// <summary>Сколько минусовых отчётов подряд означают поражение. Переедет в BalanceConfig (DefeatNegativeMonths).</summary>
        public const int DefaultNegativeMonthsLimit = 2;

        /// <summary>
        /// Если сработали оба условия сразу, возвращает BossTrustLost: «тебя уволили»
        /// игроку понятнее, чем арифметика кассы.
        /// </summary>
        public static DefeatReason Evaluate(CompanyState state, int negativeMonthsLimit = DefaultNegativeMonthsLimit)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (negativeMonthsLimit < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(negativeMonthsLimit), "Минусовых месяцев до поражения должно быть хотя бы один.");
            }

            if (state.BossTrust <= CompanyService.MinMetric)
            {
                return DefeatReason.BossTrustLost;
            }

            if (state.NegativeMonthsInRow >= negativeMonthsLimit)
            {
                return DefeatReason.NegativeCashMonths;
            }

            return DefeatReason.None;
        }
    }
}
