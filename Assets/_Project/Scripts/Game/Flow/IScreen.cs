using UnityEngine.UIElements;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Экран игры: привязывается к своей разметке один раз, затем показывается и скрывается.
    /// </summary>
    public interface IScreen
    {
        /// <summary>Привязка к разметке экрана. Вызывается до показа и повторно, если разметка перезагрузилась.</summary>
        void Bind(VisualElement root);

        void Show();

        void Hide();
    }
}