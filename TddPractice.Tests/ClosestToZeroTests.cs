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

        [Test]
        public void Test1()
        {
            int result = _closestToZero.FindTheClosestToZero();
            Assert.Pass();
        }
    }
}