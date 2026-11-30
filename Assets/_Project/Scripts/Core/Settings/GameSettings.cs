using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Снимок пользовательских настроек. Хранится в settings.json отдельно от сохранений игры.
    /// Поля публичные: так требует сериализация. Меняйте настройки только через SettingsService.
    /// </summary>
    [Serializable]
    public sealed class GameSettings
    {
        /// <summary>Версия формата. Увеличиваем при каждом изменении набора полей.</summary>
        public int Version;

        /// <summary>Код языка: "ru" или "en".</summary>
        public string Language;

        /// <summary>Общая громкость от 0 до 1.</summary>
        public float MasterVolume;

        public bool Fullscreen;
    }
}
