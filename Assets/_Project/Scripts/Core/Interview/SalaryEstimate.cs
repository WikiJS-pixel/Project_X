using System;

namespace MonstrInvest.Core
{
    /// <summary>Что игрок знает о сумме: от Min до Max включительно. Точная сумма, если они равны.</summary>
    public readonly struct SalaryEstimate
    {
        public SalaryEstimate(int min, int max)
        {
            if (min < 0 || max < min)
            {
                throw new ArgumentException($"Неверный диапазон зарплаты: {min}–{max}.");
            }

            Min = min;
            Max = max;
        }

        public int Min { get; }

        public int Max { get; }

        public bool IsExact => Min == Max;

        /// <summary>Диапазон для ступени оффера: оценка минимума, умноженная на множитель ступени.</summary>
        public SalaryEstimate Multiply(float multiplier)
        {
            return new SalaryEstimate(Scale(Min, multiplier), Scale(Max, multiplier));
        }

        // Округление как у OfferCalculator: от половины вверх (Р-30).
        private static int Scale(int value, float multiplier)
        {
            return (int)Math.Round(value * multiplier, MidpointRounding.AwayFromZero);
        }
    }
}
