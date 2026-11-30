using UnityEngine;
using UnityEngine.UIElements;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Экран-заглушка A. Проверяет каркас UI: кириллицу, тему, клик по кнопке
    /// и переключение экранов через ScreenRouter. Удалить, когда появятся настоящие экраны.
    /// </summary>
    public sealed class StubAScreen : ScreenBase
    {
        private const string NextButtonName = "NextButton";

        [SerializeField] private ScreenRouter _router;

        private Button _nextButton;

        protected override void OnBind()
        {
            _nextButton = Root.Q<Button>(NextButtonName);
            UiText.Bind(_nextButton, "ui.menu.new_game");
        }

        protected override void OnShown()
        {
            _nextButton.clicked += OnNextClicked;
        }

        protected override void OnHidden()
        {
            _nextButton.clicked -= OnNextClicked;
        }

        private void OnNextClicked()
        {
            _router.Show<StubBScreen>();
        }
    }
}