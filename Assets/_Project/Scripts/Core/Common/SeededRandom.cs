using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    public sealed class SeededRandom
    {
        // Константы seed 
        private const uint GoldenRatio = 0x9E3779B9u;
        private const uint MixMultiplier1 = 0x85EBCA6Bu;
        private const uint MixMultiplier2 = 0xC2B2AE35u;
        private const uint FallbackState = 0x6D2B79F5u;
        private const float FloatScale = 1f / 16777216f;
        private uint _state;

        public SeededRandom(int seed)
        {
            _state = MixSeed(unchecked((uint)seed));
        }

        public uint NextUInt()
        {
            uint x = _state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _state = x;
            return x;
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive),
                    $"maxExclusive ({maxExclusive}) должен быть больше minInclusive ({minInclusive}).");
            }

            ulong width = (ulong)((long)maxExclusive - minInclusive);

            ulong scaled = ((ulong)NextUInt() * width) >> 32;
            return (int)(minInclusive + (long)scaled);
        }

        public float NextFloat()
        {
            return (NextUInt() >> 8) * FloatScale;
        }

        public bool Chance(float probability)
        {
            return NextFloat() < probability;
        }

        public T Pick<T>(IReadOnlyList<T> items)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            if (items.Count == 0)
            {
                throw new ArgumentException("Нельзя выбрать элемент из пустого списка.", nameof(items));
            }

            return items[Range(0, items.Count)];
        }

        private static uint MixSeed(uint seed)
        {
            unchecked
            {
                uint s = seed + GoldenRatio;
                s = (s ^ (s >> 16)) * MixMultiplier1;
                s = (s ^ (s >> 13)) * MixMultiplier2;
                s ^= s >> 16;
                return s == 0 ? FallbackState : s;
            }
        }
    }
}