using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// ВРЕМЕННО: числа экономики для прототипа (Р-23). Подобраны на глаз под зарплаты 600–1000 монет.
    /// Переезжают в BalanceConfig, после этого класс удаляем.
    /// </summary>
    public static class PrototypeBalance
    {
        public const int WeeksPerMonth = 4;
        public const int MonthsPerStage = 3;

        public const int StartCash = 1000;
        public const int StartMorale = 50;
        public const int StartReputation = 50;
        public const int StartBossTrust = 50;

        private const float MoraleFactorAtZero = 0.5f;
        private const float MoraleFactorAtHundred = 1f;
        private const float OrdersPerProductivityPoint = 10f;
        private const int OrderPrice = 150;
        private const int WeeklyRent = 100;

        private const int SalesPlan = 20;
        private const int ShipmentPlan = 15;
        private const int MonthBudget = 1500;

        public static EconomyParameters CreateEconomyParameters()
        {
            return new EconomyParameters(
                MoraleFactorAtZero, MoraleFactorAtHundred, OrdersPerProductivityPoint, OrderPrice, WeeklyRent);
        }

        public static MonthGoalsSchedule CreateMonthGoals()
        {
            return new MonthGoalsSchedule(new[] { new MonthGoals(SalesPlan, ShipmentPlan, MonthBudget) });
        }
    }
}
