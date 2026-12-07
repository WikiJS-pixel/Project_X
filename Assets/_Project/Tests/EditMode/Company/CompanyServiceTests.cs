using System;
using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class CompanyServiceTests
    {
        private const int WeeksPerMonth = 4;
        private const int MonthsPerStage = 3;
        private const int StartCash = 1000;
        private const int StartMorale = 50;
        private const int StartReputation = 40;
        private const int StartBossTrust = 60;
        private const int BigDelta = 500;
        private const string FlagId = "flag_test";
        private const string EventId = "event_test";
        private const int CooldownWeeks = 3;

        private CompanyService _company;

        [SetUp]
        public void SetUp()
        {
            _company = CompanyService.CreateNew(
                new GameCalendar(WeeksPerMonth, MonthsPerStage),
                StartCash,
                StartMorale,
                StartReputation,
                StartBossTrust);
        }

        private void EndWeeks(int count)
        {
            for (int i = 0; i < count; i++)
            {
                _company.EndWeek();
            }
        }

        [Test]
        public void CreateNew_SetsStartValuesAndFirstWeek()
        {
            Assert.AreEqual(GameCalendar.FirstWeek, _company.State.Week);
            Assert.AreEqual(GameCalendar.FirstStage, _company.State.Stage);
            Assert.AreEqual(StartCash, _company.Get(MetricType.Cash));
            Assert.AreEqual(StartMorale, _company.Get(MetricType.Morale));
            Assert.AreEqual(StartReputation, _company.Get(MetricType.Reputation));
            Assert.AreEqual(StartBossTrust, _company.Get(MetricType.BossTrust));
        }

        [Test]
        public void CreateNew_ClampsStartMetricsToRange()
        {
            CompanyService company = CompanyService.CreateNew(
                new GameCalendar(WeeksPerMonth, MonthsPerStage),
                StartCash,
                CompanyService.MaxMetric + BigDelta,
                CompanyService.MinMetric - BigDelta,
                StartBossTrust);

            Assert.AreEqual(CompanyService.MaxMetric, company.Get(MetricType.Morale));
            Assert.AreEqual(CompanyService.MinMetric, company.Get(MetricType.Reputation));
        }

        [TestCase(MetricType.Morale)]
        [TestCase(MetricType.Reputation)]
        [TestCase(MetricType.BossTrust)]
        public void Change_ClampsPercentMetricsToMax(MetricType metric)
        {
            _company.Change(metric, BigDelta);

            Assert.AreEqual(CompanyService.MaxMetric, _company.Get(metric));
        }

        [TestCase(MetricType.Morale)]
        [TestCase(MetricType.Reputation)]
        [TestCase(MetricType.BossTrust)]
        public void Change_ClampsPercentMetricsToMin(MetricType metric)
        {
            _company.Change(metric, -BigDelta);

            Assert.AreEqual(CompanyService.MinMetric, _company.Get(metric));
        }

        [Test]
        public void Change_CashCanBecomeNegative()
        {
            _company.Change(MetricType.Cash, -(StartCash + BigDelta));

            Assert.AreEqual(-BigDelta, _company.Get(MetricType.Cash));
        }

        [Test]
        public void Change_RaisesEventWithOldAndNewValue()
        {
            MetricType raisedMetric = MetricType.Cash;
            int raisedOld = 0;
            int raisedNew = 0;
            _company.MetricChanged += (metric, oldValue, newValue) =>
            {
                raisedMetric = metric;
                raisedOld = oldValue;
                raisedNew = newValue;
            };

            _company.Change(MetricType.Morale, 10);

            Assert.AreEqual(MetricType.Morale, raisedMetric);
            Assert.AreEqual(StartMorale, raisedOld);
            Assert.AreEqual(StartMorale + 10, raisedNew);
        }

        [Test]
        public void Change_WhenValueDoesNotChange_DoesNotRaiseEvent()
        {
            _company.Change(MetricType.Morale, BigDelta);
            int raised = 0;
            _company.MetricChanged += (metric, oldValue, newValue) => raised++;

            _company.Change(MetricType.Morale, BigDelta);
            _company.Change(MetricType.Morale, 0);

            Assert.AreEqual(0, raised);
        }

        [Test]
        public void EndWeek_AdvancesWeek()
        {
            _company.EndWeek();

            Assert.AreEqual(GameCalendar.FirstWeek + 1, _company.State.Week);
        }

        [Test]
        public void EndWeek_RaisesWeekEndedThenWeekStarted()
        {
            var log = new List<string>();
            _company.WeekEnded += week => log.Add("ended:" + week);
            _company.WeekStarted += week => log.Add("started:" + week);

            _company.EndWeek();

            CollectionAssert.AreEqual(new[] { "ended:1", "started:2" }, log);
        }

        [Test]
        public void EndWeek_OnLastWeekOfMonth_RaisesMonthEndedAndMonthStartedInOrder()
        {
            var log = new List<string>();
            _company.WeekEnded += week => log.Add("weekEnded:" + week);
            _company.MonthEnded += month => log.Add("monthEnded:" + month);
            _company.WeekStarted += week => log.Add("weekStarted:" + week);
            _company.MonthStarted += month => log.Add("monthStarted:" + month);
            EndWeeks(WeeksPerMonth - 1);
            log.Clear();

            _company.EndWeek();

            CollectionAssert.AreEqual(
                new[] { "weekEnded:4", "monthEnded:1", "weekStarted:5", "monthStarted:2" },
                log);
        }

        [Test]
        public void EndWeek_InsideMonth_DoesNotRaiseMonthEvents()
        {
            int monthEvents = 0;
            _company.MonthEnded += month => monthEvents++;
            _company.MonthStarted += month => monthEvents++;

            EndWeeks(WeeksPerMonth - 1);

            Assert.AreEqual(0, monthEvents);
        }

        [Test]
        public void EndWeek_WhenEnteringNextStage_RaisesStageChanged()
        {
            int raisedStage = 0;
            _company.StageChanged += stage => raisedStage = stage;

            EndWeeks(WeeksPerMonth * MonthsPerStage);

            Assert.AreEqual(GameCalendar.FirstStage + 1, raisedStage);
            Assert.AreEqual(GameCalendar.FirstStage + 1, _company.State.Stage);
        }

        [Test]
        public void EndWeek_StateIsAlreadyUpdatedInStartEvents()
        {
            int weekSeenByHandler = 0;
            _company.WeekStarted += week => weekSeenByHandler = _company.State.Week;

            _company.EndWeek();

            Assert.AreEqual(_company.State.Week, weekSeenByHandler);
        }

        [Test]
        public void SetFlag_MakesHasFlagTrue()
        {
            _company.SetFlag(FlagId);

            Assert.IsTrue(_company.HasFlag(FlagId));
        }

        [Test]
        public void SetFlag_WhenCalledTwice_StoresFlagOnce()
        {
            _company.SetFlag(FlagId);
            _company.SetFlag(FlagId);

            Assert.AreEqual(1, _company.State.Flags.Count);
        }

        [Test]
        public void ClearFlag_RemovesFlag()
        {
            _company.SetFlag(FlagId);

            _company.ClearFlag(FlagId);

            Assert.IsFalse(_company.HasFlag(FlagId));
        }

        [Test]
        public void ClearFlag_WhenFlagNotSet_DoesNothing()
        {
            Assert.DoesNotThrow(() => _company.ClearFlag(FlagId));
        }

        [TestCase("")]
        [TestCase("  ")]
        [TestCase(null)]
        public void SetFlag_WhenIdEmpty_Throws(string flag)
        {
            Assert.Throws<ArgumentException>(() => _company.SetFlag(flag));
        }

        [Test]
        public void GetCooldown_WhenNoCooldown_ReturnsZero()
        {
            Assert.AreEqual(0, _company.GetCooldown(EventId));
        }

        [Test]
        public void SetCooldown_StoresWeeksLeft()
        {
            _company.SetCooldown(EventId, CooldownWeeks);

            Assert.AreEqual(CooldownWeeks, _company.GetCooldown(EventId));
        }

        [Test]
        public void SetCooldown_WhenCalledAgain_UpdatesExistingRecord()
        {
            _company.SetCooldown(EventId, CooldownWeeks);
            _company.SetCooldown(EventId, CooldownWeeks + 1);

            Assert.AreEqual(CooldownWeeks + 1, _company.GetCooldown(EventId));
            Assert.AreEqual(1, _company.State.EventCooldowns.Count);
        }

        [Test]
        public void SetCooldown_WhenZero_RemovesCooldown()
        {
            _company.SetCooldown(EventId, CooldownWeeks);

            _company.SetCooldown(EventId, 0);

            Assert.AreEqual(0, _company.GetCooldown(EventId));
            Assert.IsEmpty(_company.State.EventCooldowns);
        }

        [Test]
        public void SetCooldown_WhenIdEmpty_Throws()
        {
            Assert.Throws<ArgumentException>(() => _company.SetCooldown(string.Empty, CooldownWeeks));
        }

        [Test]
        public void Get_WhenUnknownMetric_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _company.Get((MetricType)999));
        }
    }
}