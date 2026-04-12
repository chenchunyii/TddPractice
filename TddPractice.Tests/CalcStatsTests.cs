using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using TddPractice.Core;

namespace TddPractice.Tests
{
    public class CalcStatsTests
    {
        private CalcStats _calcStats;

        [SetUp]
        public void Setup()
        {
            _calcStats = new CalcStats();
        }

        [Test]
        public void Test1()
        {
            CalcStats result = _calcStats.CalculateSummaryStatistics();
            Assert.Pass();
        }
    }
}