using System;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// <summary>Множитель продуктивности черты для конкретной должности.</summary>
    [Serializable]
    public struct RoleModifier
    {
        [Tooltip("Для какой должности действует множитель.")]
        [SerializeField] private VacancyDefinition _vacancy;

        [Tooltip("Множитель продуктивности: 1 — без изменений, 1.2 — на 20% лучше, 0.8 — на 20% хуже.")]
        [Min(0f)]
        [SerializeField] private float _productivityMultiplier;

        public RoleModifier(VacancyDefinition vacancy, float productivityMultiplier)
        {
            _vacancy = vacancy;
            _productivityMultiplier = productivityMultiplier;
        }

        public VacancyDefinition Vacancy => _vacancy;
        public float ProductivityMultiplier => _productivityMultiplier;
    }
}