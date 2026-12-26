using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Штат компании для экономики: берёт сотрудников из CompanyState и находит по Id
    /// их должность и черты. Когда появится ContentDatabase, определения будет давать она.
    /// </summary>
    public sealed class CompanyWorkforce : IWorkforce
    {
        private readonly CompanyState _state;
        private readonly Dictionary<string, VacancyDefinition> _vacancies = new Dictionary<string, VacancyDefinition>();
        private readonly Dictionary<string, TraitDefinition> _traits = new Dictionary<string, TraitDefinition>();

        public CompanyWorkforce(
            CompanyState state,
            IEnumerable<VacancyDefinition> vacancies,
            IEnumerable<TraitDefinition> traits)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));

            if (vacancies == null)
            {
                throw new ArgumentNullException(nameof(vacancies));
            }

            if (traits == null)
            {
                throw new ArgumentNullException(nameof(traits));
            }

            foreach (VacancyDefinition vacancy in vacancies)
            {
                if (vacancy == null)
                {
                    throw new ArgumentException("В списке должностей есть пустая ссылка.", nameof(vacancies));
                }

                AddDefinition(_vacancies, vacancy.Id, vacancy, nameof(vacancies));
            }

            foreach (TraitDefinition trait in traits)
            {
                if (trait == null)
                {
                    throw new ArgumentException("В списке черт есть пустая ссылка.", nameof(traits));
                }

                AddDefinition(_traits, trait.Id, trait, nameof(traits));
            }
        }

        /// <summary>Штат на момент обращения: список собирается заново при каждом чтении.</summary>
        public IReadOnlyList<IWorker> Members
        {
            get
            {
                var members = new List<IWorker>(_state.Employees.Count);

                foreach (Employee employee in _state.Employees)
                {
                    members.Add(CreateWorker(employee));
                }

                return members;
            }
        }

        private Worker CreateWorker(Employee employee)
        {
            Candidate candidate = employee.CandidateSnapshot;
            VacancyDefinition vacancy = Find(_vacancies, candidate.VacancyId, "должность", employee);
            var traits = new List<TraitDefinition>(candidate.TraitIds.Count);

            foreach (string traitId in candidate.TraitIds)
            {
                traits.Add(Find(_traits, traitId, "черта", employee));
            }

            return new Worker(vacancy, traits, employee.Salary);
        }

        private static void AddDefinition<T>(Dictionary<string, T> definitions, string id, T definition, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("У определения не заполнен Id.", parameterName);
            }

            if (definitions.ContainsKey(id))
            {
                throw new ArgumentException($"Id {id} встречается дважды.", parameterName);
            }

            definitions.Add(id, definition);
        }

        private static T Find<T>(Dictionary<string, T> definitions, string id, string kind, Employee employee)
        {
            if (string.IsNullOrEmpty(id) || !definitions.TryGetValue(id, out T definition))
            {
                throw new InvalidOperationException($"Сотрудник {employee.Id}: не найдена {kind} с Id '{id}'.");
            }

            return definition;
        }

        private sealed class Worker : IWorker
        {
            public Worker(VacancyDefinition vacancy, IReadOnlyList<TraitDefinition> traits, int salary)
            {
                Vacancy = vacancy;
                Traits = traits;
                Salary = salary;
            }

            public VacancyDefinition Vacancy { get; }

            public IReadOnlyList<TraitDefinition> Traits { get; }

            public int Salary { get; }
        }
    }
}
