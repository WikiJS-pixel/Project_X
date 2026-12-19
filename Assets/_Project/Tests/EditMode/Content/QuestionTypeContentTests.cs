using System.Collections.Generic;
using System.Text.RegularExpressions;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEditor;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Проверяет ассеты типов вопросов в Data/QuestionTypes: ловит опечатки в контенте до запуска игры.
    /// </summary>
    public sealed class QuestionTypeContentTests
    {
        private const string QuestionTypesFolder = "Assets/_Project/Data/QuestionTypes";
        private const string IdPattern = "^question_[a-z0-9_]+$";
        private const string ReferenceCallId = "question_reference_call";
        private const int MinSlotCost = 1;
        private const int MaxSlotCost = 2;

        private static List<QuestionTypeDefinition> LoadAll()
        {
            var result = new List<QuestionTypeDefinition>();
            string[] guids = AssetDatabase.FindAssets("t:QuestionTypeDefinition", new[] { QuestionTypesFolder });

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                result.Add(AssetDatabase.LoadAssetAtPath<QuestionTypeDefinition>(path));
            }

            return result;
        }

        // Типы вопросов первой версии (GDD, раздел 7).
        private static string[] ExpectedIds()
        {
            return new[]
            {
                "question_skills",
                "question_situational",
                "question_personal",
                "question_salary",
                "question_practical",
                ReferenceCallId,
            };
        }

        [Test]
        public void FirstVersion_HasAllExpectedQuestionTypes()
        {
            var ids = new HashSet<string>();

            foreach (QuestionTypeDefinition definition in LoadAll())
            {
                ids.Add(definition.Id);
            }

            foreach (string expected in ExpectedIds())
            {
                Assert.IsTrue(ids.Contains(expected), $"Нет типа вопроса {expected} в {QuestionTypesFolder}");
            }
        }

        [Test]
        public void AllQuestionTypes_HaveIdEqualToAssetName()
        {
            foreach (QuestionTypeDefinition definition in LoadAll())
            {
                Assert.AreEqual(definition.name, definition.Id, $"Id и имя ассета должны совпадать: {definition.name}");
            }
        }

        [Test]
        public void AllQuestionTypes_HaveValidIdFormat()
        {
            foreach (QuestionTypeDefinition definition in LoadAll())
            {
                Assert.IsTrue(Regex.IsMatch(definition.Id ?? string.Empty, IdPattern), $"Неверный формат Id у {definition.name}");
            }
        }

        [Test]
        public void AllQuestionTypes_HaveUniqueIds()
        {
            var seen = new HashSet<string>();

            foreach (QuestionTypeDefinition definition in LoadAll())
            {
                Assert.IsTrue(seen.Add(definition.Id), $"Повторяется Id {definition.Id}");
            }
        }

        [Test]
        public void AllQuestionTypes_HaveSlotCostInRange()
        {
            foreach (QuestionTypeDefinition definition in LoadAll())
            {
                Assert.GreaterOrEqual(definition.SlotCost, MinSlotCost, $"Слишком малая цена у {definition.Id}");
                Assert.LessOrEqual(definition.SlotCost, MaxSlotCost, $"Слишком большая цена у {definition.Id}");
            }
        }

        [Test]
        public void AllQuestionTypes_HaveNameKey()
        {
            foreach (QuestionTypeDefinition definition in LoadAll())
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(definition.NameKey), $"Не задан NameKey у {definition.Id}");
            }
        }

        [Test]
        public void AllQuestionTypes_HaveNeutralAnswers()
        {
            foreach (QuestionTypeDefinition definition in LoadAll())
            {
                Assert.Greater(definition.NeutralAnswerKeys.Count, 0, $"Нет нейтральных ответов у {definition.Id}");
            }
        }

        [Test]
        public void EveryResumeField_IsCheckedBySomeQuestionType()
        {
            var checkedFields = new HashSet<ResumeField>();

            foreach (QuestionTypeDefinition definition in LoadAll())
            {
                foreach (ResumeField field in definition.CheckedFields)
                {
                    checkedFields.Add(field);
                }
            }

            foreach (ResumeField field in System.Enum.GetValues(typeof(ResumeField)))
            {
                Assert.IsTrue(checkedFields.Contains(field), $"Ни один вопрос не проверяет пункт резюме {field}: ложь в нём нельзя поймать");
            }
        }

        [Test]
        public void OnlyReferenceCall_RequiresPreviousJob()
        {
            foreach (QuestionTypeDefinition definition in LoadAll())
            {
                bool expected = definition.Id == ReferenceCallId;
                Assert.AreEqual(expected, definition.RequiresPreviousJob, $"Неверное RequiresPreviousJob у {definition.Id}");
            }
        }
    }
}