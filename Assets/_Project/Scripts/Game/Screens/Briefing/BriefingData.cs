using System;
using System.Collections.Generic;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>Что показать на планёрке.</summary>
    public sealed class BriefingData
    {
        public BriefingData(int month, MonthGoals goals, int cash, IReadOnlyList<VacancyDefinition> vacancies)
        {
            Month = month;
            Goals = goals;
            Cash = cash;
            Vacancies = vacancies ?? throw new ArgumentNullException(nameof(vacancies));
        }

        public int Month { get; }

        public MonthGoals Goals { get; }

        /// <summary>Касса на начало месяца, бюджет уже начислен.</summary>
        public int Cash { get; }

        /// <summary>Открытые вакансии: экран показывает название и потолок зарплаты.</summary>
        public IReadOnlyList<VacancyDefinition> Vacancies { get; }
    }
}
