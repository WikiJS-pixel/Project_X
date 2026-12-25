using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// Оффер, найм и отказы. Единственный, кто меняет списки сотрудников и отказов.
    /// Метрики компании меняет через переданный делегат (в игре это CompanyService.Change),
    /// поэтому файлы CompanyState и CompanyService пока не нужны.
    public sealed class OfferService
    {
        private const string EmployeeIdPrefix = "emp_";
        private const string EmployeeIdFormat = "D4";

        private readonly OfferCalculator _calculator;
        private readonly Action<MetricType, int> _changeMetric;
        private readonly Func<int> _getWeek;
        private readonly OfferSettings _settings;
        private readonly List<Employee> _employees = new List<Employee>();
        private readonly List<Rejection> _rejections = new List<Rejection>();
        private int _issuedEmployees;

        public OfferService(
            OfferCalculator calculator,
            Action<MetricType, int> changeMetric,
            Func<int> getWeek,
            OfferSettings settings = null)
        {
            _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
            _changeMetric = changeMetric ?? throw new ArgumentNullException(nameof(changeMetric));
            _getWeek = getWeek ?? throw new ArgumentNullException(nameof(getWeek));
            _settings = settings ?? new OfferSettings();
        }

        public IReadOnlyList<Employee> Employees => _employees;
        public IReadOnlyList<Rejection> Rejections => _rejections;

        /// Кандидат нанят. Вызывается после того, как сотрудник уже в списке.
        public event Action<Employee> CandidateHired;

        /// Кандидату отказано. Метрики уже изменены.
        public event Action<Rejection> CandidateRejected;

        /// Показывает оффер без изменений состояния: для подписи на кнопке.
        public Offer Preview(Candidate candidate, OfferTier tier)
        {
            if (candidate == null)
            {
                throw new ArgumentNullException(nameof(candidate));
            }

            return _calculator.CreateOffer(candidate, tier);
        }

        /// Делает оффер выбранному кандидату раунда.
        /// Если кандидат согласен, он нанят, а остальным в раунде отказано видом rejectionKind.
        public OfferStatus MakeOffer(
            IReadOnlyList<Candidate> roundCandidates,
            string candidateId,
            OfferTier tier,
            VacancyDefinition vacancy,
            RejectionKind rejectionKind)
        {
            if (roundCandidates == null)
            {
                throw new ArgumentNullException(nameof(roundCandidates));
            }

            if (vacancy == null)
            {
                throw new ArgumentNullException(nameof(vacancy));
            }

            Candidate chosen = Find(roundCandidates, candidateId);

            if (chosen == null)
            {
                return OfferStatus.UnknownCandidate;
            }

            if (IsHired(chosen.Id))
            {
                return OfferStatus.AlreadyHired;
            }

            Offer offer = _calculator.CreateOffer(chosen, tier);

            if (offer.Salary < chosen.MinSalary)
            {
                return OfferStatus.Declined;
            }

            bool overCeiling = _calculator.ExceedsBossCeiling(offer, vacancy);

            _issuedEmployees++;
            var employee = new Employee(
                EmployeeIdPrefix + _issuedEmployees.ToString(EmployeeIdFormat),
                chosen,
                offer.Salary,
                tier,
                _getWeek(),
                _settings.StartLoyalty);
            _employees.Add(employee);

            if (overCeiling && _settings.BossTrustPenaltyOverCeiling > 0)
            {
                _changeMetric(MetricType.BossTrust, -_settings.BossTrustPenaltyOverCeiling);
            }

            CandidateHired?.Invoke(employee);
            RejectOthers(roundCandidates, chosen.Id, rejectionKind);

            return overCeiling ? OfferStatus.HiredOverCeiling : OfferStatus.Hired;
        }

        public bool IsHired(string candidateId)
        {
            foreach (Employee employee in _employees)
            {
                if (employee.CandidateSnapshot.Id == candidateId)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsRejected(string candidateId)
        {
            foreach (Rejection rejection in _rejections)
            {
                if (rejection.CandidateId == candidateId)
                {
                    return true;
                }
            }

            return false;
        }

        private void RejectOthers(IReadOnlyList<Candidate> round, string hiredId, RejectionKind kind)
        {
            foreach (Candidate candidate in round)
            {
                if (candidate.Id == hiredId || IsHired(candidate.Id) || IsRejected(candidate.Id))
                {
                    continue;
                }

                var rejection = new Rejection(candidate.Id, kind);
                _rejections.Add(rejection);

                int delta = _settings.GetRejectionReputationDelta(kind);

                if (delta != 0)
                {
                    _changeMetric(MetricType.Reputation, delta);
                }

                CandidateRejected?.Invoke(rejection);
            }
        }

        private static Candidate Find(IReadOnlyList<Candidate> candidates, string candidateId)
        {
            if (string.IsNullOrWhiteSpace(candidateId))
            {
                return null;
            }

            foreach (Candidate candidate in candidates)
            {
                if (candidate.Id == candidateId)
                {
                    return candidate;
                }
            }

            return null;
        }
    }
}
