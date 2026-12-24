using System;
using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEngine;

namespace MonstrInvest.Tests
{
    public sealed class OfferModelTests
    {
        private const int FirstWeek = 1;

        private static Candidate CreateCandidate()
        {
            return new Candidate(
                "cand_0001", "species_zombie", "name.zombie.01", "vacancy_sales", new List<string>(), Motivation.Money,
                130, 100, 1f, new List<ResumeField>(), true,
                3, "education.college.name", "company.01.name", 3, "education.college.name");
        }

        [Test]
        public void Offer_EmptyCandidateId_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Offer(" ", OfferTier.AroundMin, 100));
        }

        [Test]
        public void Offer_NegativeSalary_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Offer("cand_0001", OfferTier.AroundMin, -1));
        }

        [Test]
        public void Rejection_EmptyCandidateId_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Rejection("", RejectionKind.Silence));
        }

        [Test]
        public void Employee_LoyaltyIsClampedToRange()
        {
            var high = new Employee("emp_0001", CreateCandidate(), 100, OfferTier.AroundMin, FirstWeek, 150);
            var low = new Employee("emp_0002", CreateCandidate(), 100, OfferTier.AroundMin, FirstWeek, -10);

            Assert.AreEqual(Employee.MaxLoyalty, high.Loyalty);
            Assert.AreEqual(Employee.MinLoyalty, low.Loyalty);
        }

        [Test]
        public void Employee_NullSnapshot_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new Employee("emp_0001", null, 100, OfferTier.AroundMin, FirstWeek, 50));
        }

        [Test]
        public void Employee_WeekBeforeFirst_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Employee("emp_0001", CreateCandidate(), 100, OfferTier.AroundMin, 0, 50));
        }

        [Test]
        public void BalanceConfig_ReturnsValuesInEnumOrder()
        {
            BalanceConfig config = ScriptableObject.CreateInstance<BalanceConfig>();
            config.SetUpForTests(new[] { 0.8f, 1f, 1.2f }, new[] { 0, -4, 2 });

            Assert.AreEqual(0.8f, config.GetOfferTierSalaryMultiplier(OfferTier.BelowMin));
            Assert.AreEqual(1.2f, config.GetOfferTierSalaryMultiplier(OfferTier.AboveExpected));
            Assert.AreEqual(-4, config.GetRejectionReputationDelta(RejectionKind.Silence));
            Assert.AreEqual(2, config.GetRejectionReputationDelta(RejectionKind.Feedback));

            UnityEngine.Object.DestroyImmediate(config);
        }

        [Test]
        public void BalanceConfig_WrongArrayLength_Throws()
        {
            BalanceConfig config = ScriptableObject.CreateInstance<BalanceConfig>();
            config.SetUpForTests(new[] { 1f }, new[] { 0, 0, 0 });

            Assert.Throws<InvalidOperationException>(() => config.GetOfferTierSalaryMultiplier(OfferTier.BelowMin));

            UnityEngine.Object.DestroyImmediate(config);
        }
    }
}
