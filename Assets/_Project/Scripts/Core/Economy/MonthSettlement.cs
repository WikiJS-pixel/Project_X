namespace MonstrInvest.Core
{
    /// <summary>
    /// Итог месяца в деньгах. «События» сюда не входят: они меняют кассу сразу, когда случаются.
    /// </summary>
    public readonly struct MonthSettlement
    {
        public MonthSettlement(int soldOrders, int shippedOrders, int deliveredOrders, int revenue, int salaries, int rent)
        {
            SoldOrders = soldOrders;
            ShippedOrders = shippedOrders;
            DeliveredOrders = deliveredOrders;
            Revenue = revenue;
            Salaries = salaries;
            Rent = rent;
        }

        /// <summary>Продано целых заказов.</summary>
        public int SoldOrders { get; }

        /// <summary>Отгружено целых заказов.</summary>
        public int ShippedOrders { get; }

        /// <summary>Доставлено: меньшее из проданного и отгруженного. Только по ним есть выручка.</summary>
        public int DeliveredOrders { get; }

        public int Revenue { get; }

        public int Salaries { get; }

        public int Rent { get; }

        /// <summary>Выручка минус зарплаты и аренда. Может быть отрицательной.</summary>
        public int Net => Revenue - Salaries - Rent;
    }
}
