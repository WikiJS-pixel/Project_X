using System;
using System.Reflection;
using MonstrInvest.Core;
using UnityEngine;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Создаёт определения (ScriptableObject) для тестов. Поля у них [SerializeField] private,
    /// поэтому значения задаём через рефлексию. Освобождать объекты должен тест (Object.DestroyImmediate).
    /// </summary>
    internal static class TestDefinitions
    {
        public static QuestionTypeDefinition CreateQuestionType(string id, int slotCost, bool requiresPreviousJob = false)
        {
            QuestionTypeDefinition definition = ScriptableObject.CreateInstance<QuestionTypeDefinition>();
            SetField(definition, "_id", id);
            SetField(definition, "_slotCost", slotCost);
            SetField(definition, "_requiresPreviousJob", requiresPreviousJob);
            return definition;
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

            if (field == null)
            {
                throw new MissingFieldException(target.GetType().Name, fieldName);
            }

            field.SetValue(target, value);
        }
    }
}
