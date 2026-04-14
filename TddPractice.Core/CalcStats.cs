using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class StatisticsResult
    {
        public int Min { get; set; }
        public int Max { get; set; }
        public int Length { get; set; }
        public double Avg { get; set; }
    }

    public class CalcStats
    {
        public StatisticsResult? CalculateSummaryStatistics(int[]? nums)
        {
            if (nums == null || nums.Length == 0) return null;

            return new StatisticsResult
            {
                Min = nums.Min(),
                Max = nums.Max(),
                Length = nums.Length,
                Avg = nums.Average()
            };
        }
    }
}