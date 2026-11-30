using System;
using UnityEngine.UIElements;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Главное меню. Только сообщает о нажатиях, а что делать дальше, решает Bootstrap сцены.
    /// </summary>
    public sealed class MainMenuScreen : ScreenBase
    {
        private const string TitleLabelName = "TitleLabel";
        private const string NewGameButtonName = "NewGameButton";
        private const string SettingsButtonName = "SettingsButton";
        private const string ExitButtonName = "ExitButton";

        private const string TitleKey = "ui.menu.title";
        private const string NewGameKey = "ui.menu.new_game";
        private const string SettingsKey = "ui.menu.settings";
        private const string ExitKey = "ui.menu.exit";

        private Button _newGameButton;
        private Button _settingsButton;
        private Button _exitButton;

        public event Action NewGameClicked;

        public event Action SettingsClicked;

        public event Action ExitClicked;

        protected override void OnBind()
        {
            UiText.Bind(Require<Label>(TitleLabelName), TitleKey);

            _newGameButton = Require<Button>(NewGameButtonName);
            UiText.Bind(_newGameButton, NewGameKey);

            _settingsButton = Require<Button>(SettingsButtonName);
            UiText.Bind(_settingsButton, SettingsKey);

            _exitButton = Require<Button>(ExitButtonName);
            UiText.Bind(_exitButton, ExitKey);
        }

        protected override void OnShown()
        {
            _newGameButton.clicked += OnNewGameClicked;
            _settingsButton.clicked += OnSettingsClicked;
            _exitButton.clicked += OnExitClicked;
        }

        protected override void OnHidden()
        {
            _newGameButton.clicked -= OnNewGameClicked;
            _settingsButton.clicked -= OnSettingsClicked;
            _exitButton.clicked -= OnExitClicked;
        }

        private void OnNewGameClicked()
        {
            NewGameClicked?.Invoke();
        }

        private void OnSettingsClicked()
        {
            SettingsClicked?.Invoke();
        }

        private void OnExitClicked()
        {
            ExitClicked?.Invoke();
        }
    }
}
