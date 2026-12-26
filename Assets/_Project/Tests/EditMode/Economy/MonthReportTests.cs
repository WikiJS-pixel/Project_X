using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class MonthReportTests
    {
        private const int Plan = 10;

        private static MonthReport CreateReport(int sold, int shipped, int cashAfter, DefeatReason defeat = DefeatReason.None)
        {
            var settlement = new MonthSettlement(sold, shipped, System.Math.Min(sold, shipped), 0, 0, 0);
            return new MonthReport(1, Plan, Plan, settlement, 0, cashAfter, 50, 50, 50, 0, defeat);
        }

        [Test]
        public void Verdict_WhenBothPlansDoneAndCashIsZero_IsSuccess()
        {
            Assert.AreEqual(MonthVerdict.Success, CreateReport(Plan, Plan, cashAfter: 0).Verdict);
        }

        [Test]
        public void Verdict_WhenOnePlanFailed_IsPlanMissed()
        {
            Assert.AreEqual(MonthVerdict.PlanMissed, CreateReport(Plan, Plan - 1, cashAfter: 100).Verdict);
        }

        [Test]
        public void Verdict_WhenCashNegative_IsCashInMinusEvenIfPlansDone()
        {
            Assert.AreEqual(MonthVerdict.CashInMinus, CreateReport(Plan, Plan, cashAfter: -1).Verdict);
        }

        [Test]
        public void Verdict_WhenDefeat_IsDefeat()
        {
            MonthReport report = CreateReport(Plan, Plan, cashAfter: -1, DefeatReason.NegativeCashMonths);

            Assert.AreEqual(MonthVerdict.Defeat, report.Verdict);
        }
    }
}
