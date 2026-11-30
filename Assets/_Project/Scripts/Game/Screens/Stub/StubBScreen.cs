using UnityEngine;
using UnityEngine.UIElements;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Экран-заглушка B. Пара к StubAScreen: возвращает на экран A.
    /// Удалить, когда появятся настоящие экраны.
    /// </summary>
    public sealed class StubBScreen : ScreenBase
    {
        private const string BackButtonName = "BackButton";

        [SerializeField] private ScreenRouter _router;

        private Button _backButton;

        protected override void OnBind()
        {
            _backButton = Root.Q<Button>(BackButtonName);
        }

        protected override void OnShown()
        {
            _backButton.clicked += OnBackClicked;
        }

        protected override void OnHidden()
        {
            _backButton.clicked -= OnBackClicked;
        }

        private void OnBackClicked()
        {
            _router.Show<StubAScreen>();
        }
    }
}