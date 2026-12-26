using System;
using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class MonthGoalsScheduleTests
    {
        private static MonthGoalsSchedule Create(params MonthGoals[] months)
        {
            return new MonthGoalsSchedule(months);
        }

        [Test]
        public void Get_FirstMonth_ReturnsFirstEntry()
        {
            MonthGoalsSchedule schedule = Create(new MonthGoals(10, 12, 1000), new MonthGoals(20, 22, 500));

            MonthGoals goals = schedule.Get(GameCalendar.FirstMonth);

            Assert.AreEqual(10, goals.SalesPlan);
            Assert.AreEqual(12, goals.ShipmentPlan);
            Assert.AreEqual(1000, goals.Budget);
        }

        [Test]
        public void Get_SecondMonth_ReturnsSecondEntry()
        {
            MonthGoalsSchedule schedule = Create(new MonthGoals(10, 12, 1000), new MonthGoals(20, 22, 500));

            Assert.AreEqual(20, schedule.Get(2).SalesPlan);
        }

        [Test]
        public void Get_BeyondSchedule_RepeatsLastEntry()
        {
            MonthGoalsSchedule schedule = Create(new MonthGoals(10, 12, 1000), new MonthGoals(20, 22, 500));

            Assert.AreEqual(20, schedule.Get(7).SalesPlan);
            Assert.AreEqual(500, schedule.Get(7).Budget);
        }

        [Test]
        public void Get_MonthBelowFirst_Throws()
        {
            MonthGoalsSchedule schedule = Create(new MonthGoals(10, 12, 1000));

            Assert.Throws<ArgumentOutOfRangeException>(() => schedule.Get(0));
        }

        [Test]
        public void Constructor_EmptySchedule_Throws()
        {
            Assert.Throws<ArgumentException>(() => new MonthGoalsSchedule(new List<MonthGoals>()));
        }

        [Test]
        public void Constructor_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new MonthGoalsSchedule(null));
        }

        [Test]
        public void Constructor_NegativeSalesPlan_Throws()
        {
            Assert.Throws<ArgumentException>(() => Create(new MonthGoals(-1, 0, 0)));
        }

        [Test]
        public void Constructor_NegativeShipmentPlan_Throws()
        {
            Assert.Throws<ArgumentException>(() => Create(new MonthGoals(0, -1, 0)));
        }

        [Test]
        public void Constructor_NegativeBudget_Throws()
        {
            Assert.Throws<ArgumentException>(() => Create(new MonthGoals(0, 0, -1)));
        }

        [Test]
        public void Constructor_CopiesSource_LaterChangesIgnored()
        {
            var source = new List<MonthGoals> { new MonthGoals(10, 10, 100) };
            MonthGoalsSchedule schedule = new MonthGoalsSchedule(source);

            source[0] = new MonthGoals(999, 999, 999);

            Assert.AreEqual(10, schedule.Get(GameCalendar.FirstMonth).SalesPlan);
        }
    }
}
