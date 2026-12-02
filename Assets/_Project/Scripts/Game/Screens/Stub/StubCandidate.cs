using System;
using System.Collections.Generic;
using UnityEngine;

namespace MonstrInvest.Game
{
    /// <summary>
    /// ВРЕМЕННО (до F1): кандидат для проверки экрана собеседования.
    /// Удалить вместе с папкой Screens/Stub, когда появится настоящий Candidate.
    /// </summary>
    public sealed class StubCandidate : IInterviewCandidate
    {
        public StubCandidate(
            string id,
            bool hasPreviousJob,
            IReadOnlyList<string> traitIds = null,
            bool isLying = false,
            string nameKey = null,
            Color? portraitPlaceholderColor = null,
            IReadOnlyDictionary<string, object> answerArguments = null)
        {
            Id = id;
            HasPreviousJob = hasPreviousJob;
            TraitIds = traitIds ?? Array.Empty<string>();
            IsLying = isLying;
            NameKey = nameKey;
            PortraitPlaceholderColor = portraitPlaceholderColor ?? Color.gray;
            AnswerArguments = answerArguments ?? new Dictionary<string, object>();
        }

        public string Id { get; }

        public string NameKey { get; }

        public bool HasPreviousJob { get; }

        public IReadOnlyList<string> TraitIds { get; }

        public bool IsLying { get; }

        public Color PortraitPlaceholderColor { get; }

        public IReadOnlyDictionary<string, object> AnswerArguments { get; }
    }
}