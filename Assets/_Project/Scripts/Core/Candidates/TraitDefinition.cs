using System;
using System.Collections.Generic;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Определение черты кандидата. Поля — по Docs/data-model.md, раздел 4.2.
    /// </summary>
    [CreateAssetMenu(fileName = "trait_new", menuName = "MonstrInvest/Trait Definition", order = 1)]
    public sealed class TraitDefinition : ScriptableObject
    {
        [Tooltip("Уникальный Id: trait_<имя>. Совпадает с именем ассета. После слияния в main не меняется.")]
        [SerializeField] private string _id;

        [Tooltip("Ключ локализации названия: trait.<имя>.name. Игрок видит его только в отчёте и в отладке.")]
        [SerializeField] private string _nameKey;

        [SerializeField] private TraitPolarity _polarity;

        [Tooltip("Множители продуктивности для конкретных должностей.")]
        [SerializeField] private List<RoleModifier> _roleModifiers = new List<RoleModifier>();

        [Tooltip("Множитель для должностей, которых нет в списке выше (обычно 1).")]
        [Min(0f)]
        [SerializeField] private float _defaultModifier = 1f;

        [Tooltip("Сколько черта добавляет (+) или отнимает (−) у морали команды в неделю.")]
        [SerializeField] private int _teamMoraleDelta;

        public string Id => _id;
        public string NameKey => _nameKey;
        public TraitPolarity Polarity => _polarity;
        public IReadOnlyList<RoleModifier> RoleModifiers => _roleModifiers;
        public float DefaultModifier => _defaultModifier;
        public int TeamMoraleDelta => _teamMoraleDelta;

        /// <summary>Множитель продуктивности черты на этой должности.</summary>
        public float GetProductivityMultiplier(VacancyDefinition vacancy)
        {
            if (vacancy == null)
            {
                throw new ArgumentNullException(nameof(vacancy));
            }

            foreach (RoleModifier modifier in _roleModifiers)
            {
                if (modifier.Vacancy == vacancy)
                {
                    return modifier.ProductivityMultiplier;
                }
            }

            return _defaultModifier;
        }

        // internal: видно только внутри Core и в тестах (благодаря AssemblyInfo.cs).
        // Игровой код вызвать этот метод не может, поэтому определения во время игры не испортить.
        internal void SetUpForTests(float defaultModifier, params RoleModifier[] modifiers)
        {
            _defaultModifier = defaultModifier;
            _roleModifiers = new List<RoleModifier>(modifiers);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!string.IsNullOrEmpty(_id) && _id != name)
            {
                Debug.LogWarning(
                    $"[{name}] Id '{_id}' не совпадает с именем ассета (data-model.md, раздел 6).", this);
            }

            // Одна должность — один множитель, иначе непонятно, какой из них действует.
            var seen = new HashSet<VacancyDefinition>();
            foreach (RoleModifier modifier in _roleModifiers)
            {
                if (modifier.Vacancy != null && !seen.Add(modifier.Vacancy))
                {
                    Debug.LogWarning(
                        $"[{name}] Должность '{modifier.Vacancy.name}' указана в Role Modifiers дважды.", this);
                }
            }
        }
#endif
    }
}