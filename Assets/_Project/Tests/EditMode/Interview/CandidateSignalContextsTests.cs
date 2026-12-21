using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class CandidateSignalContextsTests : ScriptableObjectTestBase
    {
        private const string TraitA = "trait_a";
        private const string TraitB = "trait_b";
        private const string QuestionId = "question_test";

        private static Candidate CreateCandidate(params ResumeField[] embellishedFields)
        {
            return new Candidate(
                id: "cand_0001",
                speciesId: "species_test",
                nameKey: "name.test.01",
                vacancyId: "vacancy_test",
                traitIds: new[] { TraitA, TraitB },
                motivation: Motivation.Money,
                expectedSalary: 100,
                minSalary: 80,
                productivity: 1f,
                embellishedFields: embellishedFields,
                hasPreviousJob: true,
                claimedExperienceYears: 5,
                claimedEducationKey: "education.college.name",
                lastCompanyKey: "company.01.name",
                realExperienceYears: 2,
                realEducationKey: "education.courses.name");
        }

        [Test]
        public void Create_WhenCandidateEmbellishedCheckedField_IsLying()
        {
            QuestionTypeDefinition question = CreateQuestionType(QuestionId, ResumeField.Experience);
            Candidate candidate = CreateCandidate(ResumeField.Experience);

            CandidateSignalContext context = CandidateSignalContexts.Create(candidate, question);

            Assert.IsTrue(context.IsLying);
        }

        [Test]
        public void Create_WhenEmbellishedFieldIsNotChecked_IsNotLying()
        {
            QuestionTypeDefinition question = CreateQuestionType(QuestionId, ResumeField.Experience);
            Candidate candidate = CreateCandidate(ResumeField.Salary);

            CandidateSignalContext context = CandidateSignalContexts.Create(candidate, question);

            Assert.IsFalse(context.IsLying);
        }

        [Test]
        public void Create_WhenOneOfSeveralCheckedFieldsIsEmbellished_IsLying()
        {
            QuestionTypeDefinition question = CreateQuestionType(QuestionId, ResumeField.Experience, ResumeField.Education);
            Candidate candidate = CreateCandidate(ResumeField.Education);

            CandidateSignalContext context = CandidateSignalContexts.Create(candidate, question);

            Assert.IsTrue(context.IsLying);
        }

        [Test]
        public void Create_WhenQuestionChecksNothing_IsNeverLying()
        {
            QuestionTypeDefinition question = CreateQuestionType(QuestionId);
            Candidate candidate = CreateCandidate(
                ResumeField.Experience, ResumeField.Education, ResumeField.PreviousJobs, ResumeField.Salary);

            CandidateSignalContext context = CandidateSignalContexts.Create(candidate, question);

            Assert.IsFalse(context.IsLying);
        }

        [Test]
        public void Create_WhenCandidateEmbellishedNothing_IsNotLying()
        {
            QuestionTypeDefinition question = CreateQuestionType(QuestionId, ResumeField.Experience);
            Candidate candidate = CreateCandidate();

            CandidateSignalContext context = CandidateSignalContexts.Create(candidate, question);

            Assert.IsFalse(context.IsLying);
        }

        [Test]
        public void Create_ReturnsCandidateTraits()
        {
            QuestionTypeDefinition question = CreateQuestionType(QuestionId);
            Candidate candidate = CreateCandidate();

            CandidateSignalContext context = CandidateSignalContexts.Create(candidate, question);

            CollectionAssert.AreEqual(new[] { TraitA, TraitB }, context.TraitIds);
        }

        [Test]
        public void Create_WhenCandidateNull_Throws()
        {
            QuestionTypeDefinition question = CreateQuestionType(QuestionId);

            Assert.Throws<ArgumentNullException>(() => CandidateSignalContexts.Create(null, question));
        }

        [Test]
        public void Create_WhenQuestionNull_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => CandidateSignalContexts.Create(CreateCandidate(), null));
        }
    }
}
