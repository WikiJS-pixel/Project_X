namespace MonstrInvest.Core
{
    /// <summary>Почему игра проиграна (GDD, раздел 10). None — игра продолжается.</summary>
    public enum DefeatReason
    {
        None = 0,

        /// <summary>Касса ушла в минус в нескольких месячных отчётах подряд.</summary>
        NegativeCashMonths = 1,

        /// <summary>Доверие босса упало до нуля: «тебя уволили».</summary>
        BossTrustLost = 2,
    }
}
