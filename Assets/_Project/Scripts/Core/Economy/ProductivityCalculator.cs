using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Продуктивность сотрудника по формуле GDD (раздел 10):
    /// P = P должности × произведение множителей черт × K морали × K синергии.
    /// </summary>
    public sealed class ProductivityCalculator
    {
        /// <summary>Синергий пока нет (альфа): множитель нейтральный.</summary>
        public const float NeutralSynergyFactor = 1f;

        private readonly EconomyParameters _parameters;

        public ProductivityCalculator(EconomyParameters parameters)
        {
            _parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
        }

        /// <summary>
        /// Множитель морали: линейно от MoraleFactorAtZero (мораль 0) до MoraleFactorAtHundred (мораль 100).
        /// Мораль вне диапазона 0–100 приводится к границе.
        /// </summary>
        public float GetMoraleFactor(int morale)
        {
            int clamped = Math.Clamp(morale, CompanyService.MinMetric, CompanyService.MaxMetric);
            float share = (float)(clamped - CompanyService.MinMetric) / (CompanyService.MaxMetric - CompanyService.MinMetric);
            return _parameters.MoraleFactorAtZero + (_parameters.MoraleFactorAtHundred - _parameters.MoraleFactorAtZero) * share;
        }

        public float Calculate(VacancyDefinition vacancy, IReadOnlyList<TraitDefinition> traits, int morale)
        {
            if (vacancy == null)
            {
                throw new ArgumentNullException(nameof(vacancy));
            }

            if (traits == null)
            {
                throw new ArgumentNullException(nameof(traits));
            }

            float productivity = vacancy.BaseProductivity;

            foreach (TraitDefinition trait in traits)
            {
                if (trait == null)
                {
                    throw new ArgumentException("В списке черт есть пустая ссылка.", nameof(traits));
                }

                productivity *= trait.GetProductivityMultiplier(vacancy);
            }

            return productivity * GetMoraleFactor(morale) * NeutralSynergyFactor;
        }
    }
}
