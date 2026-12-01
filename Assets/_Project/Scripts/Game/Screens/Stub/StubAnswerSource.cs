using System;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// ВРЕМЕННО (до подбора ответа по чертам): всегда отдаёт нейтральный ответ типа вопроса,
    /// а эмоцию выбирает по кандидату и вопросу, чтобы было видно все состояния портрета.
    /// </summary>
    public sealed class StubAnswerSource : IAnswerSource
    {
        public InterviewAnswer GetAnswer(string candidateId, QuestionTypeDefinition questionType)
        {
            if (questionType.NeutralAnswerKeys.Count == 0)
            {
                throw new InvalidOperationException($"У типа вопроса {questionType.Id} нет нейтральных ответов (поле Neutral Answer Keys).");
            }

            return new InterviewAnswer(questionType.NeutralAnswerKeys[0], PickReaction(candidateId, questionType.Id));
        }

        private static Reaction PickReaction(string candidateId, string questionTypeId)
        {
            int sum = 0;

            foreach (char symbol in candidateId)
            {
                sum += symbol;
            }

            foreach (char symbol in questionTypeId)
            {
                sum += symbol;
            }

            int reactionCount = Enum.GetValues(typeof(Reaction)).Length;
            return (Reaction)(sum % reactionCount);
        }
    }
}
