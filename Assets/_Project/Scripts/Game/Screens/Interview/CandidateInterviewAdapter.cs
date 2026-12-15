using System.Collections.Generic;
using UnityEngine;

namespace MonstrInvest.Game
{
    /// <summary>Показывает настоящего Candidate экрану собеседования вместо StubCandidate.</summary>
    public sealed class CandidateInterviewAdapter : IInterviewCandidate
    {
        private readonly Core.Candidate _candidate;

        public CandidateInterviewAdapter(
            Core.Candidate candidate,
            Color portraitPlaceholderColor,
            IReadOnlyDictionary<string, object> answerArguments,
            ResumeData resume)
        {
            _candidate = candidate;
            PortraitPlaceholderColor = portraitPlaceholderColor;
            AnswerArguments = answerArguments ?? new Dictionary<string, object>();
            Resume = resume;
        }

        public Core.Candidate Candidate => _candidate;

        public ResumeData Resume { get; }

        public string Id => _candidate.Id;

        public string NameKey => _candidate.NameKey;

        public bool HasPreviousJob => _candidate.HasPreviousJob;

        public IReadOnlyList<string> TraitIds => _candidate.TraitIds;

        public bool IsLying => _candidate.IsLying;

        public Color PortraitPlaceholderColor { get; }

        public IReadOnlyDictionary<string, object> AnswerArguments { get; }
    }
}