using System;

namespace MonstrInvest.Core
{
    /// Числа генератора кандидатов. Пока BalanceConfig не создан, передаются параметром
    /// (так же, как EconomyParameters). Позже значения переедут в BalanceConfig.
    public sealed class CandidateGenerationParameters
    {
        private const int DefaultCandidatesMin = 3;
        private const int DefaultCandidatesMax = 5;
        private const float DefaultEmbellishChance = 0.3f;
        private const int DefaultMaxEmbellished = 2;
        private const float DefaultNoPreviousJobChance = 0.2f;

        public CandidateGenerationParameters(
            int candidatesMin = DefaultCandidatesMin,
            int candidatesMax = DefaultCandidatesMax,
            float embellishChance = DefaultEmbellishChance,
            int maxEmbellishedFields = DefaultMaxEmbellished,
            float noPreviousJobChance = DefaultNoPreviousJobChance)
        {
            if (candidatesMin < 1 || candidatesMax < candidatesMin)
            {
                throw new ArgumentOutOfRangeException(nameof(candidatesMax), "Нужно 1 <= min <= max.");
            }

            if (maxEmbellishedFields < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxEmbellishedFields));
            }

            CandidatesMin = candidatesMin;
            CandidatesMax = candidatesMax;
            EmbellishChance = embellishChance;
            MaxEmbellishedFields = maxEmbellishedFields;
            NoPreviousJobChance = noPreviousJobChance;
        }

        public int CandidatesMin { get; }
        public int CandidatesMax { get; }

        /// Шанс приукрасить каждый пункт резюме (0..1).
        public float EmbellishChance { get; }

        /// Сколько пунктов максимум можно приукрасить у одного кандидата.
        public int MaxEmbellishedFields { get; }

        /// Шанс, что у кандидата это первая работа.
        public float NoPreviousJobChance { get; }
    }
}