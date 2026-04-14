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
    }
}