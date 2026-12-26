using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class MotivationAnswerTests : ScriptableObjectTestBase
    {
        private const string CandidateId = "cand_0001";
        private const string HonestKey = "answer.career.honest";
        private const string LyingKey = "answer.career.lying";
        private const string NeutralKey = "answer.neutral";
        private const int Seed = 7;

        private static Candidate CreateCandidate(int expectedSalary, int minSalary, params ResumeField[] embellished)
        {
            return new Candidate(
                CandidateId, "species_test", "name.test.01", "vacancy_test", new string[0], Motivation.Career,
                expectedSalary, minSalary, 1f, embellished, false, 0, "education.test.name", string.Empty, 0, "education.test.name");
        }

        private QuestionTypeDefinition SalaryQuestion()
        {
            QuestionTypeDefinition question = CreateQuestionType("question_salary", ResumeField.Salary);
            SetPrivateField(question, "_neutralAnswerKeys", new List<string> { NeutralKey });
            SetPrivateField(question, "_motivationAnswers", new List<MotivationAnswer>
            {
                CreateMotivationAnswer(Motivation.Career, HonestyFilter.OnlyWhenHonest, HonestKey, Reaction.Calm),
                CreateMotivationAnswer(Motivation.Career, HonestyFilter.OnlyWhenLying, LyingKey, Reaction.Nervous),
                CreateMotivationAnswer(Motivation.Money, HonestyFilter.Any, "answer.money", Reaction.Calm),
            });
            return question;
        }

        private static InterviewAnswer Ask(Candidate candidate, QuestionTypeDefinition question)
        {
            var source = new SignalAnswerSource(
                new TraitSignalsDefinition[0],
                (id, questionType) => CandidateSignalContexts.Create(candidate, questionType),
                Seed);
            return source.GetAnswer(candidate.Id, question);
        }

        [Test]
        public void HonestCandidate_AnswersByMotivation()
        {
            InterviewAnswer answer = Ask(CreateCandidate(120, 100), SalaryQuestion());

            Assert.AreEqual(HonestKey, answer.TextKey);
            Assert.AreEqual(Reaction.Calm, answer.Reaction);
        }

        [Test]
        public void EmbellishedSalary_GivesLyingAnswer()
        {
            InterviewAnswer answer = Ask(CreateCandidate(150, 100, ResumeField.Salary), SalaryQuestion());

            Assert.AreEqual(LyingKey, answer.TextKey);
            Assert.AreEqual(Reaction.Nervous, answer.Reaction);
        }

        [Test]
        public void QuestionWithoutMotivationAnswers_WorksAsBefore()
        {
            QuestionTypeDefinition question = CreateQuestionType("question_test");
            SetPrivateField(question, "_neutralAnswerKeys", new List<string> { NeutralKey });

            Assert.AreEqual(NeutralKey, Ask(CreateCandidate(120, 100), question).TextKey);
        }
    }
}
