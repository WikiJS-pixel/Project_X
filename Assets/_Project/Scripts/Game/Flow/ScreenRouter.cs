using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Показывает и скрывает экраны на единственном PanelRenderer сцены.
    /// Одновременно виден один экран. Экран выбирается по типу контроллера:
    /// router.Show&lt;InterviewScreen&gt;(). Центрального списка экранов нет,
    /// достаточно добавить контроллер в поле Screens на сцене.
    /// Разметка появляется не сразу, а в колбэке PanelRenderer (и может перезагрузиться),
    /// поэтому Show только запоминает выбор, а показывает экран, когда разметка готова.
    /// </summary>
    public sealed class ScreenRouter : MonoBehaviour
    {
        // Контейнер экранов в GameRoot.uxml
        private const string ScreenHostName = "ScreenHost";

        [SerializeField] private PanelRenderer _panelRenderer;
        [SerializeField] private List<ScreenBase> _screens = new List<ScreenBase>();

        private readonly Dictionary<Type, ScreenBase> _screensByType = new Dictionary<Type, ScreenBase>();

        private ScreenBase _wanted;   // какой экран должен быть виден
        private ScreenBase _visible;  // какой экран показан в текущей разметке
        private VisualElement _host;  // null, пока разметка не загружена

        private void Awake()
        {
            foreach (ScreenBase screen in _screens)
            {
                if (screen.Layout == null)
                {
                    throw new InvalidOperationException($"У экрана {screen.GetType().Name} не задан Layout (UXML).");
                }

                if (!_screensByType.TryAdd(screen.GetType(), screen))
                {
                    throw new InvalidOperationException($"Экран {screen.GetType().Name} добавлен в ScreenRouter дважды.");
                }
            }
        }

        private void OnEnable()
        {
            _panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDisable()
        {
            _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        public void Show<T>() where T : ScreenBase
        {
            if (!_screensByType.TryGetValue(typeof(T), out ScreenBase next))
            {
                throw new InvalidOperationException($"Экран {typeof(T).Name} не добавлен в ScreenRouter.");
            }

            _wanted = next;
            Apply();
        }

        // Вызывается при первой загрузке разметки и при каждой перезагрузке.
        private void OnUIReload(PanelRenderer renderer, VisualElement rootElement, int version)
        {
            // Старая разметка недействительна: скрываем экран, чтобы он отписался от старых кнопок.
            if (_visible != null)
            {
                _visible.Hide();
                _visible = null;
            }

            _host = rootElement.Q<VisualElement>(ScreenHostName) ?? rootElement;
            _host.Clear();

            foreach (ScreenBase screen in _screens)
            {
                VisualElement layout = screen.Layout.Instantiate();
                _host.Add(layout);
                screen.Bind(layout);
            }

            Apply();
        }

        private void Apply()
        {
            if (_host == null || _visible == _wanted)
            {
                return;
            }

            // Не _visible?.Hide(): для объектов Unity оператор ?. не учитывает «уничтоженный» объект.
            if (_visible != null)
            {
                _visible.Hide();
            }

            _visible = _wanted;

            if (_visible != null)
            {
                _visible.Show();
            }
        }
    }
}