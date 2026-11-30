using UnityEngine;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Сборщик сцены Game: единственное место, где создаются и связываются части игры.
    /// Правит только владелец F0b (см. Docs/data-model.md, раздел 13).
    /// </summary>
    public sealed class Bootstrap : MonoBehaviour
    {
        [SerializeField] private ScreenRouter _router;
        [SerializeField] private SettingsApplier _settingsApplier;

        // Start, а не Awake: к этому моменту у всех экранов и роутера уже выполнился Awake.
        private void Start()
        {
            SettingsService settings = SettingsFactory.Create();
            _settingsApplier.Initialize(settings);

            // Временно: первый экран-заглушка. Роутер запомнит выбор и покажет экран,
            // когда PanelRenderer загрузит разметку. Позже здесь появятся создание остальных
            // сервисов Core, GameFlow и показ настоящего первого экрана.
            _router.Show<StubAScreen>();
        }
    }
}