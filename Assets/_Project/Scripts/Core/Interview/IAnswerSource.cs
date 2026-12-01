namespace MonstrInvest.Core
{
    /// <summary>Ответ кандидата: ключ текста и эмоция портрета.</summary>
    public readonly struct InterviewAnswer
    {
        public InterviewAnswer(string textKey, Reaction reaction)
        {
            TextKey = textKey;
            Reaction = reaction;
        }

        public string TextKey { get; }

        public Reaction Reaction { get; }
    }

    /// <summary>
    /// Откуда InterviewService берёт ответ. Настоящую реализацию (по чертам кандидата)
    /// делаем на следующем этапе F3, в тестах подставляется заглушка.
    /// </summary>
    public interface IAnswerSource
    {
        InterviewAnswer GetAnswer(string candidateId, QuestionTypeDefinition questionType);
    }
}
