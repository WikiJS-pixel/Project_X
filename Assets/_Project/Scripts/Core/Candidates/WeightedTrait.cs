using System;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Черта с весом: чем больше вес, тем чаще она выпадает у этого вида.
    /// Вес 3 против веса 1 — в три раза чаще.
    /// </summary>
    [Serializable]
    public struct WeightedTrait
    {
        [SerializeField] private TraitDefinition _trait;

        [Tooltip("Вес выпадения. Больше — чаще. Минимум 1.")]
        [Min(1)]
        [SerializeField] private int _weight;

        public WeightedTrait(TraitDefinition trait, int weight)
        {
            _trait = trait;
            _weight = weight;
        }

        public TraitDefinition Trait => _trait;
        public int Weight => _weight;
    }
}