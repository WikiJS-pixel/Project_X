using UnityEngine;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Сборщик сцены Game: единственное место, где создаются и связываются части игры.
    /// Правит только владелец F0b (см. Docs/data-model.md, раздел 13).
    /// </summary>
    public sealed class Bootstrap : MonoBehaviour
    {
        [SerializeField] private ScreenRouter _router;

        // Start, а не Awake: к этому моменту у всех экранов и роутера уже выполнился Awake.
        private void Start()
        {
            // Временно: первый экран-заглушка. Роутер запомнит выбор и покажет экран,
            // когда PanelRenderer загрузит разметку. Позже здесь появятся создание сервисов Core,
            // GameFlow и показ настоящего первого экрана.
            _router.Show<StubAScreen>();
        }
    }
}