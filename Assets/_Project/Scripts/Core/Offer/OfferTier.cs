namespace MonstrInvest.Core
{
    /// Ступень оффера (GDD, раздел 8). Порядок значений важен: по нему BalanceConfig хранит множители.
    public enum OfferTier
    {
        BelowMin,
        AroundMin,
        AboveExpected,
    }
}
