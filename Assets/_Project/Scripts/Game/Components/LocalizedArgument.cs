namespace MonstrInvest.Game
{
    /// <summary>
    /// Значение подстановки, которое само берётся из таблицы строк (например, имя кандидата из Content).
    /// UiText превращает его во вложенную локализуемую строку: при смене языка подстановка обновляется сама.
    /// Простые значения (число, готовая строка) передаются в подстановки как есть.
    /// </summary>
    public readonly struct LocalizedArgument
    {
        public LocalizedArgument(string tableName, string key)
        {
            TableName = tableName;
            Key = key;
        }

        public string TableName { get; }

        public string Key { get; }
    }
}
