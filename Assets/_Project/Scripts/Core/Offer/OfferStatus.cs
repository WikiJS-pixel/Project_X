namespace MonstrInvest.Core
{
    public enum OfferStatus
    {
        /// Кандидат принял оффер и нанят, остальным отказано.
        Hired = 0,

        /// Нанят, но оффер выше потолка босса: доверие босса упало.
        HiredOverCeiling = 1,

        /// Зарплата ниже минимума кандидата: он отказался, ничего не изменилось.
        Declined = 2,

        UnknownCandidate = 3,
        AlreadyHired = 4,
    }
}
