using System.Runtime.CompilerServices;

// Разрешаем сборке тестов видеть internal-члены Core.
// Так внутренние детали можно проверять тестами, не делая их public для всей игры.
[assembly: InternalsVisibleTo("MonstrInvest.Tests.EditMode")]
