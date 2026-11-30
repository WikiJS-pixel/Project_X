using UnityEngine;
using UnityEngine.SceneManagement;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Сборщик сцены MainMenu. Создаёт настройки, передаёт их экрану настроек
    /// и решает, что делают кнопки меню.
    /// </summary>
    public sealed class MenuBootstrap : MonoBehaviour
    {
        [SerializeField] private ScreenRouter _router;
        [SerializeField] private SettingsApplier _settingsApplier;
        [SerializeField] private MainMenuScreen _mainMenuScreen;
        [SerializeField] private SettingsScreen _settingsScreen;

        private void Start()
        {
            SettingsService settings = SettingsFactory.Create();
            _settingsApplier.Initialize(settings);
            _settingsScreen.Initialize(settings);

            _mainMenuScreen.NewGameClicked += OnNewGameClicked;
            _mainMenuScreen.SettingsClicked += OnSettingsClicked;
            _mainMenuScreen.ExitClicked += OnExitClicked;
            _settingsScreen.BackClicked += OnBackClicked;

            _router.Show<MainMenuScreen>();
        }

        private void OnDestroy()
        {
            _mainMenuScreen.NewGameClicked -= OnNewGameClicked;
            _mainMenuScreen.SettingsClicked -= OnSettingsClicked;
            _mainMenuScreen.ExitClicked -= OnExitClicked;
            _settingsScreen.BackClicked -= OnBackClicked;
        }

        private void OnNewGameClicked()
        {
            SceneManager.LoadScene(SceneNames.Game);
        }

        private void OnSettingsClicked()
        {
            _router.Show<SettingsScreen>();
        }

        private void OnBackClicked()
        {
            _router.Show<MainMenuScreen>();
        }

        private void OnExitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
