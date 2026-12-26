using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Месячный цикл: копит выпуск по неделям, в конце месяца считает деньги и выдаёт отчёт,
    /// в начале месяца выдаёт цели и бюджет, после каждого расчёта проверяет поражение.
    /// Сам состояние не хранит: оно в CompanyState. Метрики меняет через CompanyService,
    /// планы и счётчики месяца пишет сам.
    ///
    /// Порядок внутри недели: сначала выпуск по текущей морали, потом мораль меняется от черт.
    /// То есть неделя отрабатывается с той моралью, с которой началась.
    /// </summary>
    public sealed class MonthCycleService : IDisposable
    {
        private readonly GameCalendar _calendar;
        private readonly CompanyService _company;
        private readonly IWorkforce _workforce;
        private readonly MonthGoalsSchedule _goals;
        private readonly ProductivityCalculator _productivity;
        private readonly ProductionCalculator _production;
        private readonly SettlementCalculator _settlement;
        private readonly int _negativeMonthsLimit;

        private bool _running;

        public MonthCycleService(
            GameCalendar calendar,
            CompanyService company,
            IWorkforce workforce,
            EconomyParameters parameters,
            MonthGoalsSchedule goals,
            int negativeMonthsLimit = DefeatRules.DefaultNegativeMonthsLimit)
        {
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            _company = company ?? throw new ArgumentNullException(nameof(company));
            _workforce = workforce ?? throw new ArgumentNullException(nameof(workforce));
            _goals = goals ?? throw new ArgumentNullException(nameof(goals));

            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            if (negativeMonthsLimit < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(negativeMonthsLimit), "Минусовых месяцев до поражения должно быть хотя бы один.");
            }

            _productivity = new ProductivityCalculator(parameters);
            _production = new ProductionCalculator(parameters);
            _settlement = new SettlementCalculator(parameters);
            _negativeMonthsLimit = negativeMonthsLimit;
        }

        /// <summary>Начался месяц: цели и бюджет выданы. Это данные для планёрки.</summary>
        public event Action<int, MonthGoals> MonthPlanned;

        /// <summary>Месяц закрыт: готов отчёт. Это данные для экрана отчёта.</summary>
        public event Action<MonthReport> MonthReported;

        /// <summary>Игра проиграна. Если это решил отчёт, вызывается после MonthReported. Дальше цикл ничего не считает.</summary>
        public event Action<DefeatReason> Defeated;

        public CompanyState State => _company.State;

        public bool IsDefeated => State.Defeat != DefeatReason.None;

        /// <summary>Последний готовый отчёт. Пока не закрыт ни один месяц — null.</summary>
        public MonthReport? LastReport { get; private set; }

        /// <summary>
        /// Подписывается на ход времени и выдаёт цели текущего месяца: при старте новой игры
        /// это планёрка месяца 1. Повторный вызов ничего не делает — бюджет не начислится дважды.
        /// </summary>
        public void Start()
        {
            if (_running)
            {
                return;
            }

            _running = true;

            _company.WeekEnded += OnWeekEnded;
            _company.MonthEnded += OnMonthEnded;
            _company.MonthStarted += OnMonthStarted;
            _company.MetricChanged += OnMetricChanged;

            PlanMonth(_calendar.GetMonth(State.Week));
        }

        public void Dispose()
        {
            if (!_running)
            {
                return;
            }

            _running = false;

            _company.WeekEnded -= OnWeekEnded;
            _company.MonthEnded -= OnMonthEnded;
            _company.MonthStarted -= OnMonthStarted;
            _company.MetricChanged -= OnMetricChanged;
        }

        private void OnWeekEnded(int week)
        {
            if (IsDefeated)
            {
                return;
            }

            IReadOnlyList<IWorker> members = RequireMembers();

            AccumulateProduction(members);
            ApplyWeeklyMorale(members);
        }

        private void OnMonthEnded(int month)
        {
            if (IsDefeated)
            {
                return;
            }

            Settle(month, RequireMembers());
        }

        private void OnMonthStarted(int month)
        {
            if (IsDefeated)
            {
                return;
            }

            PlanMonth(month);
        }

        private void OnMetricChanged(MetricType metric, int oldValue, int newValue)
        {
            // Доверие босса может упасть до нуля посреди недели, от события. Ждать отчёта незачем.
            if (metric == MetricType.BossTrust && newValue <= CompanyService.MinMetric)
            {
                CheckDefeat();
            }
        }

        private void AccumulateProduction(IReadOnlyList<IWorker> members)
        {
            var outputs = new List<WorkerOutput>(members.Count);

            foreach (IWorker member in members)
            {
                float productivity = _productivity.Calculate(member.Vacancy, member.Traits, State.Morale);
                outputs.Add(new WorkerOutput(member.Vacancy.EconomyRole, productivity));
            }

            WeeklyProduction week = _production.CalculateWeek(outputs);

            State.MonthSoldOrders += week.SoldOrders;
            State.MonthShippedOrders += week.ShippedOrders;
        }

        private void ApplyWeeklyMorale(IReadOnlyList<IWorker> members)
        {
            var traits = new List<TraitDefinition>();

            foreach (IWorker member in members)
            {
                traits.AddRange(member.Traits);
            }

            int delta = TeamMoraleCalculator.CalculateWeeklyDelta(traits);

            if (delta != 0)
            {
                _company.Change(MetricType.Morale, delta);
            }
        }

        private void Settle(int month, IReadOnlyList<IWorker> members)
        {
            var accumulated = new WeeklyProduction(State.MonthSoldOrders, State.MonthShippedOrders);
            int salaries = SumSalaries(members);

            MonthSettlement settlement = _settlement.Calculate(accumulated, salaries, _calendar.WeeksPerMonth);

            int cashBefore = State.Cash;
            _company.Change(MetricType.Cash, settlement.Net);
            int cashAfter = State.Cash;

            State.NegativeMonthsInRow = cashAfter < 0 ? State.NegativeMonthsInRow + 1 : 0;

            // Копим заново: следующий месяц начинается с нуля заказов.
            State.MonthSoldOrders = 0f;
            State.MonthShippedOrders = 0f;

            // Поражение решаем до отчёта, чтобы экран сразу знал, что месяц последний.
            bool wasDefeated = IsDefeated;

            if (!wasDefeated)
            {
                State.Defeat = DefeatRules.Evaluate(State, _negativeMonthsLimit);
            }

            var report = new MonthReport(
                month,
                State.SalesPlan,
                State.ShipmentPlan,
                settlement,
                cashBefore,
                cashAfter,
                State.Morale,
                State.Reputation,
                State.BossTrust,
                State.NegativeMonthsInRow,
                State.Defeat);

            LastReport = report;
            MonthReported?.Invoke(report);

            if (!wasDefeated && report.Defeat != DefeatReason.None)
            {
                Defeated?.Invoke(report.Defeat);
            }
        }

        private void PlanMonth(int month)
        {
            MonthGoals goals = _goals.Get(month);

            State.SalesPlan = goals.SalesPlan;
            State.ShipmentPlan = goals.ShipmentPlan;

            if (goals.Budget > 0)
            {
                _company.Change(MetricType.Cash, goals.Budget);
            }

            MonthPlanned?.Invoke(month, goals);
        }

        private void CheckDefeat()
        {
            if (IsDefeated)
            {
                return;
            }

            DefeatReason reason = DefeatRules.Evaluate(State, _negativeMonthsLimit);

            if (reason == DefeatReason.None)
            {
                return;
            }

            State.Defeat = reason;
            Defeated?.Invoke(reason);
        }

        private IReadOnlyList<IWorker> RequireMembers()
        {
            IReadOnlyList<IWorker> members = _workforce.Members;

            if (members == null)
            {
                throw new InvalidOperationException("Штат вернул null вместо списка сотрудников.");
            }

            foreach (IWorker member in members)
            {
                if (member == null)
                {
                    throw new InvalidOperationException("В штате есть пустая запись сотрудника.");
                }

                if (member.Vacancy == null)
                {
                    throw new InvalidOperationException("У сотрудника не задана должность.");
                }

                if (member.Traits == null)
                {
                    throw new InvalidOperationException("У сотрудника не задан список черт (пустой список — это нормально, null — нет).");
                }

                if (member.Salary < 0)
                {
                    throw new InvalidOperationException("Зарплата сотрудника не может быть отрицательной.");
                }
            }

            return members;
        }

        private static int SumSalaries(IReadOnlyList<IWorker> members)
        {
            long total = 0;

            foreach (IWorker member in members)
            {
                total += member.Salary;
            }

            return (int)Math.Clamp(total, 0, int.MaxValue);
        }
    }
}
