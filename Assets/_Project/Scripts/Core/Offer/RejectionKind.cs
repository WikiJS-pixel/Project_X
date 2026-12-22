namespace MonstrInvest.Core
{
    /// Способ отказа кандидату (GDD, раздел 8). Порядок значений важен: по нему BalanceConfig хранит изменения репутации.
    public enum RejectionKind
    {
        Template,
        Silence,
        Feedback,
    }
}
