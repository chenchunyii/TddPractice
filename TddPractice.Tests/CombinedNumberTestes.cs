using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class CombinedNumberTestes
    {
        private CombinedNumber _combinedNumber;
        [SetUp]
        public void Setup()
        {
            _combinedNumber = new CombinedNumber();
        }

        [TestCase(null)]
        [TestCase(new int[] { })]
        public void FindLargestNumber_EmptyOrNullInput_RetrunNull(int[]? input)
        {
            string? result = _combinedNumber.FindLargestNumber(input);

            Assert.That(result, Is.Null);
        }
    }
}