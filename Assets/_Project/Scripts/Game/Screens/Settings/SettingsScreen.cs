using System;
using UnityEngine.UIElements;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Экран настроек: язык, громкость, полный экран. Меняет настройки только через SettingsService.
    /// SettingsService передаёт Bootstrap через Initialize до первого показа.
    /// </summary>
    public sealed class SettingsScreen : ScreenBase
    {
        private const string TitleLabelName = "TitleLabel";
        private const string LanguageLabelName = "LanguageLabel";
        private const string LanguageRuButtonName = "LanguageRuButton";
        private const string LanguageEnButtonName = "LanguageEnButton";
        private const string VolumeLabelName = "VolumeLabel";
        private const string VolumeSliderName = "VolumeSlider";
        private const string FullscreenLabelName = "FullscreenLabel";
        private const string FullscreenToggleName = "FullscreenToggle";
        private const string BackButtonName = "BackButton";

        private const string TitleKey = "ui.settings.title";
        private const string LanguageKey = "ui.settings.language";
        private const string LanguageRuKey = "ui.settings.language_ru";
        private const string LanguageEnKey = "ui.settings.language_en";
        private const string VolumeKey = "ui.settings.volume";
        private const string FullscreenKey = "ui.settings.fullscreen";
        private const string BackKey = "ui.settings.back";

        private const string SelectedOptionClass = "settings__option--selected";

        private SettingsService _settings;

        private Button _languageRuButton;
        private Button _languageEnButton;
        private Slider _volumeSlider;
        private Toggle _fullscreenToggle;
        private Button _backButton;

        public event Action BackClicked;

        public void Initialize(SettingsService settings)
        {
            _settings = settings;
        }

        protected override void OnBind()
        {
            UiText.Bind(Require<Label>(TitleLabelName), TitleKey);
            UiText.Bind(Require<Label>(LanguageLabelName), LanguageKey);
            UiText.Bind(Require<Label>(VolumeLabelName), VolumeKey);
            UiText.Bind(Require<Label>(FullscreenLabelName), FullscreenKey);

            _languageRuButton = Require<Button>(LanguageRuButtonName);
            UiText.Bind(_languageRuButton, LanguageRuKey);

            _languageEnButton = Require<Button>(LanguageEnButtonName);
            UiText.Bind(_languageEnButton, LanguageEnKey);

            _volumeSlider = Require<Slider>(VolumeSliderName);
            _volumeSlider.lowValue = SettingsService.MinVolume;
            _volumeSlider.highValue = SettingsService.MaxVolume;

            _fullscreenToggle = Require<Toggle>(FullscreenToggleName);

            _backButton = Require<Button>(BackButtonName);
            UiText.Bind(_backButton, BackKey);
        }

        protected override void OnShown()
        {
            if (_settings == null)
            {
                throw new InvalidOperationException("SettingsScreen показан до Initialize: Bootstrap должен передать SettingsService.");
            }

            _languageRuButton.clicked += OnLanguageRuClicked;
            _languageEnButton.clicked += OnLanguageEnClicked;
            _volumeSlider.RegisterValueChangedCallback(OnVolumeChanged);
            _fullscreenToggle.RegisterValueChangedCallback(OnFullscreenChanged);
            _backButton.clicked += OnBackClicked;
            _settings.SettingsChanged += Refresh;

            Refresh();
        }

        protected override void OnHidden()
        {
            _languageRuButton.clicked -= OnLanguageRuClicked;
            _languageEnButton.clicked -= OnLanguageEnClicked;
            _volumeSlider.UnregisterValueChangedCallback(OnVolumeChanged);
            _fullscreenToggle.UnregisterValueChangedCallback(OnFullscreenChanged);
            _backButton.clicked -= OnBackClicked;

            if (_settings != null)
            {
                _settings.SettingsChanged -= Refresh;
            }
        }

        // Показывает текущие настройки. SetValueWithoutNotify, чтобы не вызвать изменение повторно.
        private void Refresh()
        {
            _languageRuButton.EnableInClassList(SelectedOptionClass, _settings.Language == SettingsService.LanguageRu);
            _languageEnButton.EnableInClassList(SelectedOptionClass, _settings.Language == SettingsService.LanguageEn);
            _volumeSlider.SetValueWithoutNotify(_settings.MasterVolume);
            _fullscreenToggle.SetValueWithoutNotify(_settings.Fullscreen);
        }

        private void OnLanguageRuClicked()
        {
            _settings.SetLanguage(SettingsService.LanguageRu);
        }

        private void OnLanguageEnClicked()
        {
            _settings.SetLanguage(SettingsService.LanguageEn);
        }

        private void OnVolumeChanged(ChangeEvent<float> changeEvent)
        {
            _settings.SetMasterVolume(changeEvent.newValue);
        }

        private void OnFullscreenChanged(ChangeEvent<bool> changeEvent)
        {
            _settings.SetFullscreen(changeEvent.newValue);
        }

        private void OnBackClicked()
        {
            BackClicked?.Invoke();
        }
    }
}
