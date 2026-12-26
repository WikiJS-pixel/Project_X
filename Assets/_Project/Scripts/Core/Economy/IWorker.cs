using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Сотрудник глазами экономики: должность, черты и зарплата. Модель Employee хранит
    /// только Id, в определения их превращает CompanyWorkforce.
    /// </summary>
    public interface IWorker
    {
        /// <summary>Должность: даёт базовую продуктивность и роль в экономике.</summary>
        VacancyDefinition Vacancy { get; }

        /// <summary>Черты сотрудника: множители продуктивности и недельная мораль.</summary>
        IReadOnlyList<TraitDefinition> Traits { get; }

        /// <summary>Зарплата за месяц. Списывается при расчёте месяца целиком, не по неделям.</summary>
        int Salary { get; }
    }
}