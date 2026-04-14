using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class ClosestToZeroTests
    {
        private ClosestToZero _closestToZero;

        [SetUp]
        public void Setup()
        {
            _closestToZero = new ClosestToZero();
        }

        [TestCase(null)]
        [TestCase(new int[] { })]
        public void FindTheClosestToZero_NullOrEmptyInput_ReturnNull(int[]? input)
        {
            int? result = _closestToZero.FindTheClosestToZero(input);

            Assert.That(result, Is.Null);
        }
    }
}