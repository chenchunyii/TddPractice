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

        [Test]
        public void Test1()
        {
            int result = _countCoins.CountWays();
            Assert.That(result, Is.EqualTo(0));
        }
    }
}