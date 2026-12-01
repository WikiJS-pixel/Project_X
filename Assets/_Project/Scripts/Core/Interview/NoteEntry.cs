using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Запись блокнота HR: что ответил кандидат на вопрос. Попадает в сохранение,
    /// поэтому обычный класс с публичными полями.
    /// </summary>
    [Serializable]
    public sealed class NoteEntry
    {
        public string CandidateId;

        /// <summary>Id типа вопроса, например question_skills.</summary>
        public string QuestionTypeId;

        /// <summary>Ключ текста ответа в таблице Answers.</summary>
        public string TextKey;

        public Reaction Reaction;

        public PlayerMark PlayerMark;
    }
}
