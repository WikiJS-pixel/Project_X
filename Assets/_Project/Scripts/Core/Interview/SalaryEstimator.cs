using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Что игрок может знать о настоящем минимуме кандидата (Р-45). Без вопроса о зарплате — диапазон
    /// по цифре из резюме. После вопроса: честный называет минимум точно, у завысившего диапазон сужается.
    /// </summary>
    public static class SalaryEstimator
    {
        // Во сколько раз цифра в резюме больше минимума, в процентах. Те же числа, что в CandidateGenerator;
        // за совпадением следит SalaryEstimateContentTests.
        private const int HonestPercentMin = 110;
        private const int EmbellishedPercentMin = 135;
        private const int EmbellishedPercentMax = 160;
        private const int PercentBase = 100;

        /// <summary>Оценка по тому, что уже спрошено в раунде. round может быть null: тогда не спрошено ничего.</summary>
        public static SalaryEstimate EstimateMinSalary(
            Candidate candidate,
            InterviewRound round,
            IReadOnlyList<QuestionTypeDefinition> questionTypes)
        {
            if (candidate == null)
            {
                throw new ArgumentNullException(nameof(candidate));
            }

            if (questionTypes == null)
            {
                throw new ArgumentNullException(nameof(questionTypes));
            }

            return EstimateMinSalary(candidate, IsSalaryAsked(candidate.Id, round, questionTypes));
        }

        public static SalaryEstimate EstimateMinSalary(Candidate candidate, bool salaryAsked)
        {
            if (candidate == null)
            {
                throw new ArgumentNullException(nameof(candidate));
            }

            if (!salaryAsked)
            {
                return FromPercents(candidate.ExpectedSalary, HonestPercentMin, EmbellishedPercentMax);
            }

            if (candidate.IsEmbellished(ResumeField.Salary))
            {
                return FromPercents(candidate.ExpectedSalary, EmbellishedPercentMin, EmbellishedPercentMax);
            }

            return new SalaryEstimate(candidate.MinSalary, candidate.MinSalary);
        }

        private static bool IsSalaryAsked(
            string candidateId,
            InterviewRound round,
            IReadOnlyList<QuestionTypeDefinition> questionTypes)
        {
            if (round == null)
            {
                return false;
            }

            foreach (NoteEntry note in round.Notes)
            {
                if (note.CandidateId == candidateId && ChecksSalary(note.QuestionTypeId, questionTypes))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ChecksSalary(string questionTypeId, IReadOnlyList<QuestionTypeDefinition> questionTypes)
        {
            foreach (QuestionTypeDefinition questionType in questionTypes)
            {
                if (questionType.Id != questionTypeId)
                {
                    continue;
                }

                foreach (ResumeField field in questionType.CheckedFields)
                {
                    if (field == ResumeField.Salary)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Резюме = минимум × процент / 100 с отбрасыванием дробной части. Отсюда границы минимума.
        private static SalaryEstimate FromPercents(int expectedSalary, int percentMin, int percentMax)
        {
            long lowest = ((long)expectedSalary * PercentBase + percentMax - 1) / percentMax;
            long highest = (((long)expectedSalary + 1) * PercentBase - 1) / percentMin;
            return new SalaryEstimate((int)lowest, (int)Math.Max(lowest, highest));
        }
    }
}
