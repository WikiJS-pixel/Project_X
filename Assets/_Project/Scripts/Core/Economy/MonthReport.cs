namespace MonstrInvest.Core
{
    /// <summary>
    /// Готовый отчёт месяца: план против факта, деньги и метрики на момент закрытия.
    /// Экран отчёта берёт отсюда всё, кроме цепочек причин (они придут из F5).
    /// </summary>
    public readonly struct MonthReport
    {
        public MonthReport(
            int month,
            int salesPlan,
            int shipmentPlan,
            MonthSettlement settlement,
            int cashBefore,
            int cashAfter,
            int morale,
            int reputation,
            int bossTrust,
            int negativeMonthsInRow)
        {
            Month = month;
            SalesPlan = salesPlan;
            ShipmentPlan = shipmentPlan;
            Settlement = settlement;
            CashBefore = cashBefore;
            CashAfter = cashAfter;
            Morale = morale;
            Reputation = reputation;
            BossTrust = bossTrust;
            NegativeMonthsInRow = negativeMonthsInRow;
        }

        public int Month { get; }

        public int SalesPlan { get; }

        public int ShipmentPlan { get; }

        /// <summary>Расчёт месяца: заказы, выручка, зарплаты, аренда.</summary>
        public MonthSettlement Settlement { get; }

        /// <summary>Касса до расчёта месяца: события и бюджет в ней уже учтены.</summary>
        public int CashBefore { get; }

        public int CashAfter { get; }

        public int Morale { get; }

        public int Reputation { get; }

        public int BossTrust { get; }

        /// <summary>Сколько отчётов подряд закрылись с минусовой кассой, включая этот.</summary>
        public int NegativeMonthsInRow { get; }

        public bool SalesPlanDone => Settlement.SoldOrders >= SalesPlan;

        public bool ShipmentPlanDone => Settlement.ShippedOrders >= ShipmentPlan;

        /// <summary>Главная цель среза: закрыть месяц без минуса.</summary>
        public bool CashInMinus => CashAfter < 0;
    }
}
