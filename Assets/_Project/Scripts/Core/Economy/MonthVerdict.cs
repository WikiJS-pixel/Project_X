namespace MonstrInvest.Core
{
    /// <summary>Как прошёл месяц в целом: от этого зависит реплика босса в отчёте.</summary>
    public enum MonthVerdict
    {
        /// <summary>Касса не в минусе, оба плана выполнены.</summary>
        Success = 0,

        /// <summary>Касса не в минусе, но хотя бы один план провален.</summary>
        PlanMissed = 1,

        /// <summary>Касса в минусе, игра продолжается.</summary>
        CashInMinus = 2,

        /// <summary>Этот отчёт последний: игра проиграна.</summary>
        Defeat = 3,
    }
}
