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

        [Test]
        public void Test1()
        {
            string result = _combinedNumber.FindLargestNumber();

            Assert.That(result, Is.EqualTo(""));
        }
    }
}