using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Какие должности сейчас открыты: доступны на этапе компании и никем не заняты.
    /// </summary>
    public static class OpenVacancies
    {
        public static List<VacancyDefinition> Find(CompanyState state, IReadOnlyList<VacancyDefinition> vacancies)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (vacancies == null)
            {
                throw new ArgumentNullException(nameof(vacancies));
            }

            var open = new List<VacancyDefinition>();

            foreach (VacancyDefinition vacancy in vacancies)
            {
                if (vacancy.Stage <= state.Stage && !IsTaken(state, vacancy.Id))
                {
                    open.Add(vacancy);
                }
            }

            return open;
        }

        private static bool IsTaken(CompanyState state, string vacancyId)
        {
            foreach (Employee employee in state.Employees)
            {
                if (employee.CandidateSnapshot.VacancyId == vacancyId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
