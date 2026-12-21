using System.Collections.Generic;
using UnityEngine;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Данные кандидата для экрана собеседования: имя, портрет, резюме и подстановки в ответы.
    /// Реализует CandidateInterviewAdapter над настоящим Candidate.
    /// </summary>
    public interface IInterviewCandidate
    {
        string Id { get; }

        string NameKey { get; }

        bool HasPreviousJob { get; }

        Color PortraitPlaceholderColor { get; }

        /// <summary>Что показывает карточка резюме (только заявленное, не правда).</summary>
        ResumeData Resume { get; }

        /// <summary>Значения подстановок {name}, {species}, {lastCompany}, {vacancy}, {salary} для текстов ответов.</summary>
        IReadOnlyDictionary<string, object> AnswerArguments { get; }
    }
}