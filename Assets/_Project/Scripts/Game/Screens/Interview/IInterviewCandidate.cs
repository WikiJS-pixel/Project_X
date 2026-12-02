using System.Collections.Generic;
using UnityEngine;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Минимальные данные кандидата для отображения на экране собеседования.
    /// Реализуется заглушкой до готовности F1 и адаптером над Candidate после F1.
    /// </summary>
    public interface IInterviewCandidate
    {
        string Id { get; }
        string NameKey { get; }
        bool HasPreviousJob { get; }
        Color PortraitPlaceholderColor { get; }
        IReadOnlyDictionary<string, object> AnswerArguments { get; }
    }
}