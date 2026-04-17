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
        public void GenerateCounterString_ZeroInput_ReturnEmpty(int input)
        {
            string? result = _counterStrings.GenerateCounterString(input);

            Assert.That(result, Is.Empty);
        }

        [TestCase(5, "*3*5*")]
        [TestCase(10, "*3*5*7*10*")]
        [TestCase(35, "2*4*6*8*11*14*17*20*23*26*29*32*35*")]
        public void GenerateCounterString_GeneralInput_RetrunCorrectString(int input, string expected)
        {
            string? result = _counterStrings.GenerateCounterString(input);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(50)]
        [TestCase(100)]
        [TestCase(123)]
        [TestCase(999)]
        public void GenerateCounterString_AnyLength_RetrunSameInputLengthString(int input)
        {
            string? result = _counterStrings.GenerateCounterString(input);

            Assert.That(result!.Length, Is.EqualTo(input));
        }

        [TestCase(9)]
        [TestCase(99)]
        public void GenerateCounterString_AnyLength_EachNumberPointsToNextAsterisk(int input)
        {
            string? result = _counterStrings.GenerateCounterString(input);

            int i = 0;
            while (i < result!.Length)
            {
                if (result[i] == '*')
                {
                    i++;
                    continue;
                }

                int start = i;
                while (i < result.Length && result[i] != '*') i++;

                int parseInt = int.Parse(result[start..i]);
                int actualPosition = i + 1;

                Assert.That(parseInt, Is.EqualTo(actualPosition));
            }
        }
    }
}