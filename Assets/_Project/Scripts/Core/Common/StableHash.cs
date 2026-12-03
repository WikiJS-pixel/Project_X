namespace MonstrInvest.Core
{
    /// <summary>
    /// Стабильный хэш (FNV-1a), чтобы получать seed из нескольких значений.
    /// string.GetHashCode не подходит: его результат не гарантирован между запусками и платформами,
    /// а у нас одинаковый seed обязан давать одинаковую игру.
    /// </summary>
    public static class StableHash
    {
        private const uint OffsetBasis = 2166136261u;
        private const uint Prime = 16777619u;
        private const byte SeparatorByte = 0xFF;
        private const int ByteBits = 8;
        private const int IntByteCount = 4;

        public static int Combine(int seed, string first, string second)
        {
            unchecked
            {
                uint hash = OffsetBasis;
                hash = AddInt(hash, seed);
                hash = AddString(hash, first);
                hash = AddString(hash, second);
                return (int)hash;
            }
        }

        private static uint AddInt(uint hash, int value)
        {
            unchecked
            {
                uint bits = (uint)value;

                for (int i = 0; i < IntByteCount; i++)
                {
                    hash = AddByte(hash, (byte)(bits >> (i * ByteBits)));
                }

                return hash;
            }
        }

        private static uint AddString(uint hash, string value)
        {
            unchecked
            {
                if (value != null)
                {
                    foreach (char symbol in value)
                    {
                        hash = AddByte(hash, (byte)symbol);
                        hash = AddByte(hash, (byte)(symbol >> ByteBits));
                    }
                }

                // Разделитель: пары ("ab", "c") и ("a", "bc") дают разный результат.
                return AddByte(hash, SeparatorByte);
            }
        }

        private static uint AddByte(uint hash, byte value)
        {
            unchecked
            {
                return (hash ^ value) * Prime;
            }
        }
    }
}
