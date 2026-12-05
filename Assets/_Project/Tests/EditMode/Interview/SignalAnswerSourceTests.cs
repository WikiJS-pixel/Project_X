using System;
using System.Collections.Generic;
using System.Reflection;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEngine;

namespace MonstrInvest.Tests
{
    public sealed class SignalAnswerSourceTests
    {
        private const int OrderTestSeed = 12345;
        private const int OrderTestCandidateCount = 8;
        private const int OrderTestFragmentCount = 4;
        private const int MinDifferentAnswers = 2;
        private const string OrderTestTraitId = "trait_soul";

        private readonly List<UnityEngine.Object> _createdAssets = new();

        [TearDown]
        public void TearDown()
        {
            for (int i = _createdAssets.Count - 1; i >= 0; i--)
            {
                if (_createdAssets[i] != null)
                {
                    UnityEngine.Object.DestroyImmediate(_createdAssets[i]);
                }
            }

            _createdAssets.Clear();
        }

        [Test]
        public void GetAnswer_MatchingHonestyFilter_SelectsExpectedFragmentAndReaction()
        {
            QuestionTypeDefinition qType = CreateQuestionType("question_personal", slotCost: 1, requiresPrevJob: false, "neutral.01");
            TraitDefinition trait = CreateTrait("trait_conflict");

            AnswerFragment lieFragment = CreateFragment(qType, HonestyFilter.OnlyWhenLying, "answer.conflict.lie", Reaction.Nervous, priority: 10);
            AnswerFragment truthFragment = CreateFragment(qType, HonestyFilter.OnlyWhenHonest, "answer.conflict.truth", Reaction.Calm, priority: 10);

            TraitSignalsDefinition signals = CreateSignals("signals_conflict", trait, lieFragment, truthFragment);

            var lieSource = new SignalAnswerSource(
                new[] { signals },
                (_, _) => new CandidateSignalContext(new[] { "trait_conflict" }, isLying: true),
                seed: 42);

            var truthSource = new SignalAnswerSource(
                new[] { signals },
                (_, _) => new CandidateSignalContext(new[] { "trait_conflict" }, isLying: false),
                seed: 42);

            InterviewAnswer lieAnswer = lieSource.GetAnswer("cand_0001", qType);
            InterviewAnswer truthAnswer = truthSource.GetAnswer("cand_0001", qType);

            Assert.AreEqual("answer.conflict.lie", lieAnswer.TextKey);
            Assert.AreEqual(Reaction.Nervous, lieAnswer.Reaction);

            Assert.AreEqual("answer.conflict.truth", truthAnswer.TextKey);
            Assert.AreEqual(Reaction.Calm, truthAnswer.Reaction);
        }

        [Test]
        public void GetAnswer_MultipleMatchingFragments_SelectsHighestPriority()
        {
            QuestionTypeDefinition qType = CreateQuestionType("question_situational", slotCost: 1, requiresPrevJob: false, "neutral.01");
            TraitDefinition trait = CreateTrait("trait_pedant");

            AnswerFragment low = CreateFragment(qType, HonestyFilter.Any, "answer.low", Reaction.Calm, priority: 1);
            AnswerFragment high = CreateFragment(qType, HonestyFilter.Any, "answer.high", Reaction.Pleased, priority: 50);
            AnswerFragment mid = CreateFragment(qType, HonestyFilter.Any, "answer.mid", Reaction.Nervous, priority: 20);

            TraitSignalsDefinition signals = CreateSignals("signals_pedant", trait, low, high, mid);

            var source = new SignalAnswerSource(
                new[] { signals },
                (_, _) => new CandidateSignalContext(new[] { "trait_pedant" }, isLying: false),
                seed: 123);

            InterviewAnswer result = source.GetAnswer("cand_0002", qType);

            Assert.AreEqual("answer.high", result.TextKey);
            Assert.AreEqual(Reaction.Pleased, result.Reaction);
        }

        [Test]
        public void GetAnswer_NoMatchingFragment_FallsBackToNeutralAnswerWithCalmReaction()
        {
            QuestionTypeDefinition qType = CreateQuestionType("question_skills", slotCost: 1, requiresPrevJob: false, "neutral.skills.only");
            TraitDefinition trait = CreateTrait("trait_technophobe");

            AnswerFragment lyingOnlyFragment = CreateFragment(qType, HonestyFilter.OnlyWhenLying, "answer.only_lie", Reaction.Nervous, priority: 5);
            TraitSignalsDefinition signals = CreateSignals("signals_technophobe", trait, lyingOnlyFragment);

            var source = new SignalAnswerSource(
                new[] { signals },
                (_, _) => new CandidateSignalContext(new[] { "trait_technophobe" }, isLying: false),
                seed: 777);

            InterviewAnswer result = source.GetAnswer("cand_0003", qType);

            Assert.AreEqual("neutral.skills.only", result.TextKey);
            Assert.AreEqual(Reaction.Calm, result.Reaction);
        }

        [Test]
        public void GetAnswer_EqualPriorityFragments_IsDeterministicForSameSeed()
        {
            QuestionTypeDefinition qType = CreateQuestionType("question_personal", slotCost: 1, requiresPrevJob: false, "neutral.01");
            TraitDefinition trait = CreateTrait("trait_soul");

            AnswerFragment a = CreateFragment(qType, HonestyFilter.Any, "answer.a", Reaction.Pleased, priority: 10);
            AnswerFragment b = CreateFragment(qType, HonestyFilter.Any, "answer.b", Reaction.Calm, priority: 10);
            AnswerFragment c = CreateFragment(qType, HonestyFilter.Any, "answer.c", Reaction.Nervous, priority: 10);

            TraitSignalsDefinition signals = CreateSignals("signals_soul", trait, a, b, c);

            var source1 = new SignalAnswerSource(
                new[] { signals },
                (_, _) => new CandidateSignalContext(new[] { "trait_soul" }, isLying: false),
                seed: 2026);

            var source2 = new SignalAnswerSource(
                new[] { signals },
                (_, _) => new CandidateSignalContext(new[] { "trait_soul" }, isLying: false),
                seed: 2026);

            Assert.AreEqual(source1.GetAnswer("cand_0001", qType).TextKey, source2.GetAnswer("cand_0001", qType).TextKey);
        }

        [Test]
        public void InterviewServiceAsk_WithSignalAnswerSource_WritesNoteAndDeductsSlots()
        {
            QuestionTypeDefinition qType = CreateQuestionType("question_practical", slotCost: 2, requiresPrevJob: false, "neutral.01");
            TraitDefinition trait = CreateTrait("trait_workaholic");
            AnswerFragment fragment = CreateFragment(qType, HonestyFilter.Any, "answer.workaholic.practical.01", Reaction.Pleased, priority: 10);
            TraitSignalsDefinition signals = CreateSignals("signals_workaholic", trait, fragment);

            var answerSource = new SignalAnswerSource(
                new[] { signals },
                (_, _) => new CandidateSignalContext(new[] { "trait_workaholic" }, isLying: false),
                seed: 10);

            var service = new InterviewService(answerSource);
            service.StartRound("vacancy_sales", new[] { "cand_0001", "cand_0002" });

            AskStatus status = service.Ask("cand_0001", qType, candidateHasPreviousJob: true);

            Assert.AreEqual(AskStatus.Ok, status);
            Assert.AreEqual(2, service.Round.SlotsLeft);
            Assert.AreEqual(1, service.Round.Notes.Count);
            Assert.AreEqual("answer.workaholic.practical.01", service.Round.Notes[0].TextKey);
            Assert.AreEqual(Reaction.Pleased, service.Round.Notes[0].Reaction);
        }

        [Test]
        public void InterviewServiceAsk_ReferenceCallWithoutPreviousJob_ReturnsNoPreviousJobWithoutSpendingSlots()
        {
            QuestionTypeDefinition refCall = CreateQuestionType("question_reference_call", slotCost: 2, requiresPrevJob: true, "neutral.ref.01");
            var answerSource = new SignalAnswerSource(
                Array.Empty<TraitSignalsDefinition>(),
                (_, _) => new CandidateSignalContext(Array.Empty<string>(), isLying: false),
                seed: 10);

            var service = new InterviewService(answerSource);
            service.StartRound("vacancy_loader", new[] { "cand_0001" });

            AskStatus status = service.Ask("cand_0001", refCall, candidateHasPreviousJob: false);

            Assert.AreEqual(AskStatus.NoPreviousJob, status);
            Assert.AreEqual(2, service.Round.SlotsLeft);
            Assert.AreEqual(0, service.Round.Notes.Count);
        }

        [Test]
        public void GetAnswer_ForSameCandidate_DoesNotDependOnCallOrder()
        {
            QuestionTypeDefinition qType = CreateQuestionType("question_personal", slotCost: 1, requiresPrevJob: false, "neutral.01");
            TraitSignalsDefinition signals = CreateEqualPrioritySignals(qType);
            SignalAnswerSource forward = CreateOrderTestSource(signals);
            SignalAnswerSource backward = CreateOrderTestSource(signals);
            var forwardAnswers = new Dictionary<string, string>();
            var backwardAnswers = new Dictionary<string, string>();

            for (int i = 0; i < OrderTestCandidateCount; i++)
            {
                forwardAnswers[OrderTestCandidateId(i)] = forward.GetAnswer(OrderTestCandidateId(i), qType).TextKey;
            }

            for (int i = OrderTestCandidateCount - 1; i >= 0; i--)
            {
                backwardAnswers[OrderTestCandidateId(i)] = backward.GetAnswer(OrderTestCandidateId(i), qType).TextKey;
            }

            for (int i = 0; i < OrderTestCandidateCount; i++)
            {
                Assert.AreEqual(
                    forwardAnswers[OrderTestCandidateId(i)],
                    backwardAnswers[OrderTestCandidateId(i)],
                    $"Ответ {OrderTestCandidateId(i)} зависит от порядка вопросов");
            }
        }

        [Test]
        public void GetAnswer_WhenAskedTwice_ReturnsSameAnswer()
        {
            QuestionTypeDefinition qType = CreateQuestionType("question_personal", slotCost: 1, requiresPrevJob: false, "neutral.01");
            SignalAnswerSource source = CreateOrderTestSource(CreateEqualPrioritySignals(qType));

            string first = source.GetAnswer(OrderTestCandidateId(0), qType).TextKey;
            string second = source.GetAnswer(OrderTestCandidateId(0), qType).TextKey;

            Assert.AreEqual(first, second);
        }

        [Test]
        public void GetAnswer_ForDifferentCandidates_UsesDifferentFragments()
        {
            QuestionTypeDefinition qType = CreateQuestionType("question_personal", slotCost: 1, requiresPrevJob: false, "neutral.01");
            SignalAnswerSource source = CreateOrderTestSource(CreateEqualPrioritySignals(qType));
            var keys = new HashSet<string>();

            for (int i = 0; i < OrderTestCandidateCount; i++)
            {
                keys.Add(source.GetAnswer(OrderTestCandidateId(i), qType).TextKey);
            }

            Assert.GreaterOrEqual(keys.Count, MinDifferentAnswers, "Все кандидаты получили один ответ: выбор не случаен");
        }

        [Test]
        public void GetAnswer_NoSignalsAndNoNeutralAnswers_Throws()
        {
            QuestionTypeDefinition qType = CreateQuestionType("question_personal", slotCost: 1, requiresPrevJob: false);
            var source = new SignalAnswerSource(
                Array.Empty<TraitSignalsDefinition>(),
                (_, _) => new CandidateSignalContext(Array.Empty<string>(), isLying: false),
                seed: OrderTestSeed);

            Assert.Throws<InvalidOperationException>(() => source.GetAnswer(OrderTestCandidateId(0), qType));
        }

        private static string OrderTestCandidateId(int index)
        {
            return "cand_" + index;
        }

        // Сигналы черты: несколько равноценных фрагментов, выбор между ними решает только seed.
        private TraitSignalsDefinition CreateEqualPrioritySignals(QuestionTypeDefinition questionType)
        {
            TraitDefinition trait = CreateTrait(OrderTestTraitId);
            var fragments = new AnswerFragment[OrderTestFragmentCount];

            for (int i = 0; i < OrderTestFragmentCount; i++)
            {
                fragments[i] = CreateFragment(questionType, HonestyFilter.Any, "answer.order." + i, Reaction.Calm, priority: 10);
            }

            return CreateSignals("signals_soul", trait, fragments);
        }

        private static SignalAnswerSource CreateOrderTestSource(TraitSignalsDefinition signals)
        {
            return new SignalAnswerSource(
                new[] { signals },
                (_, _) => new CandidateSignalContext(new[] { OrderTestTraitId }, isLying: false),
                seed: OrderTestSeed);
        }

        private QuestionTypeDefinition CreateQuestionType(string id, int slotCost, bool requiresPrevJob, params string[] neutralKeys)
        {
            QuestionTypeDefinition asset = ScriptableObject.CreateInstance<QuestionTypeDefinition>();
            _createdAssets.Add(asset);

            SetPrivateField(asset, "_id", id);
            SetPrivateField(asset, "_slotCost", slotCost);
            SetPrivateField(asset, "_requiresPreviousJob", requiresPrevJob);
            SetPrivateField(asset, "_neutralAnswerKeys", new List<string>(neutralKeys));

            return asset;
        }

        private TraitDefinition CreateTrait(string id)
        {
            TraitDefinition asset = ScriptableObject.CreateInstance<TraitDefinition>();
            _createdAssets.Add(asset);

            SetPrivateField(asset, "_id", id);
            return asset;
        }

        private TraitSignalsDefinition CreateSignals(string id, TraitDefinition trait, params AnswerFragment[] fragments)
        {
            TraitSignalsDefinition asset = ScriptableObject.CreateInstance<TraitSignalsDefinition>();
            _createdAssets.Add(asset);

            SetPrivateField(asset, "_id", id);
            SetPrivateField(asset, "_trait", trait);
            SetPrivateField(asset, "_fragments", new List<AnswerFragment>(fragments));

            return asset;
        }

        private static AnswerFragment CreateFragment(
            QuestionTypeDefinition questionType,
            HonestyFilter honesty,
            string textKey,
            Reaction reaction,
            int priority)
        {
            var fragment = new AnswerFragment();
            SetPrivateField(fragment, "_questionType", questionType);
            SetPrivateField(fragment, "_honesty", honesty);
            SetPrivateField(fragment, "_textKey", textKey);
            SetPrivateField(fragment, "_reaction", reaction);
            SetPrivateField(fragment, "_priority", priority);
            return fragment;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            Type type = target.GetType();
            FieldInfo field = null;

            while (type != null && field == null)
            {
                field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
                type = type.BaseType;
            }

            if (field == null)
            {
                throw new MissingFieldException(target.GetType().Name, fieldName);
            }

            field.SetValue(target, value);
        }
    }
}