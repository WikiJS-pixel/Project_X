using System.Collections.Generic;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Определение вида монстра. Поля — по Docs/data-model.md, раздел 4.1.
    /// </summary>
    [CreateAssetMenu(fileName = "species_new", menuName = "MonstrInvest/Species Definition", order = 2)]
    public sealed class SpeciesDefinition : ScriptableObject
    {
        [Tooltip("Уникальный Id: species_<имя>. Совпадает с именем ассета. После слияния в main не меняется.")]
        [SerializeField] private string _id;

        [Tooltip("Ключ локализации названия вида: species.<имя>.name")]
        [SerializeField] private string _nameKey;

        [Tooltip("Черты, которые чаще встречаются у этого вида, и их веса.")]
        [SerializeField] private List<WeightedTrait> _typicalTraits = new List<WeightedTrait>();

        [Tooltip("Ключи имён для генератора: name.<вид>.01, name.<вид>.02 ...")]
        [SerializeField] private List<string> _firstNameKeys = new List<string>();

        [Tooltip("Цвет заглушки портрета, пока нет арта.")]
        [SerializeField] private Color _placeholderColor = Color.gray;

        public string Id => _id;
        public string NameKey => _nameKey;
        public IReadOnlyList<WeightedTrait> TypicalTraits => _typicalTraits;
        public IReadOnlyList<string> FirstNameKeys => _firstNameKeys;
        public Color PlaceholderColor => _placeholderColor;

        // Для тестов генератора (шаг 9): виден только в Core и в тестах.
        internal void SetUpForTests(string id, List<WeightedTrait> typicalTraits, List<string> firstNameKeys)
        {
            _id = id;
            _typicalTraits = typicalTraits;
            _firstNameKeys = firstNameKeys;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!string.IsNullOrEmpty(_id) && _id != name)
            {
                Debug.LogWarning(
                    $"[{name}] Id '{_id}' не совпадает с именем ассета (data-model.md, раздел 6).", this);
            }

            if (_firstNameKeys.Count == 0)
            {
                Debug.LogWarning($"[{name}] Не задано ни одного имени — генератор не сможет назвать кандидата.", this);
            }
        }
#endif
    }
}