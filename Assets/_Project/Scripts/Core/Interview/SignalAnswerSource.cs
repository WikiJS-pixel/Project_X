using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Контекст кандидата, нужный для подбора сигнала по чертам и честности ответа.
    /// </summary>
    public readonly struct CandidateSignalContext
    {
        public CandidateSignalContext(IReadOnlyList<string> traitIds, bool isLying)
        {
            TraitIds = traitIds ?? Array.Empty<string>();
            IsLying = isLying;
        }

        public IReadOnlyList<string> TraitIds { get; }
        public bool IsLying { get; }
    }

    /// <summary>
    /// Источник ответов собеседования на базе TraitSignalsDefinition с откатом на нейтральные ответы.
    /// </summary>
    public sealed class SignalAnswerSource : IAnswerSource
    {
        private readonly Dictionary<string, TraitSignalsDefinition> _signalsByTraitId;
        private readonly Func<string, QuestionTypeDefinition, CandidateSignalContext> _contextProvider;
        private readonly SeededRandom _random;
        private readonly List<AnswerFragment> _candidatesBuffer = new List<AnswerFragment>();

        public SignalAnswerSource(
            IEnumerable<TraitSignalsDefinition> signalDefinitions,
            Func<string, QuestionTypeDefinition, CandidateSignalContext> contextProvider,
            SeededRandom random)
        {
            if (signalDefinitions == null)
            {
                throw new ArgumentNullException(nameof(signalDefinitions));
            }

            _contextProvider = contextProvider ?? throw new ArgumentNullException(nameof(contextProvider));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _signalsByTraitId = new Dictionary<string, TraitSignalsDefinition>();

            foreach (TraitSignalsDefinition def in signalDefinitions)
            {
                if (def == null || def.Trait == null)
                {
                    continue;
                }

                string traitId = def.Trait.Id;

                if (!string.IsNullOrWhiteSpace(traitId) && !_signalsByTraitId.ContainsKey(traitId))
                {
                    _signalsByTraitId.Add(traitId, def);
                }
            }
        }

        public InterviewAnswer GetAnswer(string candidateId, QuestionTypeDefinition questionType)
        {
            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            CandidateSignalContext context = _contextProvider(candidateId, questionType);
            AnswerFragment selected = SelectBestFragment(context.TraitIds, questionType, context.IsLying);

            if (selected != null)
            {
                return new InterviewAnswer(selected.TextKey, selected.Reaction);
            }

            string neutralKey = PickNeutralKey(questionType);
            return new InterviewAnswer(neutralKey, Reaction.Calm);
        }

        private AnswerFragment SelectBestFragment(
            IReadOnlyList<string> traitIds,
            QuestionTypeDefinition questionType,
            bool isLying)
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

            return _random.Pick(_candidatesBuffer);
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

        private string PickNeutralKey(QuestionTypeDefinition questionType)
        {
            IReadOnlyList<string> neutralKeys = questionType.NeutralAnswerKeys;

            if (neutralKeys == null || neutralKeys.Count == 0)
            {
                return string.Empty;
            }

            return _random.Pick(neutralKeys);
        }
    }
}