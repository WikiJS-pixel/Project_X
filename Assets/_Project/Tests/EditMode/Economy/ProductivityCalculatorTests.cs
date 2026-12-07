using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class ProductivityCalculatorTests : ScriptableObjectTestBase
    {
        private const float MoraleFactorAtZero = 0.5f;
        private const float MoraleFactorAtHundred = 1f;
        private const float Tolerance = 0.0001f;
        private const int MoraleMax = 100;
        private const int MoraleHalf = 50;
        private const int MoraleBelowRange = -10;
        private const int MoraleAboveRange = 150;

        private ProductivityCalculator _calculator;

        [SetUp]
        public void SetUp()
        {
            var parameters = new EconomyParameters(MoraleFactorAtZero, MoraleFactorAtHundred, 10f, 100, 50);
            _calculator = new ProductivityCalculator(parameters);
        }

        [Test]
        public void GetMoraleFactor_AtZero_ReturnsFactorAtZero()
        {
            Assert.AreEqual(MoraleFactorAtZero, _calculator.GetMoraleFactor(0), Tolerance);
        }

        [Test]
        public void GetMoraleFactor_AtHundred_ReturnsFactorAtHundred()
        {
            Assert.AreEqual(MoraleFactorAtHundred, _calculator.GetMoraleFactor(MoraleMax), Tolerance);
        }

        [Test]
        public void GetMoraleFactor_AtHalf_ReturnsMiddle()
        {
            float middle = (MoraleFactorAtZero + MoraleFactorAtHundred) / 2f;

            Assert.AreEqual(middle, _calculator.GetMoraleFactor(MoraleHalf), Tolerance);
        }

        [Test]
        public void GetMoraleFactor_OutsideRange_ClampsToBorder()
        {
            Assert.AreEqual(MoraleFactorAtZero, _calculator.GetMoraleFactor(MoraleBelowRange), Tolerance);
            Assert.AreEqual(MoraleFactorAtHundred, _calculator.GetMoraleFactor(MoraleAboveRange), Tolerance);
        }

        [Test]
        public void Calculate_WithoutTraitsAtMaxMorale_ReturnsBaseProductivity()
        {
            VacancyDefinition vacancy = CreateVacancy(2f, EconomyRole.Sales);

            float result = _calculator.Calculate(vacancy, new TraitDefinition[0], MoraleMax);

            Assert.AreEqual(2f, result, Tolerance);
        }

        [Test]
        public void Calculate_AtZeroMorale_AppliesMoraleFactor()
        {
            VacancyDefinition vacancy = CreateVacancy(2f, EconomyRole.Sales);

            float result = _calculator.Calculate(vacancy, new TraitDefinition[0], 0);

            Assert.AreEqual(2f * MoraleFactorAtZero, result, Tolerance);
        }

        [Test]
        public void Calculate_MultipliesAllTraitModifiers()
        {
            VacancyDefinition vacancy = CreateVacancy(2f, EconomyRole.Sales);
            TraitDefinition roleSpecific = CreateTrait(1f, new RoleModifier(vacancy, 1.5f));
            TraitDefinition generalPenalty = CreateTrait(0.8f);

            float result = _calculator.Calculate(vacancy, new[] { roleSpecific, generalPenalty }, MoraleMax);

            Assert.AreEqual(2f * 1.5f * 0.8f, result, Tolerance);
        }

        [Test]
        public void Calculate_ForOtherVacancy_UsesTraitDefaultModifier()
        {
            VacancyDefinition sales = CreateVacancy(1f, EconomyRole.Sales);
            VacancyDefinition loader = CreateVacancy(1f, EconomyRole.Shipping);
            TraitDefinition trait = CreateTrait(0.5f, new RoleModifier(sales, 2f));

            float result = _calculator.Calculate(loader, new[] { trait }, MoraleMax);

            Assert.AreEqual(0.5f, result, Tolerance);
        }

        [Test]
        public void Calculate_WhenVacancyNull_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _calculator.Calculate(null, new TraitDefinition[0], MoraleMax));
        }

        [Test]
        public void Calculate_WhenTraitsNull_Throws()
        {
            VacancyDefinition vacancy = CreateVacancy(1f, EconomyRole.Sales);

            Assert.Throws<ArgumentNullException>(() => _calculator.Calculate(vacancy, null, MoraleMax));
        }

        [Test]
        public void Calculate_WhenTraitListContainsNull_Throws()
        {
            VacancyDefinition vacancy = CreateVacancy(1f, EconomyRole.Sales);

            Assert.Throws<ArgumentException>(() => _calculator.Calculate(vacancy, new TraitDefinition[] { null }, MoraleMax));
        }
    }
}
