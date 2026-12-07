using System;

namespace MonstrInvest.Core
{
    /// <summary>Что даёт одному сотруднику его работа: роль в экономике и готовая продуктивность.</summary>
    public readonly struct WorkerOutput
    {
        public WorkerOutput(EconomyRole role, float productivity)
        {
            if (productivity < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(productivity), "Продуктивность не может быть отрицательной.");
            }

            Role = role;
            Productivity = productivity;
        }

        public EconomyRole Role { get; }

        public float Productivity { get; }
    }
}
