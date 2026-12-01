namespace MonstrInvest.Core
{
    /// <summary>Можно ли задать вопрос, а если нет, то почему. Экран по нему блокирует кнопку.</summary>
    public enum AskStatus
    {
        Ok,
        NoRound,
        UnknownCandidate,
        NoPreviousJob,
        AlreadyAsked,
        NotEnoughSlots,
    }
}
