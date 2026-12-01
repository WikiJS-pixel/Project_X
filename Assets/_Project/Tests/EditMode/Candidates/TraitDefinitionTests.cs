using System;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEngine;

namespace MonstrInvest.Tests
{
    [TestFixture]
    public class TraitDefinitionTests
    {
        private TraitDefinition _trait;
        private VacancyDefinition _sales;
        private VacancyDefinition _loader;

        // [SetUp] выполняется перед КАЖДЫМ тестом: у каждого теста свои свежие объекты.
        [SetUp]
        public void SetUp()
        {
            _trait = ScriptableObject.CreateInstance<TraitDefinition>();
            _sales = ScriptableObject.CreateInstance<VacancyDefinition>();
            _loader = ScriptableObject.CreateInstance<VacancyDefinition>();
        }

        // [TearDown] выполняется после КАЖДОГО теста: убираем созданные объекты из памяти.
        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_trait);
            UnityEngine.Object.DestroyImmediate(_sales);
            UnityEngine.Object.DestroyImmediate(_loader);
        }

        [Test]
        public void GetProductivityMultiplier_VacancyInList_ReturnsItsModifier()
        {
            _trait.SetUpForTests(1f, new RoleModifier(_sales, 0.8f));

            Assert.AreEqual(0.8f, _trait.GetProductivityMultiplier(_sales));
        }

        [Test]
        public void GetProductivityMultiplier_VacancyNotInList_ReturnsDefault()
        {
            _trait.SetUpForTests(1.3f, new RoleModifier(_sales, 0.8f));

            Assert.AreEqual(1.3f, _trait.GetProductivityMultiplier(_loader));
        }

        [Test]
        public void GetProductivityMultiplier_NullVacancy_Throws()
        {
            _trait.SetUpForTests(1f);

            Assert.Throws<ArgumentNullException>(() => _trait.GetProductivityMultiplier(null));
        }
    }
}