using System;
using System.Globalization;

namespace MonstrInvest.Game
{
    /// <summary>Числа на экранах: разряды через неразрывный пробел, настоящий минус. Одинаково для всех языков.</summary>
    public static class UiNumbers
    {
        private const string GroupedFormat = "#,0";
        private const string InvariantSeparator = ",";
        private const string Separator = "\u00A0";
        private const string Plus = "+";
        private const string Minus = "\u2212";

        /// <summary>1 400, −400.</summary>
        public static string Format(int value)
        {
            // long: у int.MinValue нет положительной пары.
            string digits = Math.Abs((long)value)
                .ToString(GroupedFormat, CultureInfo.InvariantCulture)
                .Replace(InvariantSeparator, Separator);

            return value < 0 ? Minus + digits : digits;
        }

        /// <summary>То же, но с плюсом у положительных: для изменений кассы.</summary>
        public static string FormatDelta(int value)
        {
            return value > 0 ? Plus + Format(value) : Format(value);
        }
    }
}
