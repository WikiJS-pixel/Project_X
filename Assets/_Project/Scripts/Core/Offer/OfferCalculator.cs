using System;

namespace MonstrInvest.Core
{
    /// Считает зарплату в оффере по ступени и проверяет потолок босса. Состояние не меняет.
    /// Ниже минимума и около минимума считаются от MinSalary, выше ожиданий — от ExpectedSalary.
    /// Потолок босса — SalaryMax вакансии (Р-24).
    public sealed class OfferCalculator
    {
        private readonly BalanceConfig _config;

        public OfferCalculator(BalanceConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public int GetSalary(Candidate candidate, OfferTier tier)
        {
            if (candidate == null)
            {
                throw new ArgumentNullException(nameof(candidate));
            }

            int baseSalary = tier == OfferTier.AboveExpected ? candidate.ExpectedSalary : candidate.MinSalary;
            float multiplier = _config.GetOfferTierSalaryMultiplier(tier);

            return (int)Math.Round(baseSalary * multiplier, MidpointRounding.AwayFromZero);
        }

        public Offer CreateOffer(Candidate candidate, OfferTier tier)
        {
            return new Offer(candidate.Id, tier, GetSalary(candidate, tier));
        }

        /// Оффер дороже потолка босса: доверие босса упадёт (GDD, раздел 8).
        public bool ExceedsBossCeiling(Offer offer, VacancyDefinition vacancy)
        {
            if (offer == null)
            {
                throw new ArgumentNullException(nameof(offer));
            }

            if (vacancy == null)
            {
                throw new ArgumentNullException(nameof(vacancy));
            }

            return offer.Salary > vacancy.SalaryMax;
        }
    }
}
