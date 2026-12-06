namespace MonstrInvest.Core
{
    /// <summary>Сколько заказов продано и отгружено. Дробные: округляем только при расчёте месяца.</summary>
    public readonly struct WeeklyProduction
    {
        public WeeklyProduction(float soldOrders, float shippedOrders)
        {
            SoldOrders = soldOrders;
            ShippedOrders = shippedOrders;
        }

        public float SoldOrders { get; }

        public float ShippedOrders { get; }

        /// <summary>Складывает выпуск (например, неделю к уже накопленному за месяц).</summary>
        public WeeklyProduction Plus(WeeklyProduction other)
        {
            return new WeeklyProduction(SoldOrders + other.SoldOrders, ShippedOrders + other.ShippedOrders);
        }
    }
}
