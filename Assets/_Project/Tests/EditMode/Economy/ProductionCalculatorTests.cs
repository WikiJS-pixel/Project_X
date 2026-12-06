using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class ProductionCalculatorTests
    {
        private const float OrdersPerPoint = 10f;
        private const float Tolerance = 0.0001f;

        private ProductionCalculator _calculator;

        [SetUp]
        public void SetUp()
        {
            _calculator = new ProductionCalculator(new EconomyParameters(0.5f, 1f, OrdersPerPoint, 100, 50));
        }

        [Test]
        public void CalculateWeek_SumsSalesIntoSold()
        {
            var workers = new[]
            {
                new WorkerOutput(EconomyRole.Sales, 1f),
                new WorkerOutput(EconomyRole.Sales, 0.5f),
            };

            WeeklyProduction result = _calculator.CalculateWeek(workers);

            Assert.AreEqual(1.5f * OrdersPerPoint, result.SoldOrders, Tolerance);
            Assert.AreEqual(0f, result.ShippedOrders, Tolerance);
        }

        [Test]
        public void CalculateWeek_SumsShippingIntoShipped()
        {
            var workers = new[]
            {
                new WorkerOutput(EconomyRole.Shipping, 2f),
                new WorkerOutput(EconomyRole.Shipping, 1f),
            };

            WeeklyProduction result = _calculator.CalculateWeek(workers);

            Assert.AreEqual(3f * OrdersPerPoint, result.ShippedOrders, Tolerance);
            Assert.AreEqual(0f, result.SoldOrders, Tolerance);
        }

        [Test]
        public void CalculateWeek_IgnoresOtherRoles()
        {
            var workers = new[]
            {
                new WorkerOutput(EconomyRole.Morale, 5f),
                new WorkerOutput(EconomyRole.None, 5f),
            };

            WeeklyProduction result = _calculator.CalculateWeek(workers);

            Assert.AreEqual(0f, result.SoldOrders, Tolerance);
            Assert.AreEqual(0f, result.ShippedOrders, Tolerance);
        }

        [Test]
        public void CalculateWeek_WhenNoWorkers_ReturnsZero()
        {
            WeeklyProduction result = _calculator.CalculateWeek(new WorkerOutput[0]);

            Assert.AreEqual(0f, result.SoldOrders, Tolerance);
            Assert.AreEqual(0f, result.ShippedOrders, Tolerance);
        }

        [Test]
        public void CalculateWeek_WhenWorkersNull_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _calculator.CalculateWeek(null));
        }

        [Test]
        public void Plus_AddsBothValues()
        {
            var first = new WeeklyProduction(10f, 4f);
            var second = new WeeklyProduction(5f, 1f);

            WeeklyProduction total = first.Plus(second);

            Assert.AreEqual(15f, total.SoldOrders, Tolerance);
            Assert.AreEqual(5f, total.ShippedOrders, Tolerance);
        }

        [Test]
        public void WorkerOutput_WhenProductivityNegative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new WorkerOutput(EconomyRole.Sales, -1f));
        }
    }
}
