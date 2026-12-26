using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class SalaryEstimatorTests : ScriptableObjectTestBase
    {
        private const string CandidateId = "cand_0001";
        private const string SalaryQuestionId = "question_salary";
        private const string SkillsQuestionId = "question_skills";

        private static Candidate CreateCandidate(int expectedSalary, int minSalary, params ResumeField[] embellished)
        {
            return new Candidate(
                CandidateId, "species_test", "name.test.01", "vacancy_test", new string[0], Motivation.Career,
                expectedSalary, minSalary, 1f, embellished, false, 0, "education.test.name", string.Empty, 0, "education.test.name");
        }

        private static InterviewRound RoundWithNote(string candidateId, string questionTypeId)
        {
            var round = new InterviewRound();
            round.Notes.Add(new NoteEntry { CandidateId = candidateId, QuestionTypeId = questionTypeId });
            return round;
        }

        private QuestionTypeDefinition[] QuestionTypes()
        {
            return new[]
            {
                CreateQuestionType(SkillsQuestionId, ResumeField.Experience),
                CreateQuestionType(SalaryQuestionId, ResumeField.Salary),
            };
        }

        [Test]
        public void Estimate_WhenNotAsked_IsWideRangeFromResume()
        {
            SalaryEstimate estimate = SalaryEstimator.EstimateMinSalary(CreateCandidate(977, 750), salaryAsked: false);

            Assert.AreEqual(611, estimate.Min);
            Assert.AreEqual(889, estimate.Max);
            Assert.IsFalse(estimate.IsExact);
        }

        [Test]
        public void Estimate_WhenAskedAndHonest_IsExact()
        {
            SalaryEstimate estimate = SalaryEstimator.EstimateMinSalary(CreateCandidate(977, 750), salaryAsked: true);

            Assert.IsTrue(estimate.IsExact);
            Assert.AreEqual(750, estimate.Min);
        }

        [Test]
        public void Estimate_WhenAskedAndEmbellished_IsNarrowerButNotExact()
        {
            SalaryEstimate estimate = SalaryEstimator.EstimateMinSalary(
                CreateCandidate(977, 700, ResumeField.Salary), salaryAsked: true);

            Assert.AreEqual(611, estimate.Min);
            Assert.AreEqual(724, estimate.Max);
        }

        [Test]
        public void Estimate_WhenOtherQuestionAsked_StaysWide()
        {
            SalaryEstimate estimate = SalaryEstimator.EstimateMinSalary(
                CreateCandidate(977, 750), RoundWithNote(CandidateId, SkillsQuestionId), QuestionTypes());

            Assert.IsFalse(estimate.IsExact);
        }

        [Test]
        public void Estimate_WhenSalaryAskedToAnotherCandidate_StaysWide()
        {
            SalaryEstimate estimate = SalaryEstimator.EstimateMinSalary(
                CreateCandidate(977, 750), RoundWithNote("cand_0002", SalaryQuestionId), QuestionTypes());

            Assert.IsFalse(estimate.IsExact);
        }

        [Test]
        public void Estimate_WhenSalaryQuestionInNotes_IsExact()
        {
            SalaryEstimate estimate = SalaryEstimator.EstimateMinSalary(
                CreateCandidate(977, 750), RoundWithNote(CandidateId, SalaryQuestionId), QuestionTypes());

            Assert.IsTrue(estimate.IsExact);
        }

        [Test]
        public void Estimate_WhenNoRound_StaysWide()
        {
            Assert.IsFalse(SalaryEstimator.EstimateMinSalary(CreateCandidate(977, 750), null, QuestionTypes()).IsExact);
        }

        // Все сочетания минимума и процента генератора: настоящий минимум обязан попасть в диапазон.
        [Test]
        public void Estimate_AlwaysContainsRealMinimum()
        {
            for (int min = 1; min <= 1200; min += 7)
            {
                for (int percent = 110; percent <= 160; percent++)
                {
                    bool isEmbellished = percent >= 135;

                    if (percent > 130 && !isEmbellished)
                    {
                        continue;
                    }

                    int expected = min * percent / 100;
                    Candidate candidate = isEmbellished
                        ? CreateCandidate(expected, min, ResumeField.Salary)
                        : CreateCandidate(expected, min);

                    foreach (bool asked in new[] { false, true })
                    {
                        SalaryEstimate estimate = SalaryEstimator.EstimateMinSalary(candidate, asked);
                        Assert.IsTrue(estimate.Min <= min && min <= estimate.Max, $"min={min}, percent={percent}, asked={asked}");
                    }
                }
            }
        }

        [Test]
        public void Multiply_RoundsHalfUp()
        {
            SalaryEstimate estimate = new SalaryEstimate(750, 750).Multiply(0.85f);

            Assert.AreEqual(638, estimate.Min);
        }

        [Test]
        public void Constructor_WhenRangeInverted_Throws()
        {
            Assert.Throws<ArgumentException>(() => new SalaryEstimate(10, 9));
        }
    }
}
