using System.Collections.Generic;
using System.Text.RegularExpressions;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Проверяет контент собеседования: ассеты сигналов и строки в таблицах Answers и UI.
    /// Ловит потерянные и непереведённые строки до запуска игры.
    /// Нужны ссылки Unity.Localization и Unity.Localization.Editor в asmdef тестов.
    /// </summary>
    public sealed class InterviewContentTests
    {
        private const string SignalsFolder = "Assets/_Project/Data/Signals";
        private const string TraitsFolder = "Assets/_Project/Data/Traits";
        private const string QuestionTypesFolder = "Assets/_Project/Data/QuestionTypes";
        private const string AnswersTableName = "Answers";
        private const string UiTableName = "UI";

        // Первое слово в фигурных скобках: {name} и {count:plural:...} дают name и count.
        private const string PlaceholderPattern = @"\{\s*([A-Za-z_][A-Za-z0-9_]*)";

        // Сколько разных типов вопросов должно «светить» черту, чтобы игрок мог её заметить.
        private const int MinQuestionTypesPerTrait = 2;

        private static List<T> LoadAll<T>(string folder) where T : UnityEngine.Object
        {
            var result = new List<T>();

            foreach (string guid in AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { folder }))
            {
                result.Add(AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
            }

            return result;
        }

        private static string[] Languages()
        {
            return new[] { Core.SettingsService.LanguageRu, Core.SettingsService.LanguageEn };
        }

        private static string GetText(string tableName, string language, string key)
        {
            StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(tableName);
            Assert.IsNotNull(collection, $"Нет таблицы строк {tableName}");

            var table = collection.GetTable(new LocaleIdentifier(language)) as StringTable;
            Assert.IsNotNull(table, $"В таблице {tableName} нет языка {language}");

            StringTableEntry entry = table.GetEntry(key);
            return entry?.Value;
        }

        // Все ключи ответов: фрагменты сигналов, нейтральные ответы и ответы по мотивации.
        private static HashSet<string> CollectAnswerKeys()
        {
            var keys = new HashSet<string>();

            foreach (TraitSignalsDefinition signals in LoadAll<TraitSignalsDefinition>(SignalsFolder))
            {
                foreach (AnswerFragment fragment in signals.Fragments)
                {
                    if (fragment != null && !string.IsNullOrWhiteSpace(fragment.TextKey))
                    {
                        keys.Add(fragment.TextKey);
                    }
                }
            }

            foreach (QuestionTypeDefinition questionType in LoadAll<QuestionTypeDefinition>(QuestionTypesFolder))
            {
                foreach (string key in questionType.NeutralAnswerKeys)
                {
                    keys.Add(key);
                }

                foreach (MotivationAnswer answer in questionType.MotivationAnswers)
                {
                    keys.Add(answer.TextKey);
                }
            }

            return keys;
        }

        private static string ExtractPlaceholders(string text)
        {
            var names = new SortedSet<string>();

            foreach (Match match in Regex.Matches(text ?? string.Empty, PlaceholderPattern))
            {
                names.Add(match.Groups[1].Value);
            }

            return string.Join(",", names);
        }

        [Test]
        public void Signals_HaveValidIdAndReferences()
        {
            foreach (TraitSignalsDefinition signals in LoadAll<TraitSignalsDefinition>(SignalsFolder))
            {
                Assert.AreEqual(signals.name, signals.Id, $"Id и имя ассета должны совпадать: {signals.name}");
                Assert.IsNotNull(signals.Trait, $"Не назначена черта у {signals.name}");
                Assert.Greater(signals.Fragments.Count, 0, $"Нет фрагментов у {signals.name}");

                for (int i = 0; i < signals.Fragments.Count; i++)
                {
                    AnswerFragment fragment = signals.Fragments[i];
                    Assert.IsNotNull(fragment, $"Фрагмент #{i} пуст у {signals.name}");
                    Assert.IsNotNull(fragment.QuestionType, $"Фрагмент #{i} без типа вопроса у {signals.name}");
                    Assert.IsFalse(string.IsNullOrWhiteSpace(fragment.TextKey), $"Фрагмент #{i} без TextKey у {signals.name}");
                }
            }
        }

        [Test]
        public void EveryTrait_HasExactlyOneSignalsAsset()
        {
            List<TraitSignalsDefinition> allSignals = LoadAll<TraitSignalsDefinition>(SignalsFolder);

            foreach (TraitDefinition trait in LoadAll<TraitDefinition>(TraitsFolder))
            {
                int count = 0;

                foreach (TraitSignalsDefinition signals in allSignals)
                {
                    if (signals.Trait == trait)
                    {
                        count++;
                    }
                }

                Assert.AreEqual(1, count, $"У черты {trait.Id} должен быть ровно один ассет сигналов, найдено {count}");
            }
        }

        [Test]
        public void EverySignalsAsset_CoversEnoughQuestionTypes()
        {
            foreach (TraitSignalsDefinition signals in LoadAll<TraitSignalsDefinition>(SignalsFolder))
            {
                var questionTypes = new HashSet<QuestionTypeDefinition>();

                foreach (AnswerFragment fragment in signals.Fragments)
                {
                    questionTypes.Add(fragment.QuestionType);
                }

                Assert.GreaterOrEqual(questionTypes.Count, MinQuestionTypesPerTrait, $"Черту {signals.Id} игрок сможет заметить только в {questionTypes.Count} типе вопроса");
            }
        }

        [Test]
        public void AnswerTexts_ExistForEveryLanguage()
        {
            foreach (string key in CollectAnswerKeys())
            {
                foreach (string language in Languages())
                {
                    string text = GetText(AnswersTableName, language, key);
                    Assert.IsFalse(string.IsNullOrWhiteSpace(text), $"Нет текста ответа {key} для языка {language}");
                }
            }
        }

        [Test]
        public void AnswerTexts_UseSamePlaceholdersInEveryLanguage()
        {
            foreach (string key in CollectAnswerKeys())
            {
                string russian = ExtractPlaceholders(GetText(AnswersTableName, Core.SettingsService.LanguageRu, key));
                string english = ExtractPlaceholders(GetText(AnswersTableName, Core.SettingsService.LanguageEn, key));

                Assert.AreEqual(russian, english, $"В ответе {key} разные подстановки в ru и en");
            }
        }

        [Test]
        public void QuestionTypeNames_ExistForEveryLanguage()
        {
            foreach (QuestionTypeDefinition questionType in LoadAll<QuestionTypeDefinition>(QuestionTypesFolder))
            {
                foreach (string language in Languages())
                {
                    string text = GetText(UiTableName, language, questionType.NameKey);
                    Assert.IsFalse(string.IsNullOrWhiteSpace(text), $"Нет названия {questionType.NameKey} для языка {language}");
                }
            }
        }
    }
}
