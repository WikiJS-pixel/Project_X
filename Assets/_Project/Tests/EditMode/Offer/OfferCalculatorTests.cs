using System;
using System.Collections.Generic;
using System.Reflection;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEngine;

namespace MonstrInvest.Tests
{
    public sealed class OfferCalculatorTests
    {
        private const int MinSalary = 100;
        private const int ExpectedSalary = 130;
        private const int SalaryMax = 120;
        private const float BelowMultiplier = 0.85f;
        private const float AroundMultiplier = 1f;
        private const float AboveMultiplier = 1.1f;

        private BalanceConfig _config;
        private VacancyDefinition _vacancy;
        private OfferCalculator _calculator;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _config.SetUpForTests(new[] { BelowMultiplier, AroundMultiplier, AboveMultiplier }, new[] { 0, -5, 3 });

            _vacancy = ScriptableObject.CreateInstance<VacancyDefinition>();
            SetField(_vacancy, "_salaryMax", SalaryMax);

            _calculator = new OfferCalculator(_config);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_config);
            UnityEngine.Object.DestroyImmediate(_vacancy);
        }

        private static void SetField(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field, name);
            field.SetValue(target, value);
        }

        private static Candidate CreateCandidate(int minSalary = MinSalary, int expectedSalary = ExpectedSalary)
        {
            return new Candidate(
                "cand_0001", "species_zombie", "name.zombie.01", "vacancy_sales", new List<string>(), Motivation.Money,
                expectedSalary, minSalary, 1f, new List<ResumeField>(), true,
                3, "education.college.name", "company.01.name", 3, "education.college.name");
        }

        [Test]
        public void GetSalary_BelowMin_UsesMinSalaryAndFirstMultiplier()
        {
            Assert.AreEqual(85, _calculator.GetSalary(CreateCandidate(), OfferTier.BelowMin));
        }

        [Test]
        public void GetSalary_AroundMin_UsesMinSalaryAndSecondMultiplier()
        {
            Assert.AreEqual(100, _calculator.GetSalary(CreateCandidate(), OfferTier.AroundMin));
        }

        [Test]
        public void GetSalary_AboveExpected_UsesExpectedSalaryAndThirdMultiplier()
        {
            Assert.AreEqual(143, _calculator.GetSalary(CreateCandidate(), OfferTier.AboveExpected));
        }

        [Test]
        public void GetSalary_RoundsHalfAwayFromZero()
        {
            // 101 * 0.85 = 85.85
            Assert.AreEqual(86, _calculator.GetSalary(CreateCandidate(minSalary: 101), OfferTier.BelowMin));
        }

        [Test]
        public void CreateOffer_FillsCandidateTierAndSalary()
        {
            Offer offer = _calculator.CreateOffer(CreateCandidate(), OfferTier.AroundMin);

            Assert.AreEqual("cand_0001", offer.CandidateId);
            Assert.AreEqual(OfferTier.AroundMin, offer.Tier);
            Assert.AreEqual(100, offer.Salary);
        }

        [Test]
        public void GetSalary_NullCandidate_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _calculator.GetSalary(null, OfferTier.AroundMin));
        }

        [Test]
        public void Constructor_NullConfig_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new OfferCalculator(null));
        }

        [Test]
        public void ExceedsBossCeiling_SalaryAboveSalaryMax_ReturnsTrue()
        {
            var offer = new Offer("cand_0001", OfferTier.AboveExpected, SalaryMax + 1);
            Assert.IsTrue(_calculator.ExceedsBossCeiling(offer, _vacancy));
        }

        [Test]
        public void ExceedsBossCeiling_SalaryEqualsSalaryMax_ReturnsFalse()
        {
            var offer = new Offer("cand_0001", OfferTier.AroundMin, SalaryMax);
            Assert.IsFalse(_calculator.ExceedsBossCeiling(offer, _vacancy));
        }
    }
}
