using System;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Вариант ответа-сигнала для конкретной черты, типа вопроса и состояния честности.
    /// </summary>
    [Serializable]
    public sealed class AnswerFragment
    {
        [SerializeField] private QuestionTypeDefinition _questionType;
        [SerializeField] private HonestyFilter _honesty = HonestyFilter.Any;
        [SerializeField] private string _textKey;
        [SerializeField] private Reaction _reaction = Reaction.Calm;
        [SerializeField] private int _priority;

        public QuestionTypeDefinition QuestionType => _questionType;
        public HonestyFilter Honesty => _honesty;
        public string TextKey => _textKey;
        public Reaction Reaction => _reaction;
        public int Priority => _priority;
    }
}