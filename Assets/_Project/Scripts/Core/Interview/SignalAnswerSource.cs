using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Источник ответов собеседования. Порядок: ответ по мотивации (если он есть у типа вопроса),
    /// затем сигнал черты, затем нейтральный ответ.
    /// Ответ зависит только от seed, кандидата и типа вопроса: не от порядка вопросов
    /// и не от того, сколько ответов уже выдано. Поэтому его нельзя «перебросить» загрузкой сохранения.
    /// </summary>
    public sealed class SignalAnswerSource : IAnswerSource
    {
        private readonly Dictionary<string, TraitSignalsDefinition> _signalsByTraitId;
        private readonly Func<string, QuestionTypeDefinition, CandidateSignalContext> _contextProvider;
        private readonly int _seed;
        private readonly List<AnswerFragment> _candidatesBuffer = new List<AnswerFragment>();

        public SignalAnswerSource(
            IEnumerable<TraitSignalsDefinition> signalDefinitions,
            Func<string, QuestionTypeDefinition, CandidateSignalContext> contextProvider,
            int seed)
        {
            if (signalDefinitions == null)
            {
                throw new ArgumentNullException(nameof(signalDefinitions));
            }

            _contextProvider = contextProvider ?? throw new ArgumentNullException(nameof(contextProvider));
            _seed = seed;
            _signalsByTraitId = new Dictionary<string, TraitSignalsDefinition>();

            foreach (TraitSignalsDefinition definition in signalDefinitions)
            {
                if (definition == null || definition.Trait == null)
                {
                    continue;
                }

                string traitId = definition.Trait.Id;

                if (!string.IsNullOrWhiteSpace(traitId) && !_signalsByTraitId.ContainsKey(traitId))
                {
                    _signalsByTraitId.Add(traitId, definition);
                }
            }
        }

        public InterviewAnswer GetAnswer(string candidateId, QuestionTypeDefinition questionType)
        {
            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            // Свой генератор на каждый вопрос: общий поток чисел сделал бы ответ зависимым от порядка вопросов.
            var random = new SeededRandom(StableHash.Combine(_seed, candidateId, questionType.Id));

            CandidateSignalContext context = _contextProvider(candidateId, questionType);
            MotivationAnswer motivationAnswer = SelectMotivationAnswer(context, questionType, random);

            if (motivationAnswer != null)
            {
                return new InterviewAnswer(motivationAnswer.TextKey, motivationAnswer.Reaction);
            }

            AnswerFragment selected = SelectBestFragment(context.TraitIds, questionType, context.IsLying, random);

            if (selected != null)
            {
                return new InterviewAnswer(selected.TextKey, selected.Reaction);
            }

            return new InterviewAnswer(PickNeutralKey(questionType, random), Reaction.Calm);
        }

        private static MotivationAnswer SelectMotivationAnswer(
            CandidateSignalContext context,
            QuestionTypeDefinition questionType,
            SeededRandom random)
        {
            if (!context.Motivation.HasValue || questionType.MotivationAnswers.Count == 0)
            {
                return null;
            }

            var matching = new List<MotivationAnswer>();

            foreach (MotivationAnswer answer in questionType.MotivationAnswers)
            {
                if (answer != null
                    && answer.Motivation == context.Motivation.Value
                    && MatchesHonesty(answer.Honesty, context.IsLying)
                    && !string.IsNullOrWhiteSpace(answer.TextKey))
                {
                    matching.Add(answer);
                }
            }

            return matching.Count == 0 ? null : random.Pick(matching);
        }

        private AnswerFragment SelectBestFragment(
            IReadOnlyList<string> traitIds,
            QuestionTypeDefinition questionType,
            bool isLying,
            SeededRandom random)
        {
            _candidatesBuffer.Clear();
            int maxPriority = int.MinValue;

            for (int i = 0; i < traitIds.Count; i++)
            {
                string traitId = traitIds[i];

                if (string.IsNullOrWhiteSpace(traitId) || !_signalsByTraitId.TryGetValue(traitId, out TraitSignalsDefinition signals))
                {
                    continue;
                }

                IReadOnlyList<AnswerFragment> fragments = signals.Fragments;

                if (fragments == null)
                {
                    continue;
                }

                for (int j = 0; j < fragments.Count; j++)
                {
                    AnswerFragment fragment = fragments[j];

                    if (fragment == null || fragment.QuestionType != questionType)
                    {
                        continue;
                    }

                    if (!MatchesHonesty(fragment.Honesty, isLying))
                    {
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(fragment.TextKey))
                    {
                        continue;
                    }

                    if (fragment.Priority > maxPriority)
                    {
                        maxPriority = fragment.Priority;
                        _candidatesBuffer.Clear();
                        _candidatesBuffer.Add(fragment);
                    }
                    else if (fragment.Priority == maxPriority)
                    {
                        _candidatesBuffer.Add(fragment);
                    }
                }
            }

            if (_candidatesBuffer.Count == 0)
            {
                return null;
            }

            return random.Pick(_candidatesBuffer);
        }

        private static bool MatchesHonesty(HonestyFilter filter, bool isLying)
        {
            return filter switch
            {
                HonestyFilter.Any => true,
                HonestyFilter.OnlyWhenLying => isLying,
                HonestyFilter.OnlyWhenHonest => !isLying,
                _ => false,
            };
        }

        private static string PickNeutralKey(QuestionTypeDefinition questionType, SeededRandom random)
        {
            IReadOnlyList<string> neutralKeys = questionType.NeutralAnswerKeys;

            // Пустой ключ молча показал бы игроку ошибку локализации. Падаем сразу: это ошибка контента,
            // и её ловит тест InterviewContentTests.
            if (neutralKeys == null || neutralKeys.Count == 0)
            {
                throw new InvalidOperationException($"У типа вопроса {questionType.Id} нет нейтральных ответов (Neutral Answer Keys).");
            }

            return random.Pick(neutralKeys);
        }
    }
}
