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

        [Test]
        public void Test1()
        {
            int result = _diversion.CountNoAdjacentOnes();
            Assert.Pass();
        }
    }
}