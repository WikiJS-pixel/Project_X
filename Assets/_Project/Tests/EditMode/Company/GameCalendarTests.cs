using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class GameCalendarTests
    {
        private const int WeeksPerMonth = 4;
        private const int MonthsPerStage = 3;

        private GameCalendar _calendar;

        [SetUp]
        public void SetUp()
        {
            _calendar = new GameCalendar(WeeksPerMonth, MonthsPerStage);
        }

        [TestCase(1, 1)]
        [TestCase(4, 1)]
        [TestCase(5, 2)]
        [TestCase(8, 2)]
        [TestCase(9, 3)]
        public void GetMonth_ReturnsMonthByWeek(int week, int expectedMonth)
        {
            Assert.AreEqual(expectedMonth, _calendar.GetMonth(week));
        }

        [TestCase(1, 1)]
        [TestCase(4, 4)]
        [TestCase(5, 1)]
        [TestCase(7, 3)]
        public void GetWeekOfMonth_ReturnsWeekInsideMonth(int week, int expectedWeekOfMonth)
        {
            Assert.AreEqual(expectedWeekOfMonth, _calendar.GetWeekOfMonth(week));
        }

        [Test]
        public void IsFirstWeekOfMonth_OnlyForFirstWeek()
        {
            Assert.IsTrue(_calendar.IsFirstWeekOfMonth(1));
            Assert.IsFalse(_calendar.IsFirstWeekOfMonth(2));
            Assert.IsTrue(_calendar.IsFirstWeekOfMonth(5));
        }

        [Test]
        public void IsLastWeekOfMonth_OnlyForLastWeek()
        {
            Assert.IsFalse(_calendar.IsLastWeekOfMonth(3));
            Assert.IsTrue(_calendar.IsLastWeekOfMonth(4));
            Assert.IsTrue(_calendar.IsLastWeekOfMonth(8));
        }

        [TestCase(1, 1)]
        [TestCase(12, 1)]
        [TestCase(13, 2)]
        [TestCase(25, 3)]
        [TestCase(37, 4)]
        public void GetStage_ChangesEveryMonthsPerStage(int week, int expectedStage)
        {
            Assert.AreEqual(expectedStage, _calendar.GetStage(week));
        }

        [Test]
        public void GetStage_NeverExceedsMaxStage()
        {
            const int veryLateWeek = 1000;

            Assert.AreEqual(GameCalendar.MaxStage, _calendar.GetStage(veryLateWeek));
        }

        [Test]
        public void GetMonth_WhenWeekBeforeFirst_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _calendar.GetMonth(0));
        }

        [Test]
        public void Constructor_WhenWeeksPerMonthIsZero_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameCalendar(0, MonthsPerStage));
        }

        [Test]
        public void Constructor_WhenMonthsPerStageIsZero_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameCalendar(WeeksPerMonth, 0));
        }
    }
}
