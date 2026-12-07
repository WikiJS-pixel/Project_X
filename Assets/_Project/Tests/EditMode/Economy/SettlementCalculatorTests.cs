using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class SettlementCalculatorTests
    {
        private const int OrderPrice = 100;
        private const int WeeklyRent = 50;
        private const int WeeksInMonth = 4;

        private SettlementCalculator _calculator;

        [SetUp]
        public void SetUp()
        {
            _calculator = new SettlementCalculator(new EconomyParameters(0.5f, 1f, 10f, OrderPrice, WeeklyRent));
        }

        [Test]
        public void Calculate_RevenueIsMinOfSoldAndShippedTimesPrice()
        {
            MonthSettlement result = _calculator.Calculate(new WeeklyProduction(30f, 12f), 0, WeeksInMonth);

            Assert.AreEqual(12, result.DeliveredOrders);
            Assert.AreEqual(12 * OrderPrice, result.Revenue);
        }

        [Test]
        public void Calculate_WhenShippedMoreThanSold_UsesSold()
        {
            MonthSettlement result = _calculator.Calculate(new WeeklyProduction(5f, 40f), 0, WeeksInMonth);

            Assert.AreEqual(5, result.DeliveredOrders);
            Assert.AreEqual(5 * OrderPrice, result.Revenue);
        }

        [Test]
        public void Calculate_RoundsFractionalOrdersDown()
        {
            MonthSettlement result = _calculator.Calculate(new WeeklyProduction(30.9f, 12.9f), 0, WeeksInMonth);

            Assert.AreEqual(30, result.SoldOrders);
            Assert.AreEqual(12, result.ShippedOrders);
        }

        [Test]
        public void Calculate_WhenNothingShipped_RevenueIsZero()
        {
            MonthSettlement result = _calculator.Calculate(new WeeklyProduction(100f, 0f), 0, WeeksInMonth);

            Assert.AreEqual(0, result.Revenue);
        }

        [Test]
        public void Calculate_RentIsPaidForEveryWeek()
        {
            MonthSettlement result = _calculator.Calculate(new WeeklyProduction(0f, 0f), 0, WeeksInMonth);

            Assert.AreEqual(WeeklyRent * WeeksInMonth, result.Rent);
        }

        [Test]
        public void Calculate_NetIsRevenueMinusSalariesAndRent()
        {
            const int salaries = 500;
            MonthSettlement result = _calculator.Calculate(new WeeklyProduction(20f, 20f), salaries, WeeksInMonth);

            int expected = 20 * OrderPrice - salaries - WeeklyRent * WeeksInMonth;
            Assert.AreEqual(expected, result.Net);
        }

        [Test]
        public void Calculate_NetCanBeNegative()
        {
            const int salaries = 500;
            MonthSettlement result = _calculator.Calculate(new WeeklyProduction(0f, 0f), salaries, WeeksInMonth);

            Assert.Less(result.Net, 0);
        }

        [Test]
        public void Calculate_WhenSalariesNegative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Calculate(new WeeklyProduction(0f, 0f), -1, WeeksInMonth));
        }

        [Test]
        public void Calculate_WhenNoWeeks_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Calculate(new WeeklyProduction(0f, 0f), 0, 0));
        }
    }
}
