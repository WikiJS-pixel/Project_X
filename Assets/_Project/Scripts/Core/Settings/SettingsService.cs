using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Пользовательские настройки: язык, громкость, режим экрана.
    /// Каждое изменение сразу сохраняется и сообщается через SettingsChanged.
    /// Применять настройки к игре (язык, звук, окно) должен слой Game.
    /// </summary>
    public sealed class SettingsService
    {
        public const int CurrentVersion = 1;

        public const string LanguageRu = "ru";
        public const string LanguageEn = "en";

        /// <summary>Язык, если язык системы не поддерживается.</summary>
        public const string FallbackLanguage = LanguageEn;

        public const float MinVolume = 0f;
        public const float MaxVolume = 1f;
        public const float DefaultVolume = 0.8f;
        public const bool DefaultFullscreen = true;

        private readonly ISettingsStorage _storage;
        private readonly GameSettings _settings;

        /// <summary>Любая настройка изменилась (и уже сохранена). Новые значения читайте из свойств.</summary>
        public event Action SettingsChanged;

        /// <param name="storage">Откуда читать и куда писать настройки.</param>
        /// <param name="systemLanguage">Код языка системы. Нужен для первого запуска.</param>
        public SettingsService(ISettingsStorage storage, string systemLanguage)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));

            string defaultLanguage = IsSupportedLanguage(systemLanguage) ? systemLanguage : FallbackLanguage;

            _settings = _storage.TryLoad(out GameSettings loaded) && loaded != null
                ? Sanitize(loaded, defaultLanguage)
                : CreateDefaults(defaultLanguage);
        }

        public string Language => _settings.Language;

        public float MasterVolume => _settings.MasterVolume;

        public bool Fullscreen => _settings.Fullscreen;

        public static bool IsSupportedLanguage(string language)
        {
            return language == LanguageRu || language == LanguageEn;
        }

        public void SetLanguage(string language)
        {
            if (!IsSupportedLanguage(language))
            {
                throw new ArgumentException($"Язык не поддерживается: {language}", nameof(language));
            }

            if (_settings.Language == language)
            {
                return;
            }

            _settings.Language = language;
            SaveAndNotify();
        }

        /// <summary>Значение вне диапазона [MinVolume, MaxVolume] обрезается до границы.</summary>
        public void SetMasterVolume(float volume)
        {
            float sanitized = SanitizeVolume(volume);

            if (_settings.MasterVolume == sanitized)
            {
                return;
            }

            _settings.MasterVolume = sanitized;
            SaveAndNotify();
        }

        public void SetFullscreen(bool fullscreen)
        {
            if (_settings.Fullscreen == fullscreen)
            {
                return;
            }

            _settings.Fullscreen = fullscreen;
            SaveAndNotify();
        }

        private void SaveAndNotify()
        {
            _storage.Save(_settings);
            SettingsChanged?.Invoke();
        }

        private static GameSettings CreateDefaults(string language)
        {
            return new GameSettings
            {
                Version = CurrentVersion,
                Language = language,
                MasterVolume = DefaultVolume,
                Fullscreen = DefaultFullscreen,
            };
        }

        // Файл могли поправить руками или записать другой версией игры: приводим значения в порядок.
        private static GameSettings Sanitize(GameSettings loaded, string defaultLanguage)
        {
            return new GameSettings
            {
                Version = CurrentVersion,
                Language = IsSupportedLanguage(loaded.Language) ? loaded.Language : defaultLanguage,
                MasterVolume = SanitizeVolume(loaded.MasterVolume),
                Fullscreen = loaded.Fullscreen,
            };
        }

        private static float SanitizeVolume(float volume)
        {
            return float.IsNaN(volume) ? DefaultVolume : Math.Clamp(volume, MinVolume, MaxVolume);
        }
    }
}
