using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Применяет настройки к игре: язык (Localization) и режим экрана.
    /// Громкость применит аудиосервис в F9.
    /// Правил в нём нет: что и когда менять, решает SettingsService.
    /// </summary>
    public sealed class SettingsApplier : MonoBehaviour
    {
        private SettingsService _settings;
        private Coroutine _languageRoutine;
        private string _requestedLanguage;

        /// <summary>Вызывает Bootstrap. Сразу применяет текущие настройки и следит за изменениями.</summary>
        public void Initialize(SettingsService settings)
        {
            _settings = settings;
            _settings.SettingsChanged += OnSettingsChanged;
            ApplyAll();
        }

        private void OnDestroy()
        {
            if (_settings != null)
            {
                _settings.SettingsChanged -= OnSettingsChanged;
            }
        }

        private void OnSettingsChanged()
        {
            ApplyAll();
        }

        private void ApplyAll()
        {
            ApplyLanguage();
            ApplyScreenMode();
        }

        private void ApplyLanguage()
        {
            // Слайдер громкости тоже вызывает SettingsChanged: язык перезапускаем, только если он сменился.
            if (_requestedLanguage == _settings.Language)
            {
                return;
            }

            _requestedLanguage = _settings.Language;

            if (_languageRoutine != null)
            {
                StopCoroutine(_languageRoutine);
            }

            _languageRoutine = StartCoroutine(ApplyLanguageRoutine(_requestedLanguage));
        }

        private static IEnumerator ApplyLanguageRoutine(string languageCode)
        {
            // Localization загружается асинхронно: до конца инициализации локали недоступны.
            yield return LocalizationSettings.InitializationOperation;

            Locale locale = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier(languageCode));

            if (locale == null)
            {
                throw new InvalidOperationException($"Локаль {languageCode} не найдена в Localization Settings.");
            }

            LocalizationSettings.SelectedLocale = locale;
        }

        private void ApplyScreenMode()
        {
            FullScreenMode target = _settings.Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;

            if (Screen.fullScreenMode != target)
            {
                Screen.fullScreenMode = target;
            }
        }
    }
}
