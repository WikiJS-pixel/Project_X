namespace MonstrInvest.Core
{
    /// <summary>
    /// На что должность влияет в экономике (GDD, раздел 5, колонка «Влияет на»).
    /// Должности без прямого влияния на числа (пока) остаются None.
    /// </summary>
    public enum EconomyRole
    {
        None = 0,

        /// <summary>Продажи: даёт «Продано».</summary>
        Sales = 1,

        /// <summary>Отгрузка: даёт «Отгружено».</summary>
        Shipping = 2,

        /// <summary>Мораль (офис-менеджер): эффект подключим вместе с правилами морали.</summary>
        Morale = 3,
    }
}
