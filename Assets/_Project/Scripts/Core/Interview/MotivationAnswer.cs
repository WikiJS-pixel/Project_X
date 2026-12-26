using System;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Ответ, который выдаёт мотивацию кандидата. Нужен вопросам, которые обязаны что-то раскрыть
    /// независимо от черт (зарплатный, Р-44).
    /// </summary>
    [Serializable]
    public sealed class MotivationAnswer
    {
        [SerializeField] private Motivation _motivation;
        [SerializeField] private HonestyFilter _honesty = HonestyFilter.Any;
        [SerializeField] private string _textKey;
        [SerializeField] private Reaction _reaction = Reaction.Calm;

        public Motivation Motivation => _motivation;
        public HonestyFilter Honesty => _honesty;
        public string TextKey => _textKey;
        public Reaction Reaction => _reaction;
    }
}
