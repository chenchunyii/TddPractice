using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class CountCoinsTests
    {
        private CountCoins _countCoins;
        [SetUp]
        public void Setup()
        {
            _countCoins = new CountCoins();
        }

        [TestCase(-1)]
        [TestCase(-22)]
        [TestCase(-333)]
        public void CountWays_NegativeAmount_ReturnNull(int input)
        {
            int? result = _countCoins.CountWays(input);

            Assert.That(result, Is.Null);
        }

        public void CountWays_ZeroCent_ReturnZero()
        {
            int? result = _countCoins.CountWays(0);

            Assert.That(result, Is.EqualTo(0));
        }

        [TestCase(100, 242)]
        [TestCase(15, 6)]
        [TestCase(10, 4)]
        [TestCase(5, 2)]
        [TestCase(1, 1)]
        public void CountCoins_GeneralCent_RetrunCorrectWays(int input, int expected)
        {
            int? result = _countCoins.CountWays(input);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}