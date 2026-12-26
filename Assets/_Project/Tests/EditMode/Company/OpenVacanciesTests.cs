using System;
using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class OpenVacanciesTests : ScriptableObjectTestBase
    {
        private const string SalesId = "vacancy_sales";
        private const string LoaderId = "vacancy_loader";

        private CompanyService _company;

        [SetUp]
        public void SetUp()
        {
            _company = CompanyService.CreateNew(new GameCalendar(4, 3), 0, 50, 50, 50);
        }

        private VacancyDefinition Vacancy(string id, int stage)
        {
            VacancyDefinition vacancy = CreateVacancy(1f, EconomyRole.None);
            SetPrivateField(vacancy, "_id", id);
            SetPrivateField(vacancy, "_stage", stage);
            return vacancy;
        }

        [Test]
        public void Find_WhenNobodyHired_ReturnsAllInOrder()
        {
            VacancyDefinition sales = Vacancy(SalesId, 1);
            VacancyDefinition loader = Vacancy(LoaderId, 1);

            List<VacancyDefinition> open = OpenVacancies.Find(_company.State, new[] { sales, loader });

            CollectionAssert.AreEqual(new[] { sales, loader }, open);
        }

        [Test]
        public void Find_WhenPositionTaken_SkipsIt()
        {
            VacancyDefinition sales = Vacancy(SalesId, 1);
            VacancyDefinition loader = Vacancy(LoaderId, 1);
            _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0001", SalesId));

            List<VacancyDefinition> open = OpenVacancies.Find(_company.State, new[] { sales, loader });

            CollectionAssert.AreEqual(new[] { loader }, open);
        }

        [Test]
        public void Find_WhenStageIsLater_SkipsIt()
        {
            VacancyDefinition later = Vacancy(SalesId, 2);

            Assert.IsEmpty(OpenVacancies.Find(_company.State, new[] { later }));
        }

        [Test]
        public void Find_WhenArgumentsNull_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => OpenVacancies.Find(null, new VacancyDefinition[0]));
            Assert.Throws<ArgumentNullException>(() => OpenVacancies.Find(_company.State, null));
        }
    }
}
