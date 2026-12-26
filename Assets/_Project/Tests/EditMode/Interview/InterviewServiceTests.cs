using System;
using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEngine;

namespace MonstrInvest.Tests
{
    public sealed class InterviewServiceTests
    {
        private const string VacancyId = "vacancy_sales";
        private const string CandidateA = "cand_0001";
        private const string CandidateB = "cand_0002";
        private const string UnknownCandidateId = "cand_9999";

        private const int CheapCost = 1;
        private const int ExpensiveCost = 2;
        private const int CandidateCountInRound = 2;

        private const string AnswerKey = "answer.test.01";
        private const Reaction AnswerReaction = Reaction.Nervous;

        // Заглушка вместо подбора ответа: всегда один и тот же ответ.
        private sealed class FakeAnswerSource : IAnswerSource
        {
            public InterviewAnswer GetAnswer(string candidateId, QuestionTypeDefinition questionType)
            {
                return new InterviewAnswer(AnswerKey, AnswerReaction);
            }
        }

        private readonly List<ScriptableObject> _created = new List<ScriptableObject>();

        private InterviewService _service;

        [SetUp]
        public void SetUp()
        {
            _service = new InterviewService(new FakeAnswerSource());
        }

        [TearDown]
        public void TearDown()
        {
            foreach (ScriptableObject created in _created)
            {
                UnityEngine.Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        private QuestionTypeDefinition Question(string id, int slotCost, bool requiresPreviousJob = false)
        {
            QuestionTypeDefinition definition = TestDefinitions.CreateQuestionType(id, slotCost, requiresPreviousJob);
            _created.Add(definition);
            return definition;
        }

        private void StartDefaultRound()
        {
            _service.StartRound(VacancyId, new[] { CandidateA, CandidateB });
        }

        [Test]
        public void StartRound_GivesSlotsPerCandidate()
        {
            StartDefaultRound();

            Assert.AreEqual(SlotsPerCandidateTotal(CandidateCountInRound), _service.Round.SlotsTotal);
            Assert.AreEqual(_service.Round.SlotsTotal, _service.Round.SlotsLeft);
        }

        private static int SlotsPerCandidateTotal(int candidateCount)
        {
            return InterviewService.SlotsPerCandidate * candidateCount;
        }

        [Test]
        public void StartRound_WhenNoCandidates_Throws()
        {
            Assert.Throws<ArgumentException>(() => _service.StartRound(VacancyId, new string[0]));
        }

        [Test]
        public void StartRound_WhenCandidatesRepeat_Throws()
        {
            Assert.Throws<ArgumentException>(() => _service.StartRound(VacancyId, new[] { CandidateA, CandidateA }));
        }

        [Test]
        public void StartRound_RaisesEventAndClearsPreviousNotes()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);
            StartDefaultRound();
            _service.Ask(CandidateA, skills, true);
            int raised = 0;
            _service.RoundStarted += () => raised++;

            StartDefaultRound();

            Assert.AreEqual(1, raised);
            Assert.IsEmpty(_service.Round.Notes);
        }

        [Test]
        public void Ask_SpendsSlotsByQuestionCost()
        {
            QuestionTypeDefinition cheap = Question("question_skills", CheapCost);
            QuestionTypeDefinition expensive = Question("question_practical", ExpensiveCost);
            StartDefaultRound();
            int slotsBefore = _service.Round.SlotsLeft;

            _service.Ask(CandidateA, cheap, true);
            _service.Ask(CandidateB, expensive, true);

            Assert.AreEqual(slotsBefore - CheapCost - ExpensiveCost, _service.Round.SlotsLeft);
        }

        [Test]
        public void Ask_AddsNoteWithAnswerAndNoMark()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);
            StartDefaultRound();

            AskStatus status = _service.Ask(CandidateA, skills, true);

            Assert.AreEqual(AskStatus.Ok, status);
            Assert.AreEqual(1, _service.Round.Notes.Count);
            NoteEntry note = _service.Round.Notes[0];
            Assert.AreEqual(CandidateA, note.CandidateId);
            Assert.AreEqual(skills.Id, note.QuestionTypeId);
            Assert.AreEqual(AnswerKey, note.TextKey);
            Assert.AreEqual(AnswerReaction, note.Reaction);
            Assert.AreEqual(PlayerMark.None, note.PlayerMark);
        }

        [Test]
        public void Ask_RaisesQuestionAskedWithNote()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);
            StartDefaultRound();
            NoteEntry received = null;
            _service.QuestionAsked += note => received = note;

            _service.Ask(CandidateA, skills, true);

            Assert.AreSame(_service.Round.Notes[0], received);
        }

        [Test]
        public void Ask_WhenSameTypeAskedTwice_ReturnsAlreadyAskedAndSpendsNothing()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);
            StartDefaultRound();
            _service.Ask(CandidateA, skills, true);
            int slotsAfterFirst = _service.Round.SlotsLeft;

            AskStatus status = _service.Ask(CandidateA, skills, true);

            Assert.AreEqual(AskStatus.AlreadyAsked, status);
            Assert.AreEqual(slotsAfterFirst, _service.Round.SlotsLeft);
            Assert.AreEqual(1, _service.Round.Notes.Count);
        }

        [Test]
        public void Ask_WhenSameTypeForAnotherCandidate_IsAllowed()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);
            StartDefaultRound();
            _service.Ask(CandidateA, skills, true);

            AskStatus status = _service.Ask(CandidateB, skills, true);

            Assert.AreEqual(AskStatus.Ok, status);
        }

        [Test]
        public void Ask_WhenNotEnoughSlots_ReturnsNotEnoughSlotsAndSpendsNothing()
        {
            // Пул из двух слотов: дорогой вопрос съедает его целиком.
            QuestionTypeDefinition expensive = Question("question_practical", ExpensiveCost);
            QuestionTypeDefinition cheap = Question("question_skills", CheapCost);
            _service.StartRound(VacancyId, new[] { CandidateA });
            _service.Ask(CandidateA, expensive, true);

            AskStatus status = _service.Ask(CandidateA, cheap, true);

            Assert.AreEqual(AskStatus.NotEnoughSlots, status);
            Assert.AreEqual(0, _service.Round.SlotsLeft);
            Assert.AreEqual(1, _service.Round.Notes.Count);
        }

        [Test]
        public void Ask_SlotsArePoolSharedBetweenCandidates()
        {
            // Весь пул (по 2 слота на двоих) можно потратить на одного кандидата.
            QuestionTypeDefinition first = Question("question_skills", CheapCost);
            QuestionTypeDefinition second = Question("question_situational", CheapCost);
            QuestionTypeDefinition third = Question("question_personal", CheapCost);
            QuestionTypeDefinition fourth = Question("question_salary", CheapCost);
            StartDefaultRound();

            Assert.AreEqual(AskStatus.Ok, _service.Ask(CandidateA, first, true));
            Assert.AreEqual(AskStatus.Ok, _service.Ask(CandidateA, second, true));
            Assert.AreEqual(AskStatus.Ok, _service.Ask(CandidateA, third, true));
            Assert.AreEqual(AskStatus.Ok, _service.Ask(CandidateA, fourth, true));
            Assert.AreEqual(0, _service.Round.SlotsLeft);
        }

        [Test]
        public void Ask_WhenPreviousJobRequiredButMissing_ReturnsNoPreviousJob()
        {
            QuestionTypeDefinition referenceCall = Question("question_reference_call", ExpensiveCost, true);
            StartDefaultRound();
            int slotsBefore = _service.Round.SlotsLeft;

            AskStatus status = _service.Ask(CandidateA, referenceCall, false);

            Assert.AreEqual(AskStatus.NoPreviousJob, status);
            Assert.AreEqual(slotsBefore, _service.Round.SlotsLeft);
        }

        [Test]
        public void Ask_WhenCandidateNotInRound_ReturnsUnknownCandidate()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);
            StartDefaultRound();

            Assert.AreEqual(AskStatus.UnknownCandidate, _service.Ask(UnknownCandidateId, skills, true));
        }

        [Test]
        public void Ask_WhenRoundNotStarted_ReturnsNoRound()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);

            Assert.AreEqual(AskStatus.NoRound, _service.Ask(CandidateA, skills, true));
        }

        [Test]
        public void CheckAsk_DoesNotChangeState()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);
            StartDefaultRound();
            int slotsBefore = _service.Round.SlotsLeft;

            AskStatus status = _service.CheckAsk(CandidateA, skills, true);

            Assert.AreEqual(AskStatus.Ok, status);
            Assert.AreEqual(slotsBefore, _service.Round.SlotsLeft);
            Assert.IsEmpty(_service.Round.Notes);
        }

        [Test]
        public void SetMark_ChangesMarkAndRaisesEvent()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);
            StartDefaultRound();
            _service.Ask(CandidateA, skills, true);
            NoteEntry received = null;
            _service.MarkChanged += note => received = note;

            _service.SetMark(CandidateA, skills.Id, PlayerMark.Plus);

            Assert.AreEqual(PlayerMark.Plus, _service.Round.Notes[0].PlayerMark);
            Assert.AreSame(_service.Round.Notes[0], received);
        }

        [Test]
        public void SetMark_WhenSameMark_DoesNotRaiseEvent()
        {
            QuestionTypeDefinition skills = Question("question_skills", CheapCost);
            StartDefaultRound();
            _service.Ask(CandidateA, skills, true);
            _service.SetMark(CandidateA, skills.Id, PlayerMark.Minus);
            int raised = 0;
            _service.MarkChanged += note => raised++;

            _service.SetMark(CandidateA, skills.Id, PlayerMark.Minus);

            Assert.AreEqual(0, raised);
        }

        [Test]
        public void SetMark_WhenNoSuchNote_Throws()
        {
            StartDefaultRound();

            Assert.Throws<InvalidOperationException>(() => _service.SetMark(CandidateA, "question_skills", PlayerMark.Plus));
        }

        [Test]
        public void TrySpendSlots_WhenEnough_SpendsWithoutNote()
        {
            StartDefaultRound();
            int before = _service.Round.SlotsLeft;

            Assert.IsTrue(_service.TrySpendSlots(1));

            Assert.AreEqual(before - 1, _service.Round.SlotsLeft);
            Assert.IsEmpty(_service.Round.Notes);
        }

        [Test]
        public void TrySpendSlots_WhenNotEnough_ReturnsFalseAndKeepsSlots()
        {
            StartDefaultRound();
            int before = _service.Round.SlotsLeft;

            Assert.IsFalse(_service.TrySpendSlots(before + 1));

            Assert.AreEqual(before, _service.Round.SlotsLeft);
        }

        [Test]
        public void TrySpendSlots_WhenCountBelowOne_Throws()
        {
            StartDefaultRound();

            Assert.Throws<ArgumentOutOfRangeException>(() => _service.TrySpendSlots(0));
        }

        [Test]
        public void TrySpendSlots_WhenNoRound_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _service.TrySpendSlots(1));
        }
    }
}