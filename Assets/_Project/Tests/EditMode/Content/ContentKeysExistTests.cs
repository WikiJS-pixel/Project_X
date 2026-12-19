using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Localization;
using MonstrInvest.Core;

namespace MonstrInvest.Tests
{
    public class ContentKeysExistTests
    {
        private const string TableName = "Content";
        private static readonly string[] Locales = { "ru", "en" };

        private static IEnumerable<T> LoadAll<T>() where T : UnityEngine.Object =>
            AssetDatabase.FindAssets($"t:{typeof(T).Name}")
                .Select(g => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(g)));

        private static void AssertKeyExists(StringTableCollection collection, string key, string owner)
        {
            Assert.IsFalse(string.IsNullOrEmpty(key), $"{owner}: пустой ключ");
            Assert.IsNotNull(collection.SharedData.GetEntry(key),
                $"{owner}: ключ '{key}' не найден в таблице {TableName}");

            foreach (var code in Locales)
            {
                var table = collection.GetTable(code) as UnityEngine.Localization.Tables.StringTable;
                Assert.IsNotNull(table, $"{owner}: нет таблицы {TableName} для {code}");
                var entry = table.GetEntry(key);
                Assert.IsTrue(entry != null && !string.IsNullOrWhiteSpace(entry.LocalizedValue),
                    $"{owner}: ключ '{key}' не переведён для {code}");
            }
        }

        [Test]
        public void SpeciesKeys_ExistInContent()
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection(TableName);
            Assert.IsNotNull(collection, $"Нет таблицы {TableName}");

            foreach (var species in LoadAll<SpeciesDefinition>())
            {
                AssertKeyExists(collection, species.NameKey, $"Species '{species.name}' NameKey");
                foreach (var key in species.FirstNameKeys)
                    AssertKeyExists(collection, key, $"Species '{species.name}' FirstNameKeys");
            }
        }

        [Test]
        public void VacancyKeys_ExistInContent()
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection(TableName);
            foreach (var vacancy in LoadAll<VacancyDefinition>())
                AssertKeyExists(collection, vacancy.NameKey, $"Vacancy '{vacancy.name}' NameKey");
        }
    }
}