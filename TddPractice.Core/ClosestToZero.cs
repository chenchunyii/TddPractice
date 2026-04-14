using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class ClosestToZero
    {
        public int? FindTheClosestToZero(int[]? nums)
        {
            if (nums == null || nums.Length == 0) return null;

            int length = nums!.Length;
            if (length == 1) return nums[0];

            return nums.MinBy(n => Math.Abs(n));
        }
    }
}