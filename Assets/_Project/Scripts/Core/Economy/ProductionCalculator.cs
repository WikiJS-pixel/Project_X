using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Выпуск за неделю: продажи (Sales) дают «Продано», отгрузка (Shipping) даёт «Отгружено».
    /// Остальные роли на заказы не влияют.
    /// </summary>
    public sealed class ProductionCalculator
    {
        private readonly EconomyParameters _parameters;

        public ProductionCalculator(EconomyParameters parameters)
        {
            _parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
        }

        public WeeklyProduction CalculateWeek(IReadOnlyList<WorkerOutput> workers)
        {
            if (workers == null)
            {
                throw new ArgumentNullException(nameof(workers));
            }

            float sold = 0f;
            float shipped = 0f;

            foreach (WorkerOutput worker in workers)
            {
                float orders = worker.Productivity * _parameters.OrdersPerProductivityPoint;

                if (worker.Role == EconomyRole.Sales)
                {
                    sold += orders;
                }
                else if (worker.Role == EconomyRole.Shipping)
                {
                    shipped += orders;
                }
            }

            return new WeeklyProduction(sold, shipped);
        }
    }
}
