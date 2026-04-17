using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class CounterStringsTests
    {
        private CounterStrings _counterStrings;

        [SetUp]
        public void Setup()
        {
            _counterStrings = new CounterStrings();
        }

        [TestCase(-1)]
        [TestCase(-22)]
        public void GenerateCounterString_NegativeInput_RetrunNull(int input)
        {
            string? result = _counterStrings.GenerateCounterString(input);

            Assert.That(result, Is.Null);
        }

        [TestCase(0)]
        public void GenerateCounterString_ZeroInput_ReturnNull(int input)
        {
            string? result = _counterStrings.GenerateCounterString(input);

            Assert.That(result, Is.Null);
        }
    }
}