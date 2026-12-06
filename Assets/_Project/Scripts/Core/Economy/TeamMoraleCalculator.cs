using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Недельное изменение морали от черт сотрудников: сумма TeamMoraleDelta всех черт всей команды.
    /// Эффект офис-менеджера и «штрафы за бардак» сюда пока не входят: для них ещё нет чисел.
    /// </summary>
    public static class TeamMoraleCalculator
    {
        public static int CalculateWeeklyDelta(IEnumerable<TraitDefinition> teamTraits)
        {
            if (teamTraits == null)
            {
                throw new ArgumentNullException(nameof(teamTraits));
            }

            int delta = 0;

            foreach (TraitDefinition trait in teamTraits)
            {
                if (trait == null)
                {
                    throw new ArgumentException("В списке черт есть пустая ссылка.", nameof(teamTraits));
                }

                delta += trait.TeamMoraleDelta;
            }

            return delta;
        }
    }
}
