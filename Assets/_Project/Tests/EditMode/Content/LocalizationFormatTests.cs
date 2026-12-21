using System.Collections.Generic;
using System.Text.RegularExpressions;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Строки с именованными подстановками ({name}, {years}) должны быть помечены как Smart:
    /// иначе Unity разбирает их обычным String.Format и бросает FormatException прямо во время игры.
    /// Нужны ссылки Unity.Localization и Unity.Localization.Editor в asmdef тестов.
    /// </summary>
    public sealed class LocalizationFormatTests
    {
        // Именованная подстановка: фигурная скобка и сразу имя ({years}, {name:plural:...}).
        // Позиционные {0} без Smart работают, поэтому их не ищем.
        private const string NamedPlaceholderPattern = @"\{\s*[A-Za-z_]";

        [TestCase("UI")]
        [TestCase("Answers")]
        [TestCase("Content")]
        public void EntriesWithNamedPlaceholders_AreMarkedSmart(string tableName)
        {
            StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(tableName);
            Assert.IsNotNull(collection, $"Нет таблицы строк {tableName}");

            var problems = new List<string>();

            foreach (string language in new[] { SettingsService.LanguageRu, SettingsService.LanguageEn })
            {
                var table = collection.GetTable(new LocaleIdentifier(language)) as StringTable;
                Assert.IsNotNull(table, $"В таблице {tableName} нет языка {language}");

                foreach (KeyValuePair<long, StringTableEntry> pair in table)
                {
                    StringTableEntry entry = pair.Value;

                    if (!string.IsNullOrEmpty(entry.Value)
                        && Regex.IsMatch(entry.Value, NamedPlaceholderPattern)
                        && !entry.IsSmart)
                    {
                        problems.Add($"{tableName} / {entry.Key} / {language}: «{entry.Value}»");
                    }
                }
            }

            Assert.IsEmpty(problems, "Включи Smart у записей с подстановками:\n" + string.Join("\n", problems));
        }
    }
}
