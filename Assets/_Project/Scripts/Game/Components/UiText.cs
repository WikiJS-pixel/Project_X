using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Привязывает текст элемента UI Toolkit (Label, Button и т.п.) к ключу таблицы UI.
    /// Текст сам обновляется при смене языка. Вызывать из OnBind() экрана.
    /// </summary>
    public static class UiText
    {
        private const string TableName = "UI";
        private const string TextProperty = "text";

        public static void Bind(VisualElement element, string key)
        {
            element.SetBinding(TextProperty, new LocalizedString(TableName, key));
        }
    }
}
