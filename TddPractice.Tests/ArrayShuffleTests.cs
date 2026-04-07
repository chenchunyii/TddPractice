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

        [Test]
        public void Test1()
        {
            int min = 0;
            int max = 10;

            int result = _arrayShuffle.RandomInt(min, max);

            Assert.That(result, Is.GreaterThanOrEqualTo(min));
            Assert.That(result, Is.LessThan(max));
        }
    }
}