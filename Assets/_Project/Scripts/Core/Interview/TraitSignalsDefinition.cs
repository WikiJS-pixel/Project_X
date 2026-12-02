using System.Collections.Generic;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Определяет, как конкретная черта проявляется в ответах на вопросы собеседования.
    /// Хранится отдельно от TraitDefinition, чтобы тексты и черты правились без конфликтов.
    /// </summary>
    [CreateAssetMenu(fileName = "signals_", menuName = "MonstrInvest/Interview/Trait Signals")]
    public sealed class TraitSignalsDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private TraitDefinition _trait;
        [SerializeField] private List<AnswerFragment> _fragments = new List<AnswerFragment>();

        public string Id => _id;
        public TraitDefinition Trait => _trait;
        public IReadOnlyList<AnswerFragment> Fragments => _fragments;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(_id))
            {
                Debug.LogWarning($"[{name}] Не задан Id у TraitSignalsDefinition.", this);
            }
            else if (_id != name)
            {
                Debug.LogWarning($"[{name}] Id '{_id}' не совпадает с именем ассета '{name}'.", this);
            }

            if (_trait == null)
            {
                Debug.LogWarning($"[{name}] Не назначена черта (_trait) у TraitSignalsDefinition.", this);
            }

            if (_fragments == null || _fragments.Count == 0)
            {
                Debug.LogWarning($"[{name}] Список фрагментов ответов (_fragments) пуст.", this);
                return;
            }

            for (int i = 0; i < _fragments.Count; i++)
            {
                AnswerFragment fragment = _fragments[i];

                if (fragment == null)
                {
                    Debug.LogWarning($"[{name}] Фрагмент #{i} равен null.", this);
                    continue;
                }

                if (fragment.QuestionType == null)
                {
                    Debug.LogWarning($"[{name}] Фрагмент #{i} не привязан к QuestionType.", this);
                }

                if (string.IsNullOrWhiteSpace(fragment.TextKey))
                {
                    Debug.LogWarning($"[{name}] Фрагмент #{i} имеет пустой TextKey.", this);
                }
            }
        }
#endif
    }
}