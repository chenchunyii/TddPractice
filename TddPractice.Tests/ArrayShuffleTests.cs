using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class ArrayShuffleTests
    {
        private ArrayShuffle _arrayShuffle;

        [SetUp]
        public void Setup()
        {
            _arrayShuffle = new ArrayShuffle();
        }

        [TestCase(1, 2)]
        [TestCase(2, 200)]
        [TestCase(11, 111)]
        public void RandomInt_InputMinAndMax_ShouldBeWithRange(int min, int max)
        {
            int result = _arrayShuffle.RandomInt(min, max);

            Assert.That(result, Is.GreaterThanOrEqualTo(min));
            Assert.That(result, Is.LessThan(max));
        }

        [Test]
        public void Shuffle_InputOriginArray_ReturnDifferentFromOrigin()
        {
            int[] originArray = new int[] { 0, 1, 2, 3 };

            int[] reuslt = _arrayShuffle.Shuffle(originArray);

            Assert.That(reuslt, Is.Not.SameAs(originArray));
            Assert.That(reuslt.Length, Is.EqualTo(originArray.Length));
        }

        [Test]
        public void Shuffle_InputOriginArray_ReturnPermutationOfOriginArray()
        {
            int[] originArray = new int[] { 0, 1, 2, 3, 4, 5 };

            int[] reuslt = _arrayShuffle.Shuffle(originArray);

            Assert.That(reuslt, Is.EquivalentTo(originArray));
        }

        [Test]
        public void Shuffle_RunManyTimes_ReturnProduceDifferentOrders()
        {
            int[] originArray = new int[] { 0, 1, 2, 3, 4, 5 };
            HashSet<string> results = new HashSet<string>();

            for (int i = 0; i < 100; i++)
            {
                string result = string.Join(",", _arrayShuffle.Shuffle(originArray));
                results.Add(result);
            }

            Assert.That(results.Count, Is.GreaterThan(1));
        }

        [Test]
        public void Shuffle_InputEmptyArray_ReturnSameElement()
        {
            int[] emptyArray = new int[] { };

            int[] result = _arrayShuffle.Shuffle(emptyArray);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Shuffle_InputSingleElement_ReturnSameElement()
        {
            int[] singleArray = new int[] { 100 };

            int[] result = _arrayShuffle.Shuffle(singleArray);

            Assert.That(result, Is.EquivalentTo(singleArray));
        }
    }
}