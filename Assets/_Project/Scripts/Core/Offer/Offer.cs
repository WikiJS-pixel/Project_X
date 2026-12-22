using System;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// Оффер выбранному кандидату. Поля — по Docs/data-model.md, раздел 5.
    [Serializable]
    public sealed class Offer
    {
        [SerializeField] private string _candidateId;
        [SerializeField] private OfferTier _tier;
        [SerializeField] private int _salary;

        public Offer(string candidateId, OfferTier tier, int salary)
        {
            if (string.IsNullOrWhiteSpace(candidateId))
            {
                throw new ArgumentException("Id кандидата не может быть пустым.", nameof(candidateId));
            }

            if (salary < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(salary), "Зарплата не может быть отрицательной.");
            }

            _candidateId = candidateId;
            _tier = tier;
            _salary = salary;
        }

        public string CandidateId => _candidateId;
        public OfferTier Tier => _tier;
        public int Salary => _salary;
    }
}
