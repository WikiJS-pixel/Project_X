using System;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// Отказ одному из не выбранных кандидатов. Поля — по Docs/data-model.md, раздел 5.
    [Serializable]
    public sealed class Rejection
    {
        [SerializeField] private string _candidateId;
        [SerializeField] private RejectionKind _kind;

        public Rejection(string candidateId, RejectionKind kind)
        {
            if (string.IsNullOrWhiteSpace(candidateId))
            {
                throw new ArgumentException("Id кандидата не может быть пустым.", nameof(candidateId));
            }

            _candidateId = candidateId;
            _kind = kind;
        }

        public string CandidateId => _candidateId;
        public RejectionKind Kind => _kind;
    }
}
