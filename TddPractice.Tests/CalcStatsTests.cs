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

        [TestCase(new int[] { 6, 9, 15, -2, 92, 11 })]
        public void CalcStats_InputNums_ReturnCorrectData(int[] input)
        {
            StatisticsResult? result = _calcStats.CalculateSummaryStatistics(input);

            Assert.That(result!.Min, Is.EqualTo(-2));
            Assert.That(result!.Max, Is.EqualTo(92));
            Assert.That(result!.Length, Is.EqualTo(6));
            Assert.That(result!.Avg, Is.EqualTo(21.833333).Within(0.000001));
        }
    }
}