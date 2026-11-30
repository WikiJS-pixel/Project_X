using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Базовый класс контроллера экрана. Наследник:
    /// 1) задаёт в Inspector свой UXML (поле Layout);
    /// 2) в OnBind() находит элементы разметки по константам имён (OnBind вызывается при каждой
    ///    загрузке разметки, поэтому ссылки на элементы всегда свежие);
    /// 3) подписывается на события Core в OnShown() и отписывается в OnHidden().
    /// Не объявляйте в наследнике OnEnable/OnDisable: они заняты базовым классом.
    /// Компонент включён только пока экран виден, поэтому OnShown/OnHidden вызываются
    /// ровно при показе и скрытии экрана и только после Bind.
    /// </summary>
    public abstract class ScreenBase : MonoBehaviour, IScreen
    {
        // Классы из Styles/Common.uss
        private const string HostClass = "screen-host";
        private const string HiddenClass = "screen-host--hidden";

        [SerializeField] private VisualTreeAsset _layout;

        private VisualElement _root;

        public VisualTreeAsset Layout => _layout;

        /// <summary>Корневой элемент разметки этого экрана (доступен после Bind).</summary>
        protected VisualElement Root => _root;

        /// <summary>
        /// Если в наследнике нужен свой Awake, он должен вызывать base.Awake().
        /// </summary>
        protected virtual void Awake()
        {
            // Экран выключен, пока его не покажет ScreenRouter.
            // Unity вызывает OnDisable и при этом выключении, поэтому там есть проверка на Bind.
            enabled = false;
        }

        public void Bind(VisualElement root)
        {
            _root = root;
            _root.AddToClassList(HostClass);
            _root.AddToClassList(HiddenClass);
            OnBind();
        }

        public void Show()
        {
            _root.RemoveFromClassList(HiddenClass);
            enabled = true;
        }

        public void Hide()
        {
            // Сначала выключаем компонент: OnHidden отпишет контроллер от событий.
            enabled = false;
            _root.AddToClassList(HiddenClass);
        }

        private void OnEnable()
        {
            if (_root != null)
            {
                OnShown();
            }
        }

        private void OnDisable()
        {
            if (_root != null)
            {
                OnHidden();
            }
        }

        /// <summary>
        /// Находит элемент разметки по имени. Если его нет, сразу говорит об этом понятной ошибкой.
        /// </summary>
        protected T Require<T>(string elementName) where T : VisualElement
        {
            T element = _root.Q<T>(elementName);

            if (element == null)
            {
                throw new InvalidOperationException($"В разметке {GetType().Name} нет элемента {typeof(T).Name} с именем {elementName}.");
            }

            return element;
        }

        /// <summary>Найти элементы разметки по константам имён.</summary>
        protected abstract void OnBind();

        /// <summary>Экран показан: подписаться на события.</summary>
        protected virtual void OnShown()
        {
        }

        /// <summary>Экран скрыт: отписаться от событий.</summary>
        protected virtual void OnHidden()
        {
        }
    }
}