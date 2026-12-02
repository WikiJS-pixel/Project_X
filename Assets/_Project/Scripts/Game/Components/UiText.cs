using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Привязывает текст элемента UI Toolkit (Label, Button и т.п.) к ключу таблицы строк.
    /// Текст сам обновляется при смене языка. Вызывать из OnBind() экрана
    /// или при создании элемента списка.
    /// </summary>
    public static class UiText
    {
        /// <summary>Кнопки, заголовки, названия типов вопросов.</summary>
        public const string UiTable = "UI";

        /// <summary>Ответы кандидатов.</summary>
        public const string AnswersTable = "Answers";

        /// <summary>Виды, черты, вакансии, имена.</summary>
        public const string ContentTable = "Content";

        private const string TextProperty = "text";

        public static void Bind(VisualElement element, string key)
        {
            Bind(element, UiTable, key);
        }

        public static void Bind(VisualElement element, string tableName, string key)
        {
            element.SetBinding(TextProperty, new LocalizedString(tableName, key));
        }

        public static void Bind(
            VisualElement element,
            string tableName,
            string key,
            IReadOnlyDictionary<string, object> arguments)
        {
            var localizedString = new LocalizedString(tableName, key);

            if (arguments != null && arguments.Count > 0)
            {
                localizedString.Arguments = new object[] { arguments };
            }

            element.SetBinding(TextProperty, localizedString);
        }

        public static void Unbind(VisualElement element)
        {
            element?.ClearBinding(TextProperty);
        }
    }
}