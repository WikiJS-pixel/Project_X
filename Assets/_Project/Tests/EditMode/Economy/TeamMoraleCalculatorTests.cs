using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class TeamMoraleCalculatorTests : ScriptableObjectTestBase
    {
        [Test]
        public void CalculateWeeklyDelta_SumsTraitDeltas()
        {
            TraitDefinition cheerful = CreateTraitWithMoraleDelta(3);
            TraitDefinition gloomy = CreateTraitWithMoraleDelta(-5);
            TraitDefinition another = CreateTraitWithMoraleDelta(1);

            int delta = TeamMoraleCalculator.CalculateWeeklyDelta(new[] { cheerful, gloomy, another });

            Assert.AreEqual(-1, delta);
        }

        [Test]
        public void CalculateWeeklyDelta_WhenNoTraits_ReturnsZero()
        {
            Assert.AreEqual(0, TeamMoraleCalculator.CalculateWeeklyDelta(new TraitDefinition[0]));
        }

        [Test]
        public void CalculateWeeklyDelta_WhenTraitsNull_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => TeamMoraleCalculator.CalculateWeeklyDelta(null));
        }

        [Test]
        public void CalculateWeeklyDelta_WhenListContainsNull_Throws()
        {
            Assert.Throws<ArgumentException>(() => TeamMoraleCalculator.CalculateWeeklyDelta(new TraitDefinition[] { null }));
        }
    }
}
