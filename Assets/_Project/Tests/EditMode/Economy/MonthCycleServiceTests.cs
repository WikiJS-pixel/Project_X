using System;
using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Сквозные прогоны месяца. Числа подобраны так, чтобы считались в уме:
    /// продуктивность 1, два заказа в неделю на единицу продуктивности, цена 100, аренда 50 в неделю.
    /// Значит, один сотрудник при морали 100 даёт 8 заказов за месяц, аренда за месяц — 200.
    /// </summary>
    public sealed class MonthCycleServiceTests : ScriptableObjectTestBase
    {
        private const int WeeksPerMonth = 4;
        private const int MonthsPerStage = 3;
        private const int OrderPrice = 100;
        private const int WeeklyRent = 50;
        private const int RentPerMonth = WeeklyRent * WeeksPerMonth;
        private const int StartBossTrust = 50;
        private const int FirstMonthBudget = 1000;
        private const int CheapSalary = 100;
        private const int RuinousSalary = 1000;

        private readonly List<MonthReport> _reports = new List<MonthReport>();
        private readonly List<DefeatReason> _defeats = new List<DefeatReason>();
        private readonly List<int> _plannedMonths = new List<int>();

        private CompanyService _company;
        private TestWorkforce _workforce;
        private MonthCycleService _cycle;

        [SetUp]
        public void ResetRecordings()
        {
            _reports.Clear();
            _defeats.Clear();
            _plannedMonths.Clear();
            _company = null;
            _workforce = null;
            _cycle = null;
        }

        [TearDown]
        public void DisposeCycle()
        {
            _cycle?.Dispose();
        }

        private static EconomyParameters Parameters()
        {
            return new EconomyParameters(0.5f, 1f, 2f, OrderPrice, WeeklyRent);
        }

        private static GameCalendar Calendar()
        {
            return new GameCalendar(WeeksPerMonth, MonthsPerStage);
        }

        private VacancyDefinition Sales()
        {
            return CreateVacancy(1f, EconomyRole.Sales);
        }

        private VacancyDefinition Shipping()
        {
            return CreateVacancy(1f, EconomyRole.Shipping);
        }

        /// <summary>Пара «продажник и грузчик»: вместе дают 8 доставленных заказов за месяц.</summary>
        private IWorker[] CheapPair()
        {
            return new IWorker[]
            {
                new TestWorker(Sales(), CheapSalary),
                new TestWorker(Shipping(), CheapSalary),
            };
        }

        private IWorker[] RuinousPair()
        {
            return new IWorker[]
            {
                new TestWorker(Sales(), RuinousSalary),
                new TestWorker(Shipping(), RuinousSalary),
            };
        }

        private void Build(IReadOnlyList<MonthGoals> goals, int startMorale, params IWorker[] members)
        {
            GameCalendar calendar = Calendar();
            _company = CompanyService.CreateNew(calendar, 0, startMorale, 50, StartBossTrust);
            _workforce = new TestWorkforce(members);

            _cycle = new MonthCycleService(calendar, _company, _workforce, Parameters(), new MonthGoalsSchedule(goals));
            _cycle.MonthReported += report => _reports.Add(report);
            _cycle.Defeated += reason => _defeats.Add(reason);
            _cycle.MonthPlanned += (month, goalsOfMonth) => _plannedMonths.Add(month);
            _cycle.Start();
        }

        private void Build(params IWorker[] members)
        {
            Build(new[] { new MonthGoals(5, 5, FirstMonthBudget) }, startMorale: 100, members);
        }

        private void RunWeeks(int weeks)
        {
            for (int i = 0; i < weeks; i++)
            {
                _company.EndWeek();
            }
        }

        [Test]
        public void Start_SetsFirstMonthPlansAndBudget()
        {
            Build(CheapPair());

            Assert.AreEqual(5, _company.State.SalesPlan);
            Assert.AreEqual(5, _company.State.ShipmentPlan);
            Assert.AreEqual(FirstMonthBudget, _company.State.Cash);
            CollectionAssert.AreEqual(new[] { GameCalendar.FirstMonth }, _plannedMonths);
        }

        [Test]
        public void Start_CalledTwice_DoesNotGrantBudgetTwice()
        {
            Build(CheapPair());

            _cycle.Start();

            Assert.AreEqual(FirstMonthBudget, _company.State.Cash);
            Assert.AreEqual(1, _plannedMonths.Count);
        }

        [Test]
        public void Month_AccumulatesWeeksAndSettlesMoney()
        {
            Build(CheapPair());

            RunWeeks(WeeksPerMonth);

            Assert.AreEqual(1, _reports.Count);
            MonthReport report = _reports[0];

            Assert.AreEqual(GameCalendar.FirstMonth, report.Month);
            Assert.AreEqual(8, report.Settlement.SoldOrders);
            Assert.AreEqual(8, report.Settlement.ShippedOrders);
            Assert.AreEqual(8, report.Settlement.DeliveredOrders);
            Assert.AreEqual(800, report.Settlement.Revenue);
            Assert.AreEqual(CheapSalary * 2, report.Settlement.Salaries);
            Assert.AreEqual(RentPerMonth, report.Settlement.Rent);
            Assert.AreEqual(400, report.Settlement.Net);
            Assert.AreEqual(FirstMonthBudget, report.CashBefore);
            Assert.AreEqual(1400, report.CashAfter);
            Assert.IsFalse(report.CashInMinus);
        }

        [Test]
        public void Report_ComparesFactWithPlan()
        {
            Build(new[] { new MonthGoals(5, 20, FirstMonthBudget) }, startMorale: 100, CheapPair());

            RunWeeks(WeeksPerMonth);

            Assert.IsTrue(_reports[0].SalesPlanDone, "Продано 8 при плане 5 — план выполнен.");
            Assert.IsFalse(_reports[0].ShipmentPlanDone, "Отгружено 8 при плане 20 — план провален.");
        }

        [Test]
        public void Revenue_LimitedByShipping()
        {
            Build(new TestWorker(Sales(), CheapSalary));

            RunWeeks(WeeksPerMonth);

            MonthReport report = _reports[0];

            Assert.AreEqual(8, report.Settlement.SoldOrders);
            Assert.AreEqual(0, report.Settlement.ShippedOrders);
            Assert.AreEqual(0, report.Settlement.DeliveredOrders, "Без склада доставлять нечего.");
            Assert.AreEqual(0, report.Settlement.Revenue);
        }

        [Test]
        public void Orders_ResetBetweenMonths()
        {
            Build(CheapPair());

            RunWeeks(WeeksPerMonth * 2);

            Assert.AreEqual(2, _reports.Count);
            Assert.AreEqual(8, _reports[1].Settlement.SoldOrders, "Заказы первого месяца не должны попасть во второй.");
            Assert.AreEqual(0f, _company.State.MonthSoldOrders, 0.0001f);
            Assert.AreEqual(0f, _company.State.MonthShippedOrders, 0.0001f);
        }

        [Test]
        public void NewMonth_PlansFromSchedule()
        {
            var schedule = new[]
            {
                new MonthGoals(5, 5, FirstMonthBudget),
                new MonthGoals(30, 30, 0),
            };

            Build(schedule, startMorale: 100, CheapPair());

            RunWeeks(WeeksPerMonth);

            Assert.AreEqual(30, _company.State.SalesPlan, "В начале месяца 2 план должен смениться.");
            CollectionAssert.AreEqual(new[] { 1, 2 }, _plannedMonths);
        }

        [Test]
        public void Production_UsesMoraleAtWeekStart()
        {
            TraitDefinition moraleKiller = CreateTraitWithMoraleDelta(-100);

            Build(new[] { new MonthGoals(0, 0, FirstMonthBudget) }, startMorale: 100,
                new TestWorker(Sales(), CheapSalary, moraleKiller));

            RunWeeks(WeeksPerMonth);

            // Неделя 1 отработана с моралью 100 (2 заказа), недели 2–4 — с нулевой (по 1).
            Assert.AreEqual(5, _reports[0].Settlement.SoldOrders);
            Assert.AreEqual(0, _company.State.Morale);
        }

        [Test]
        public void Morale_ChangesEveryWeek()
        {
            TraitDefinition grump = CreateTraitWithMoraleDelta(-5);

            Build(new[] { new MonthGoals(0, 0, FirstMonthBudget) }, startMorale: 100,
                new TestWorker(Sales(), CheapSalary, grump));

            RunWeeks(WeeksPerMonth);

            Assert.AreEqual(80, _company.State.Morale, "Минус пять за каждую из четырёх недель.");
        }

        [Test]
        public void TwoNegativeMonths_EndTheGame()
        {
            Build(RuinousPair());

            RunWeeks(WeeksPerMonth * 2);

            Assert.AreEqual(-400, _reports[0].CashAfter);
            Assert.AreEqual(1, _reports[0].NegativeMonthsInRow);
            Assert.AreEqual(-800, _reports[1].CashAfter);
            Assert.AreEqual(2, _reports[1].NegativeMonthsInRow);

            CollectionAssert.AreEqual(new[] { DefeatReason.NegativeCashMonths }, _defeats);
            Assert.AreEqual(DefeatReason.NegativeCashMonths, _company.State.Defeat);
            Assert.IsTrue(_cycle.IsDefeated);
        }

        [Test]
        public void LastReport_KnowsAboutDefeatBeforeEvent()
        {
            Build(RuinousPair());
            var order = new List<string>();
            _cycle.MonthReported += report => order.Add("report:" + report.Defeat);
            _cycle.Defeated += reason => order.Add("defeated");

            RunWeeks(WeeksPerMonth * 2);

            CollectionAssert.AreEqual(new[] { "report:None", "report:NegativeCashMonths", "defeated" }, order);
        }

        [Test]
        public void PositiveMonth_ResetsNegativeCounter()
        {
            Build(RuinousPair());

            RunWeeks(WeeksPerMonth);
            Assert.AreEqual(1, _company.State.NegativeMonthsInRow);

            // Разогнали дорогих, наняли дешёвых: штат спрашивается заново каждую неделю.
            _workforce.Items.Clear();
            _workforce.Items.AddRange(CheapPair());

            RunWeeks(WeeksPerMonth);

            Assert.AreEqual(1000, _reports[1].CashAfter);
            Assert.AreEqual(0, _company.State.NegativeMonthsInRow);
            Assert.IsFalse(_cycle.IsDefeated);
            CollectionAssert.IsEmpty(_defeats);
        }

        [Test]
        public void BossTrustZero_EndsTheGameAtOnce()
        {
            Build(CheapPair());

            _company.Change(MetricType.BossTrust, -StartBossTrust);

            CollectionAssert.AreEqual(new[] { DefeatReason.BossTrustLost }, _defeats);
            Assert.AreEqual(DefeatReason.BossTrustLost, _company.State.Defeat);
        }

        [Test]
        public void AfterDefeat_NothingIsCountedAnymore()
        {
            Build(CheapPair());

            _company.Change(MetricType.BossTrust, -StartBossTrust);
            RunWeeks(WeeksPerMonth * 2);

            CollectionAssert.IsEmpty(_reports, "После поражения месяцы больше не закрываются.");
            Assert.AreEqual(1, _defeats.Count, "Поражение объявляется один раз.");
            Assert.AreEqual(0f, _company.State.MonthSoldOrders, 0.0001f);
        }

        [Test]
        public void Dispose_StopsReactingToTime()
        {
            Build(CheapPair());

            _cycle.Dispose();
            RunWeeks(WeeksPerMonth);

            CollectionAssert.IsEmpty(_reports);
            Assert.IsNull(_cycle.LastReport);
        }

        [Test]
        public void LastReport_KeepsLatestMonth()
        {
            Build(CheapPair());

            Assert.IsNull(_cycle.LastReport);

            RunWeeks(WeeksPerMonth * 2);

            Assert.IsTrue(_cycle.LastReport.HasValue);
            Assert.AreEqual(2, _cycle.LastReport.Value.Month);
        }

        [Test]
        public void EmptyWorkforce_SettlesWithRentOnly()
        {
            Build();

            RunWeeks(WeeksPerMonth);

            MonthReport report = _reports[0];

            Assert.AreEqual(0, report.Settlement.Revenue);
            Assert.AreEqual(0, report.Settlement.Salaries);
            Assert.AreEqual(RentPerMonth, report.Settlement.Rent);
            Assert.AreEqual(-RentPerMonth, report.Settlement.Net);
        }

        [Test]
        public void NegativeSalary_Throws()
        {
            Build(CheapPair());

            ((TestWorker)_workforce.Items[0]).Salary = -1;

            Assert.Throws<InvalidOperationException>(() => _company.EndWeek());
        }

        [Test]
        public void MissingVacancy_Throws()
        {
            Build(CheapPair());

            ((TestWorker)_workforce.Items[0]).Vacancy = null;

            Assert.Throws<InvalidOperationException>(() => _company.EndWeek());
        }

        [Test]
        public void Constructor_NullArguments_Throw()
        {
            GameCalendar calendar = Calendar();
            CompanyService company = CompanyService.CreateNew(calendar, 0, 50, 50, 50);
            var workforce = new TestWorkforce();
            var goals = new MonthGoalsSchedule(new[] { new MonthGoals(0, 0, 0) });

            Assert.Throws<ArgumentNullException>(() => new MonthCycleService(null, company, workforce, Parameters(), goals));
            Assert.Throws<ArgumentNullException>(() => new MonthCycleService(calendar, null, workforce, Parameters(), goals));
            Assert.Throws<ArgumentNullException>(() => new MonthCycleService(calendar, company, null, Parameters(), goals));
            Assert.Throws<ArgumentNullException>(() => new MonthCycleService(calendar, company, workforce, null, goals));
            Assert.Throws<ArgumentNullException>(() => new MonthCycleService(calendar, company, workforce, Parameters(), null));
        }

        [Test]
        public void Constructor_ZeroNegativeMonthsLimit_Throws()
        {
            GameCalendar calendar = Calendar();
            CompanyService company = CompanyService.CreateNew(calendar, 0, 50, 50, 50);
            var goals = new MonthGoalsSchedule(new[] { new MonthGoals(0, 0, 0) });

            Assert.Throws<ArgumentOutOfRangeException>(
                () => new MonthCycleService(calendar, company, new TestWorkforce(), Parameters(), goals, negativeMonthsLimit: 0));
        }
    }
}
