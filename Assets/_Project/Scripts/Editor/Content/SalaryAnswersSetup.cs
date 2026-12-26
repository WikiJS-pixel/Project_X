using System;
using MonstrInvest.Core;
using UnityEditor;
using UnityEngine;

namespace MonstrInvest.Editor
{
    /// <summary>
    /// Заполняет у question_salary список Motivation Answers, чтобы не вбивать 16 записей руками.
    /// Нужен один раз. Дальше список правится в Inspector, а этот файл можно удалить.
    /// </summary>
    public static class SalaryAnswersSetup
    {
        private const string AssetPath = "Assets/_Project/Data/QuestionTypes/question_salary.asset";
        private const string ListProperty = "_motivationAnswers";
        private const int VariantsPerCase = 2;

        [MenuItem("MonstrInvest/Content/Fill Salary Answers")]
        private static void Fill()
        {
            var questionType = AssetDatabase.LoadAssetAtPath<QuestionTypeDefinition>(AssetPath);

            if (questionType == null)
            {
                Debug.LogError($"Не найден ассет {AssetPath}.");
                return;
            }

            if (questionType.MotivationAnswers.Count > 0)
            {
                Debug.LogWarning("Motivation Answers у question_salary уже заполнен, ничего не меняю.");
                return;
            }

            var serialized = new SerializedObject(questionType);
            SerializedProperty list = serialized.FindProperty(ListProperty);

            foreach (Motivation motivation in Enum.GetValues(typeof(Motivation)))
            {
                AddAnswers(list, motivation, HonestyFilter.OnlyWhenHonest, "honest", Reaction.Calm);
                AddAnswers(list, motivation, HonestyFilter.OnlyWhenLying, "lying", Reaction.Nervous);
            }

            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            Debug.Log($"question_salary: добавлено ответов {list.arraySize}.");
        }

        private static void AddAnswers(
            SerializedProperty list,
            Motivation motivation,
            HonestyFilter honesty,
            string honestyName,
            Reaction reaction)
        {
            for (int variant = 1; variant <= VariantsPerCase; variant++)
            {
                int index = list.arraySize;
                list.arraySize = index + 1;

                SerializedProperty item = list.GetArrayElementAtIndex(index);
                item.FindPropertyRelative("_motivation").intValue = (int)motivation;
                item.FindPropertyRelative("_honesty").intValue = (int)honesty;
                item.FindPropertyRelative("_reaction").intValue = (int)reaction;
                item.FindPropertyRelative("_textKey").stringValue =
                    $"answer.motivation_{GetKeyName(motivation)}.salary.{honestyName}_{variant:00}";
            }
        }

        private static string GetKeyName(Motivation motivation)
        {
            switch (motivation)
            {
                case Motivation.Money:
                    return "money";
                case Motivation.Stability:
                    return "stability";
                case Motivation.Career:
                    return "career";
                case Motivation.JustNeedJob:
                    return "just_need_job";
                default:
                    throw new ArgumentOutOfRangeException(nameof(motivation), motivation, "Для мотивации нет ключа ответов.");
            }
        }
    }
}
