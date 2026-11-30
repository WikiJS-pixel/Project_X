using UnityEngine;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Создаёт SettingsService для сцены. Вызывается из Bootstrap каждой сцены:
    /// настройки сохраняются при каждом изменении, поэтому новая сцена читает актуальный файл.
    /// </summary>
    public static class SettingsFactory
    {
        public static SettingsService Create()
        {
            return new SettingsService(new JsonFileSettingsStorage(), GetSystemLanguageCode());
        }

        private static string GetSystemLanguageCode()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Russian:
                    return SettingsService.LanguageRu;
                case SystemLanguage.English:
                    return SettingsService.LanguageEn;
                default:
                    // Язык системы не поддерживается: SettingsService возьмёт запасной.
                    return string.Empty;
            }
        }
    }
}
