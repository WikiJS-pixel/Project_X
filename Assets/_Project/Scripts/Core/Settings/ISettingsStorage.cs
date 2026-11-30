namespace MonstrInvest.Core
{
    /// <summary>
    /// Где лежат настройки. В игре это файл (реализация в Game), в тестах — заглушка.
    /// </summary>
    public interface ISettingsStorage
    {
        /// <summary>Читает сохранённые настройки. false, если их нет или файл повреждён.</summary>
        bool TryLoad(out GameSettings settings);

        void Save(GameSettings settings);
    }
}
