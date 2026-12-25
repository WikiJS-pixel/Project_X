using System;

namespace MonstrInvest.Core
{
    /// Числа для OfferService. Временно живут здесь, пока Антон не подтвердит их место в BalanceConfig (Р-23).
    /// Значения по умолчанию — заглушки: репутация за отказ повторяет Р-32 (0, -5, 3), остальное временное.
    public sealed class OfferSettings
    {
        public const int KindCount = 3;

        /// На сколько падает доверие босса, если оффер выше потолка (положительное число).
        public int BossTrustPenaltyOverCeiling { get; }

        /// Стартовая лояльность нового сотрудника, 0–100.
        public int StartLoyalty { get; }

        private readonly int[] _rejectionReputationDelta;

        public OfferSettings(int bossTrustPenaltyOverCeiling = 10, int startLoyalty = 50, int[] rejectionReputationDelta = null)
        {
            int[] delta = rejectionReputationDelta ?? new[] { 0, -5, 3 };

            if (delta.Length != KindCount)
            {
                throw new ArgumentException("Нужно ровно три значения: Template, Silence, Feedback.", nameof(rejectionReputationDelta));
            }

            BossTrustPenaltyOverCeiling = Math.Max(0, bossTrustPenaltyOverCeiling);
            StartLoyalty = startLoyalty;
            _rejectionReputationDelta = (int[])delta.Clone();
        }

        public int GetRejectionReputationDelta(RejectionKind kind)
        {
            return _rejectionReputationDelta[(int)kind];
        }
    }
}
