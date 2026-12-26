using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace MonstrInvest.Editor
{
    /// <summary>
    /// Добавляет строки в таблицу локализации из текстового файла, чтобы не вбивать их руками.
    /// Формат: одна строка — «ключ [Tab] русский [Tab] английский», UTF-8. Строки с # в начале пропускаются.
    /// Уже заполненные переводы не меняет. Записи с {подстановками} сразу помечает Smart.
    /// </summary>
    public static class LocalizationTsvImporter
    {
        private const string MenuPath = "MonstrInvest/Localization/";
        private const string NamedPlaceholderPattern = @"\{\s*[A-Za-z_]";
        private const int ColumnCount = 3;

        [MenuItem(MenuPath + "Import TSV into UI")]
        private static void ImportUi()
        {
            Import("UI");
        }

        [MenuItem(MenuPath + "Import TSV into Answers")]
        private static void ImportAnswers()
        {
            Import("Answers");
        }

        [MenuItem(MenuPath + "Import TSV into Content")]
        private static void ImportContent()
        {
            Import("Content");
        }

        private static void Import(string tableName)
        {
            string path = EditorUtility.OpenFilePanel($"Строки для таблицы {tableName}", string.Empty, "tsv");

            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(tableName);

            if (collection == null)
            {
                Debug.LogError($"Нет таблицы строк {tableName}.");
                return;
            }

            var russian = collection.GetTable(new LocaleIdentifier("ru")) as StringTable;
            var english = collection.GetTable(new LocaleIdentifier("en")) as StringTable;

            if (russian == null || english == null)
            {
                Debug.LogError($"В таблице {tableName} должны быть языки ru и en.");
                return;
            }

            int added = 0;
            var kept = new List<string>();
            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]) || lines[i].StartsWith("#"))
                {
                    continue;
                }

                string[] columns = lines[i].Split('\t');

                if (columns.Length != ColumnCount)
                {
                    Debug.LogError($"Строка {i + 1}: нужно {ColumnCount} столбца через Tab, найдено {columns.Length}. Строка пропущена.");
                    continue;
                }

                string key = columns[0].Trim();
                added += AddIfEmpty(russian, key, columns[1].Trim(), kept);
                added += AddIfEmpty(english, key, columns[2].Trim(), kept);
            }

            EditorUtility.SetDirty(russian);
            EditorUtility.SetDirty(english);
            EditorUtility.SetDirty(collection.SharedData);
            AssetDatabase.SaveAssets();

            string keptText = kept.Count == 0 ? string.Empty : "\nУже были, не изменены:\n" + string.Join("\n", kept);
            Debug.Log($"Таблица {tableName}: добавлено переводов {added}.{keptText}");
        }

        private static int AddIfEmpty(StringTable table, string key, string text, List<string> kept)
        {
            StringTableEntry existing = table.GetEntry(key);

            if (existing != null && !string.IsNullOrEmpty(existing.Value))
            {
                kept.Add($"{key} ({table.LocaleIdentifier.Code})");
                return 0;
            }

            StringTableEntry entry = table.AddEntry(key, text);
            entry.IsSmart = Regex.IsMatch(text, NamedPlaceholderPattern);
            return 1;
        }
    }
}
