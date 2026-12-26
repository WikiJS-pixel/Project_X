using System.Collections.Generic;
using System.Reflection;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEngine;

namespace MonstrInvest.Tests
{
    public class OfferServiceTests
    {
        private OfferCalculator _calculator;
        private OfferService _service;
        private List<Candidate> _round;
        private VacancyDefinition _vacancy;
        private readonly List<(MetricType metric, int delta)> _changes = new List<(MetricType, int)>();
        private int _week = 7;

        [SetUp]
        public void SetUp()
        {
            _changes.Clear();
            _calculator = new OfferCalculator(ScriptableObject.CreateInstance<BalanceConfig>());
            _service = new OfferService(_calculator, (m, d) => _changes.Add((m, d)), () => _week, new OfferSettings(10, 50, new[] { -1, -3, 0 }));
            _vacancy = MakeVacancy(50, 100000);
            _round = new List<Candidate> { MakeCandidate("cand0001"), MakeCandidate("cand0002"), MakeCandidate("cand0003") };
        }

        [Test]
        public void AboveExpected_HiresAndRejectsOthers()
        {
            OfferStatus status = _service.MakeOffer(_round, "cand0001", OfferTier.AboveExpected, _vacancy, RejectionKind.Template);

            Assert.AreEqual(OfferStatus.Hired, status);
            Assert.AreEqual(1, _service.Employees.Count);
            Assert.AreEqual("emp_0001", _service.Employees[0].Id);
            Assert.AreEqual(_week, _service.Employees[0].HiredWeek);
            Assert.AreEqual(50, _service.Employees[0].Loyalty);
            Assert.AreEqual(2, _service.Rejections.Count);
            Assert.IsFalse(System.Linq.Enumerable.Any(_service.Rejections, r => r.CandidateId == "cand0001"));
        }

        [Test]
        public void Salary_MatchesCalculator()
        {
            _service.MakeOffer(_round, "cand0001", OfferTier.AboveExpected, _vacancy, RejectionKind.Template);

            Assert.AreEqual(_calculator.GetSalary(_round[0], OfferTier.AboveExpected), _service.Employees[0].Salary);
        }

        [Test]
        public void OverCeiling_HiresButLowersBossTrust()
        {
            VacancyDefinition cheap = MakeVacancy(0, 1);

            OfferStatus status = _service.MakeOffer(_round, "cand0001", OfferTier.AboveExpected, cheap, RejectionKind.Silence);

            Assert.AreEqual(OfferStatus.HiredOverCeiling, status);
            Assert.Contains((MetricType.BossTrust, -10), _changes);
        }

        [Test]
        public void RejectionKind_ChangesReputationPerRejected()
        {
            _service.MakeOffer(_round, "cand0001", OfferTier.AboveExpected, _vacancy, RejectionKind.Silence);

            Assert.AreEqual(2, _changes.FindAll(c => c.metric == MetricType.Reputation && c.delta == -3).Count);
        }

        [Test]
        public void FeedbackRejection_DoesNotChangeReputationByDefault()
        {
            _service.MakeOffer(_round, "cand0001", OfferTier.AboveExpected, _vacancy, RejectionKind.Feedback);

            Assert.IsFalse(_changes.Exists(c => c.metric == MetricType.Reputation));
        }

        [Test]
        public void BelowMinimum_DeclinedChangesNothing()
        {
            Assume.That(_calculator.GetSalary(_round[0], OfferTier.BelowMin) < _round[0].MinSalary);

            OfferStatus status = _service.MakeOffer(_round, "cand0001", OfferTier.BelowMin, _vacancy, RejectionKind.Template);

            Assert.AreEqual(OfferStatus.Declined, status);
            Assert.AreEqual(0, _service.Employees.Count);
            Assert.AreEqual(0, _service.Rejections.Count);
            Assert.AreEqual(0, _changes.Count);
        }

        [Test]
        public void SecondOffer_ToSameCandidate_IsBlocked()
        {
            _service.MakeOffer(_round, "cand0001", OfferTier.AboveExpected, _vacancy, RejectionKind.Template);

            Assert.AreEqual(OfferStatus.AlreadyHired,
                _service.MakeOffer(_round, "cand0001", OfferTier.AboveExpected, _vacancy, RejectionKind.Template));
            Assert.AreEqual(1, _service.Employees.Count);
        }

        [Test]
        public void NextRound_DoesNotRejectTwice()
        {
            _service.MakeOffer(_round, "cand0001", OfferTier.AboveExpected, _vacancy, RejectionKind.Template);

            var nextRound = new List<Candidate> { _round[1], MakeCandidate("cand0004"), MakeCandidate("cand0005") };
            _service.MakeOffer(nextRound, "cand0004", OfferTier.AboveExpected, _vacancy, RejectionKind.Template);

            Assert.AreEqual(2, _service.Employees.Count);
            Assert.AreEqual("emp_0002", _service.Employees[1].Id);
            Assert.AreEqual(3, _service.Rejections.Count);
        }

        [Test]
        public void UnknownOrEmptyId_ReturnsUnknown()
        {
            Assert.AreEqual(OfferStatus.UnknownCandidate,
                _service.MakeOffer(_round, "nope", OfferTier.AboveExpected, _vacancy, RejectionKind.Template));
            Assert.AreEqual(OfferStatus.UnknownCandidate,
                _service.MakeOffer(_round, "", OfferTier.AboveExpected, _vacancy, RejectionKind.Template));
        }

        [Test]
        public void Events_AreRaised()
        {
            int hired = 0;
            int rejected = 0;
            _service.CandidateHired += _ => hired++;
            _service.CandidateRejected += _ => rejected++;

            _service.MakeOffer(_round, "cand0001", OfferTier.AboveExpected, _vacancy, RejectionKind.Template);

            Assert.AreEqual(1, hired);
            Assert.AreEqual(2, rejected);
        }

        private static Candidate MakeCandidate(string id)
        {
            return new Candidate(
                id, "species_zombie", "name.test", "vacancy_sales", new[] { "trait_pedant" },
                Motivation.Money, 120, 100, 1f, new List<ResumeField>(), true,
                3, "education.college.name", "company.01.name", 3, "education.college.name");
        }

        private static VacancyDefinition MakeVacancy(int min, int max)
        {
            var vacancy = ScriptableObject.CreateInstance<VacancyDefinition>();
            SetField(vacancy, "_salaryMin", min);
            SetField(vacancy, "_salaryMax", max);
            return vacancy;
        }

        private static void SetField(object target, string name, object value)
        {
            target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
