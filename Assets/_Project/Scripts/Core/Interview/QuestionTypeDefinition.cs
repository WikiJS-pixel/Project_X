using System.Collections.Generic;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Тип вопроса на собеседовании (F3). Ассеты лежат в Data/QuestionTypes/, имя ассета равно Id.
    /// Во время игры только читается.
    /// </summary>
    [CreateAssetMenu(menuName = "MonstrInvest/Question Type", fileName = "question_")]
    public sealed class QuestionTypeDefinition : ScriptableObject
    {
        private const int DefaultSlotCost = 1;

        [SerializeField] private string _id;

        [Tooltip("Ключ названия типа вопроса, например question.skills.name")]
        [SerializeField] private string _nameKey;

        [Tooltip("Сколько слотов из общего пула тратит вопрос")]
        [SerializeField] private int _slotCost = DefaultSlotCost;

        [Tooltip("Если включено, вопрос нельзя задать кандидату без прошлой работы (звонок на прошлую работу)")]
        [SerializeField] private bool _requiresPreviousJob;

        [Tooltip("Ключи ответов, когда ни одна черта кандидата не дала своего")]
        [SerializeField] private List<string> _neutralAnswerKeys = new List<string>();

        [Tooltip("Какие пункты резюме проверяет вопрос: если кандидат приукрасил один из них, он отвечает «лживым» фрагментом")]
        [SerializeField] private List<ResumeField> _checkedFields = new List<ResumeField>();

        [Tooltip("Ответы по мотивации кандидата. Если подходящий есть, он важнее ответов по чертам. Сейчас нужны только зарплатному вопросу")]
        [SerializeField] private List<MotivationAnswer> _motivationAnswers = new List<MotivationAnswer>();

        public string Id => _id;

        public string NameKey => _nameKey;

        public int SlotCost => _slotCost;

        public bool RequiresPreviousJob => _requiresPreviousJob;

        public IReadOnlyList<string> NeutralAnswerKeys => _neutralAnswerKeys;

        public IReadOnlyList<ResumeField> CheckedFields => _checkedFields;

        public IReadOnlyList<MotivationAnswer> MotivationAnswers => _motivationAnswers;
    }
}
