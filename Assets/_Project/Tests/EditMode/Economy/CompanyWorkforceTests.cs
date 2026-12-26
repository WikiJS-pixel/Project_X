using System;
using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Нанятые сотрудники в экономике. Числа те же, что в MonthCycleServiceTests:
    /// один сотрудник при морали 100 даёт 2 заказа в неделю, цена 100, аренда 50 в неделю.
    /// </summary>
    public sealed class CompanyWorkforceTests : ScriptableObjectTestBase
    {
        private const string SalesId = "vacancy_sales";
        private const string LoaderId = "vacancy_loader";
        private const string TraitId = "trait_test";
        private const int WeeksPerMonth = 4;
        private const int Salary = 100;

        private GameCalendar _calendar;
        private CompanyService _company;
        private VacancyDefinition _sales;
        private VacancyDefinition _loader;
        private TraitDefinition _trait;

        [SetUp]
        public void SetUp()
        {
            _calendar = new GameCalendar(WeeksPerMonth, 3);
            _company = CompanyService.CreateNew(_calendar, 0, 100, 50, 50);
            _sales = CreateVacancyWithId(SalesId, EconomyRole.Sales);
            _loader = CreateVacancyWithId(LoaderId, EconomyRole.Shipping);
            _trait = CreateTrait(1f);
            SetPrivateField(_trait, "_id", TraitId);
        }

        private VacancyDefinition CreateVacancyWithId(string id, EconomyRole role)
        {
            VacancyDefinition vacancy = CreateVacancy(1f, role);
            SetPrivateField(vacancy, "_id", id);
            return vacancy;
        }

        private CompanyWorkforce CreateWorkforce()
        {
            return new CompanyWorkforce(_company.State, new[] { _sales, _loader }, new[] { _trait });
        }

        private List<MonthReport> StartMonthCycle()
        {
            var reports = new List<MonthReport>();
            var goals = new MonthGoalsSchedule(new[] { new MonthGoals(0, 0, 0) });
            var cycle = new MonthCycleService(
                _calendar, _company, CreateWorkforce(), new EconomyParameters(0.5f, 1f, 2f, 100, 50), goals);
            cycle.MonthReported += reports.Add;
            cycle.Start();
            return reports;
        }

        private void EndWeeks(int count)
        {
            for (int i = 0; i < count; i++)
            {
                _company.EndWeek();
            }
        }

        [Test]
        public void Members_ResolvesDefinitionsById()
        {
            _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0001", LoaderId, Salary, TraitId));

            IReadOnlyList<IWorker> members = CreateWorkforce().Members;

            Assert.AreEqual(1, members.Count);
            Assert.AreSame(_loader, members[0].Vacancy);
            Assert.AreEqual(1, members[0].Traits.Count);
            Assert.AreSame(_trait, members[0].Traits[0]);
            Assert.AreEqual(Salary, members[0].Salary);
        }

        [Test]
        public void Members_WhenEmployeeAddedLater_IncludesHim()
        {
            CompanyWorkforce workforce = CreateWorkforce();
            Assert.AreEqual(0, workforce.Members.Count);

            _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0001", SalesId));

            Assert.AreEqual(1, workforce.Members.Count);
        }

        [Test]
        public void Members_WhenVacancyUnknown_Throws()
        {
            _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0001", "vacancy_unknown"));

            Assert.Throws<InvalidOperationException>(() => Read(CreateWorkforce()));
        }

        [Test]
        public void Members_WhenTraitUnknown_Throws()
        {
            _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0001", SalesId, Salary, "trait_unknown"));

            Assert.Throws<InvalidOperationException>(() => Read(CreateWorkforce()));
        }

        [Test]
        public void Month_WithHiredEmployees_CountsOrdersAndSalaries()
        {
            List<MonthReport> reports = StartMonthCycle();
            _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0001", SalesId, Salary));
            _company.AddEmployee(TestEmployees.Create("emp_0002", "cand_0002", LoaderId, Salary));

            EndWeeks(WeeksPerMonth);

            Assert.AreEqual(8, reports[0].Settlement.DeliveredOrders);
            Assert.AreEqual(200, reports[0].Settlement.Salaries);
            Assert.AreEqual(400, reports[0].Settlement.Net);
        }

        [Test]
        public void Month_WhenHiredInLastWeek_CountsThatWeekAndFullSalary()
        {
            List<MonthReport> reports = StartMonthCycle();
            EndWeeks(WeeksPerMonth - 1);

            _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0001", SalesId, Salary));
            EndWeeks(1);

            Assert.AreEqual(2, reports[0].Settlement.SoldOrders, "Неделя найма уже рабочая (Р-42).");
            Assert.AreEqual(Salary, reports[0].Settlement.Salaries, "Зарплата списывается за полный месяц (Р-42).");
        }

        [Test]
        public void Constructor_WhenVacancyIdRepeats_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new CompanyWorkforce(_company.State, new[] { _sales, _sales }, new[] { _trait }));
        }

        [Test]
        public void Constructor_WhenTraitIdEmpty_Throws()
        {
            TraitDefinition nameless = CreateTrait(1f);

            Assert.Throws<ArgumentException>(
                () => new CompanyWorkforce(_company.State, new[] { _sales }, new[] { nameless }));
        }

        [Test]
        public void Constructor_WhenArgumentsNull_Throws()
        {
            var vacancies = new[] { _sales };
            var traits = new[] { _trait };

            Assert.Throws<ArgumentNullException>(() => new CompanyWorkforce(null, vacancies, traits));
            Assert.Throws<ArgumentNullException>(() => new CompanyWorkforce(_company.State, null, traits));
            Assert.Throws<ArgumentNullException>(() => new CompanyWorkforce(_company.State, vacancies, null));
        }

        private static int Read(IWorkforce workforce)
        {
            return workforce.Members.Count;
        }
    }
}
