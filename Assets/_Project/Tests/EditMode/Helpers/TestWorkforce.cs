using System.Collections.Generic;
using MonstrInvest.Core;

namespace MonstrInvest.Tests
{
    /// <summary>Сотрудник для тестов: должность, черты и зарплата задаются прямо.</summary>
    internal sealed class TestWorker : IWorker
    {
        public TestWorker(VacancyDefinition vacancy, int salary, params TraitDefinition[] traits)
        {
            Vacancy = vacancy;
            Salary = salary;
            Traits = traits ?? new TraitDefinition[0];
        }

        public VacancyDefinition Vacancy { get; set; }

        public IReadOnlyList<TraitDefinition> Traits { get; set; }

        public int Salary { get; set; }
    }

    /// <summary>
    /// Штат для тестов. Список можно менять между неделями — месячный цикл спрашивает
    /// состав заново каждую неделю, так что это имитирует найм и увольнение.
    /// </summary>
    internal sealed class TestWorkforce : IWorkforce
    {
        public TestWorkforce(params IWorker[] members)
        {
            Items = new List<IWorker>(members ?? new IWorker[0]);
        }

        public List<IWorker> Items { get; }

        public IReadOnlyList<IWorker> Members => Items;
    }
}
