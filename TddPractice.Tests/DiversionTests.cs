using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class DiversionTests
    {
        private Diversion _diversion;
        [SetUp]
        public void Setup()
        {
            _diversion = new Diversion();
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void CountNoAdjacentOnes_ZeroOrNegativeInput_ReturnZero(int input)
        {
            int? result = _diversion.CountNoAdjacentOnes(input);

            Assert.That(result, Is.Null);
        }

        [TestCase(1, 2)]
        [TestCase(2, 3)]
        [TestCase(3, 5)]
        [TestCase(4, 8)]
        [TestCase(5, 13)]
        [TestCase(10, 144)]
        public void CountNoAdjacentOnes_GeneralInput_ReturnCorrectCount(int input, int expected)
        {
            int? result = _diversion.CountNoAdjacentOnes(input);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}