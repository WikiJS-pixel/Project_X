using System;
using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEditor;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Зарплатный вопрос на настоящих ассетах: у каждой мотивации есть честный и лживый ответ,
    /// а оценка минимума не расходится с тем, что выдаёт CandidateGenerator.
    /// </summary>
    public sealed class SalaryEstimateContentTests
    {
        private const string SalaryQuestionPath = "Assets/_Project/Data/QuestionTypes/question_salary.asset";
        private const string SpeciesFolder = "Assets/_Project/Data/Species";
        private const string VacanciesFolder = "Assets/_Project/Data/Vacancies";
        private const int Seed = 20260806;
        private const int RoundsToCheck = 50;

        private static List<T> LoadAll<T>(string folder) where T : UnityEngine.Object
        {
            var result = new List<T>();

            foreach (string guid in AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { folder }))
            {
                result.Add(AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
            }

            return result;
        }

        [Test]
        public void SalaryQuestion_HasAnswersForEveryMotivation()
        {
            var question = AssetDatabase.LoadAssetAtPath<QuestionTypeDefinition>(SalaryQuestionPath);
            Assert.IsNotNull(question, $"Нет ассета {SalaryQuestionPath}");

            foreach (Motivation motivation in Enum.GetValues(typeof(Motivation)))
            {
                Assert.IsTrue(HasAnswer(question, motivation, HonestyFilter.OnlyWhenHonest), $"Нет честного ответа для {motivation}");
                Assert.IsTrue(HasAnswer(question, motivation, HonestyFilter.OnlyWhenLying), $"Нет лживого ответа для {motivation}");
            }
        }

        [Test]
        public void Estimate_ContainsRealMinimumOfGeneratedCandidates()
        {
            List<SpeciesDefinition> species = LoadAll<SpeciesDefinition>(SpeciesFolder);

            foreach (VacancyDefinition vacancy in LoadAll<VacancyDefinition>(VacanciesFolder))
            {
                var generator = new CandidateGenerator(Seed, species);

                for (int round = 1; round <= RoundsToCheck; round++)
                {
                    foreach (Candidate candidate in generator.Generate(vacancy, round))
                    {
                        foreach (bool asked in new[] { false, true })
                        {
                            SalaryEstimate estimate = SalaryEstimator.EstimateMinSalary(candidate, asked);
                            Assert.IsTrue(
                                estimate.Min <= candidate.MinSalary && candidate.MinSalary <= estimate.Max,
                                $"{vacancy.Id}, {candidate.Id}: минимум {candidate.MinSalary} вне {estimate.Min}–{estimate.Max}");
                        }
                    }
                }
            }
        }

        private static bool HasAnswer(QuestionTypeDefinition question, Motivation motivation, HonestyFilter honesty)
        {
            foreach (MotivationAnswer answer in question.MotivationAnswers)
            {
                if (answer.Motivation == motivation && answer.Honesty == honesty)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
