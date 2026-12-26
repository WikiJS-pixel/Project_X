using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Собирает контекст кандидата для подбора ответа. Кандидат «лжёт» в ответе на вопрос,
    /// если приукрасил хотя бы один из пунктов резюме, которые этот вопрос проверяет.
    /// Приукрашенная зарплата не мешает честно ответить на вопрос про опыт.
    /// </summary>
    public static class CandidateSignalContexts
    {
        public static CandidateSignalContext Create(Candidate candidate, QuestionTypeDefinition questionType)
        {
            if (candidate == null)
            {
                throw new ArgumentNullException(nameof(candidate));
            }

            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            bool isLying = false;

            foreach (ResumeField field in questionType.CheckedFields)
            {
                if (candidate.IsEmbellished(field))
                {
                    isLying = true;
                    break;
                }
            }

            return new CandidateSignalContext(candidate.TraitIds, isLying, candidate.Motivation);
        }
    }
}
