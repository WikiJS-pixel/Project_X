using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Что босс требует и что даёт на месяц: планы и бюджет. Это числа баланса, они переедут
    /// в BalanceConfig, поэтому поля публичные — иначе Unity не сериализует их в ассете.
    /// Менять во время игры нечего: расписание читается, а не правится.
    /// </summary>
    [Serializable]
    public struct MonthGoals
    {
        /// <summary>Сколько заказов нужно продать за месяц.</summary>
        public int SalesPlan;

        /// <summary>Сколько заказов нужно отгрузить за месяц.</summary>
        public int ShipmentPlan;

        /// <summary>
        /// Сколько денег босс выделяет на месяц. Начисляется в кассу в начале месяца,
        /// поверх того, что осталось с прошлого.
        /// </summary>
        public int Budget;

        public MonthGoals(int salesPlan, int shipmentPlan, int budget)
        {
            SalesPlan = salesPlan;
            ShipmentPlan = shipmentPlan;
            Budget = budget;
        }
    }
}
