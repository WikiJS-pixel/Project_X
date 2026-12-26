using System;
using System.Collections.Generic;
using System.Reflection;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEngine;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Основа для тестов, которым нужны определения (ScriptableObject): создаёт их и сама удаляет после теста.
    /// Определения А настраиваются через internal SetUpForTests, остальные поля — через рефлексию.
    /// </summary>
    public abstract class ScriptableObjectTestBase
    {
        private readonly List<ScriptableObject> _created = new List<ScriptableObject>();

        [TearDown]
        public void DestroyCreatedAssets()
        {
            foreach (ScriptableObject created in _created)
            {
                UnityEngine.Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        protected VacancyDefinition CreateVacancy(float baseProductivity, EconomyRole economyRole)
        {
            var vacancy = ScriptableObject.CreateInstance<VacancyDefinition>();
            _created.Add(vacancy);
            vacancy.SetUpForTests(baseProductivity, economyRole);
            return vacancy;
        }

        protected TraitDefinition CreateTrait(float defaultModifier, params RoleModifier[] modifiers)
        {
            var trait = ScriptableObject.CreateInstance<TraitDefinition>();
            _created.Add(trait);
            trait.SetUpForTests(defaultModifier, modifiers);
            return trait;
        }

        protected TraitDefinition CreateTraitWithMoraleDelta(int teamMoraleDelta)
        {
            TraitDefinition trait = CreateTrait(1f);
            SetPrivateField(trait, "_teamMoraleDelta", teamMoraleDelta);
            return trait;
        }

        protected QuestionTypeDefinition CreateQuestionType(string id, params ResumeField[] checkedFields)
        {
            var questionType = ScriptableObject.CreateInstance<QuestionTypeDefinition>();
            _created.Add(questionType);
            SetPrivateField(questionType, "_id", id);
            SetPrivateField(questionType, "_checkedFields", new List<ResumeField>(checkedFields));
            return questionType;
        }

        protected static MotivationAnswer CreateMotivationAnswer(Motivation motivation, HonestyFilter honesty, string textKey, Reaction reaction)
        {
            var answer = new MotivationAnswer();
            SetPrivateField(answer, "_motivation", motivation);
            SetPrivateField(answer, "_honesty", honesty);
            SetPrivateField(answer, "_textKey", textKey);
            SetPrivateField(answer, "_reaction", reaction);
            return answer;
        }

        protected static void SetPrivateField(object target, string fieldName, object value)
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
