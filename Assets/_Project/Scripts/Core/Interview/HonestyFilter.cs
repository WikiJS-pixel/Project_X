namespace MonstrInvest.Core
{
    /// <summary>
    /// Условие честности кандидата, при котором фрагмент сигнала черты может быть выбран.
    /// </summary>
    public enum HonestyFilter
    {
        Any = 0,
        OnlyWhenLying = 1,
        OnlyWhenHonest = 2,
    }
}