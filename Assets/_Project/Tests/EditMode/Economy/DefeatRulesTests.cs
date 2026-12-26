using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class DefeatRulesTests
    {
        private static CompanyState CreateState(int bossTrust = 50, int negativeMonthsInRow = 0)
        {
            return new CompanyState
            {
                Week = GameCalendar.FirstWeek,
                BossTrust = bossTrust,
                NegativeMonthsInRow = negativeMonthsInRow,
            };
        }

        [Test]
        public void HealthyCompany_NoDefeat()
        {
            Assert.AreEqual(DefeatReason.None, DefeatRules.Evaluate(CreateState()));
        }

        [Test]
        public void OneNegativeMonth_NoDefeat()
        {
            Assert.AreEqual(DefeatReason.None, DefeatRules.Evaluate(CreateState(negativeMonthsInRow: 1)));
        }

        [Test]
        public void TwoNegativeMonths_Defeat()
        {
            Assert.AreEqual(DefeatReason.NegativeCashMonths, DefeatRules.Evaluate(CreateState(negativeMonthsInRow: 2)));
        }

        [Test]
        public void BossTrustZero_Defeat()
        {
            Assert.AreEqual(DefeatReason.BossTrustLost, DefeatRules.Evaluate(CreateState(bossTrust: 0)));
        }

        [Test]
        public void BothConditions_BossTrustWins()
        {
            CompanyState state = CreateState(bossTrust: 0, negativeMonthsInRow: 5);

            Assert.AreEqual(DefeatReason.BossTrustLost, DefeatRules.Evaluate(state));
        }

        [Test]
        public void CustomLimit_Respected()
        {
            CompanyState state = CreateState(negativeMonthsInRow: 2);

            Assert.AreEqual(DefeatReason.None, DefeatRules.Evaluate(state, negativeMonthsLimit: 3));
        }

        [Test]
        public void ZeroLimit_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => DefeatRules.Evaluate(CreateState(), negativeMonthsLimit: 0));
        }

        [Test]
        public void NullState_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => DefeatRules.Evaluate(null));
        }
    }
}
