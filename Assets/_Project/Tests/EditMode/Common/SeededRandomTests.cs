using System;
using System.Collections.Generic;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    [TestFixture]
    public class SeededRandomTests
    {
        private const int SampleSize = 10000; // сколько раз «кидаем кубик»

        [Test]
        public void NextUInt_SameSeed_GivesSameSequence()
        {
            var a = new SeededRandom(42);
            var b = new SeededRandom(42);

            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(a.NextUInt(), b.NextUInt(), $"Расхождение на шаге {i}");
            }
        }

        [Test]
        public void NextUInt_DifferentSeeds_GiveDifferentSequences()
        {
            var a = new SeededRandom(1);
            var b = new SeededRandom(2);

            Assert.AreNotEqual(a.NextUInt(), b.NextUInt());
        }

        [Test]
        public void NextUInt_SeedZero_DoesNotGetStuck()
        {
            var rng = new SeededRandom(0);

            Assert.AreNotEqual(0u, rng.NextUInt());
        }

        [Test]
        public void Range_ManyCalls_StaysWithinBoundsAndHitsEveryValue()
        {
            var rng = new SeededRandom(7);
            var seen = new HashSet<int>();

            for (int i = 0; i < SampleSize; i++)
            {
                int value = rng.Range(3, 7); // ждём только 3, 4, 5, 6
                Assert.That(value, Is.InRange(3, 6));
                seen.Add(value);
            }

            Assert.AreEqual(4, seen.Count, "Должны выпасть все значения от 3 до 6");
        }

        [Test]
        public void Range_WhenMaxNotGreaterThanMin_Throws()
        {
            var rng = new SeededRandom(1);

            Assert.Throws<ArgumentOutOfRangeException>(() => rng.Range(5, 5));
        }

        [Test]
        public void NextFloat_ManyCalls_IsBetweenZeroAndOne()
        {
            var rng = new SeededRandom(123);

            for (int i = 0; i < SampleSize; i++)
            {
                float value = rng.NextFloat();
                Assert.That(value, Is.GreaterThanOrEqualTo(0f).And.LessThan(1f));
            }
        }

        [Test]
        public void Pick_FromEmptyList_Throws()
        {
            var rng = new SeededRandom(1);

            Assert.Throws<ArgumentException>(() => rng.Pick(new List<string>()));
        }
    }
}