using System;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// Нанятый сотрудник. Поля — по Docs/data-model.md, раздел 5.
    [Serializable]
    public sealed class Employee
    {
        public const int MinLoyalty = 0;
        public const int MaxLoyalty = 100;

        [SerializeField] private string _id;
        [SerializeField] private Candidate _candidateSnapshot;
        [SerializeField] private int _salary;
        [SerializeField] private OfferTier _offerTier;
        [SerializeField] private int _hiredWeek;
        [SerializeField] private int _loyalty;

        public Employee(string id, Candidate candidateSnapshot, int salary, OfferTier offerTier, int hiredWeek, int loyalty)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Id сотрудника не может быть пустым.", nameof(id));
            }

            if (hiredWeek < GameCalendar.FirstWeek)
            {
                throw new ArgumentOutOfRangeException(nameof(hiredWeek), "Неделя найма не может быть раньше первой.");
            }

            _id = id;
            _candidateSnapshot = candidateSnapshot ?? throw new ArgumentNullException(nameof(candidateSnapshot));
            _salary = salary;
            _offerTier = offerTier;
            _hiredWeek = hiredWeek;
            _loyalty = Math.Clamp(loyalty, MinLoyalty, MaxLoyalty);
        }

        public string Id => _id;
        public Candidate CandidateSnapshot => _candidateSnapshot;
        public int Salary => _salary;
        public OfferTier OfferTier => _offerTier;
        public int HiredWeek => _hiredWeek;

        /// 0–100.
        public int Loyalty => _loyalty;
    }
}