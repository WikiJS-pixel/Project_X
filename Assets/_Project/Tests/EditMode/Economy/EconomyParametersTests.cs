using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class EconomyParametersTests
    {
        private const float ValidFactor = 1f;
        private const float ValidOrders = 10f;
        private const int ValidPrice = 100;
        private const int ValidRent = 50;
        private const float NegativeFloat = -1f;
        private const int NegativeInt = -1;

        [Test]
        public void Constructor_WithValidValues_StoresThem()
        {
            var parameters = new EconomyParameters(0.5f, 1f, ValidOrders, ValidPrice, ValidRent);

            Assert.AreEqual(0.5f, parameters.MoraleFactorAtZero);
            Assert.AreEqual(1f, parameters.MoraleFactorAtHundred);
            Assert.AreEqual(ValidOrders, parameters.OrdersPerProductivityPoint);
            Assert.AreEqual(ValidPrice, parameters.OrderPrice);
            Assert.AreEqual(ValidRent, parameters.WeeklyRent);
        }

        [Test]
        public void Constructor_WhenMoraleFactorAtZeroNegative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new EconomyParameters(NegativeFloat, ValidFactor, ValidOrders, ValidPrice, ValidRent));
        }

        [Test]
        public void Constructor_WhenMoraleFactorAtHundredNegative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new EconomyParameters(ValidFactor, NegativeFloat, ValidOrders, ValidPrice, ValidRent));
        }

        [Test]
        public void Constructor_WhenOrdersPerPointNegative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new EconomyParameters(ValidFactor, ValidFactor, NegativeFloat, ValidPrice, ValidRent));
        }

        [Test]
        public void Constructor_WhenPriceNegative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new EconomyParameters(ValidFactor, ValidFactor, ValidOrders, NegativeInt, ValidRent));
        }

        [Test]
        public void Constructor_WhenRentNegative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new EconomyParameters(ValidFactor, ValidFactor, ValidOrders, ValidPrice, NegativeInt));
        }
    }
}
