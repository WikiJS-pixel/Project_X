using System;
using MonstrInvest.Core;

namespace MonstrInvest.Tests
{
    /// <summary>Сотрудники для тестов: важны Id, должность, черты и зарплата, остальное — заглушки.</summary>
    internal static class TestEmployees
    {
        private const int StartLoyalty = 50;

        public static Employee Create(
            string employeeId,
            string candidateId,
            string vacancyId = "vacancy_test",
            int salary = 100,
            params string[] traitIds)
        {
            var candidate = new Candidate(
                id: candidateId,
                speciesId: "species_test",
                nameKey: "name.test.01",
                vacancyId: vacancyId,
                traitIds: traitIds,
                motivation: Motivation.Money,
                expectedSalary: salary,
                minSalary: salary,
                productivity: 1f,
                embellishedFields: Array.Empty<ResumeField>(),
                hasPreviousJob: false,
                claimedExperienceYears: 0,
                claimedEducationKey: "education.test.name",
                lastCompanyKey: string.Empty,
                realExperienceYears: 0,
                realEducationKey: "education.test.name");

            return new Employee(employeeId, candidate, salary, OfferTier.AroundMin, GameCalendar.FirstWeek, StartLoyalty);
        }
    }
}
