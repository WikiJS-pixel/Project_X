using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using SettingsService = MonstrInvest.Core.SettingsService;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Сквозная проверка контента: на много раундов генерируем кандидатов и убеждаемся, что на любой разрешённый
    /// вопрос находится ответ, а его текст есть в таблице Answers на обоих языках.
    /// Нужны ссылки Unity.Localization и Unity.Localization.Editor в asmdef тестов.
    /// </summary>
    public sealed class InterviewRoundContentTests
    {
        private const string SpeciesFolder = "Assets/_Project/Data/Species";
        private const string VacanciesFolder = "Assets/_Project/Data/Vacancies";
        private const string SignalsFolder = "Assets/_Project/Data/Signals";
        private const string QuestionTypesFolder = "Assets/_Project/Data/QuestionTypes";
        private const string AnswersTableName = "Answers";

        private const int Seed = 20260806;
        private const int RoundsToCheck = 20;

        private static List<T> LoadAll<T>(string folder) where T : UnityEngine.Object
        {
            var result = new List<T>();

            foreach (string guid in AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { folder }))
            {
                result.Add(AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
            }

            return result;
        }

        private static string GetAnswerText(string language, string key)
        {
            StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(AnswersTableName);
            Assert.IsNotNull(collection, $"Нет таблицы строк {AnswersTableName}");

            var table = collection.GetTable(new LocaleIdentifier(language)) as StringTable;
            Assert.IsNotNull(table, $"В таблице {AnswersTableName} нет языка {language}");

            return table.GetEntry(key)?.Value;
        }

        [Test]
        public void GeneratedCandidates_GetExistingAnswerForEveryAllowedQuestion()
        {
            List<SpeciesDefinition> species = LoadAll<SpeciesDefinition>(SpeciesFolder);
            List<VacancyDefinition> vacancies = LoadAll<VacancyDefinition>(VacanciesFolder);
            List<TraitSignalsDefinition> signals = LoadAll<TraitSignalsDefinition>(SignalsFolder);
            List<QuestionTypeDefinition> questionTypes = LoadAll<QuestionTypeDefinition>(QuestionTypesFolder);

            Assert.Greater(species.Count, 0, $"Нет видов в {SpeciesFolder}");
            Assert.Greater(vacancies.Count, 0, $"Нет должностей в {VacanciesFolder}");
            Assert.Greater(signals.Count, 0, $"Нет сигналов в {SignalsFolder}");
            Assert.Greater(questionTypes.Count, 0, $"Нет типов вопросов в {QuestionTypesFolder}");

            var checkedKeys = new HashSet<string>();

            foreach (VacancyDefinition vacancy in vacancies)
            {
                var generator = new CandidateGenerator(Seed, species);

                for (int round = 1; round <= RoundsToCheck; round++)
                {
                    IReadOnlyList<Candidate> candidates = generator.Generate(vacancy, round);
                    var candidatesById = new Dictionary<string, Candidate>();

                    foreach (Candidate candidate in candidates)
                    {
                        candidatesById[candidate.Id] = candidate;
                    }

                    var source = new SignalAnswerSource(
                        signals,
                        (candidateId, question) => CandidateSignalContexts.Create(candidatesById[candidateId], question),
                        Seed);

                    foreach (Candidate candidate in candidates)
                    {
                        foreach (QuestionTypeDefinition questionType in questionTypes)
                        {
                            if (questionType.RequiresPreviousJob && !candidate.HasPreviousJob)
                            {
                                continue;
                            }

                            InterviewAnswer answer = source.GetAnswer(candidate.Id, questionType);
                            AssertAnswerTextExists(answer.TextKey, vacancy.Id, round, candidate.Id, questionType.Id, checkedKeys);
                        }
                    }
                }
            }
        }

        private static void AssertAnswerTextExists(
            string textKey,
            string vacancyId,
            int round,
            string candidateId,
            string questionTypeId,
            HashSet<string> checkedKeys)
        {
            string where = $"(должность {vacancyId}, раунд {round}, кандидат {candidateId}, вопрос {questionTypeId})";

            Assert.IsFalse(string.IsNullOrWhiteSpace(textKey), $"Пустой ключ ответа {where}");

            if (!checkedKeys.Add(textKey))
            {
                return;
            }

            foreach (string language in new[] { SettingsService.LanguageRu, SettingsService.LanguageEn })
            {
                string text = GetAnswerText(language, textKey);
                Assert.IsFalse(string.IsNullOrWhiteSpace(text), $"Нет текста ответа {textKey} для языка {language} {where}");
            }
        }
    }
}
