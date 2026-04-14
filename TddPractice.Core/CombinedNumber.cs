using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class CombinedNumber
    {
        public string? FindLargestNumber(int[]? nums)
        {
            if (nums == null || nums.Length == 0) return null;

            int length = nums.Length;
            if (length == 1) return nums[0].ToString();

            string[] stringNums = new string[length];

            for (int i = 0; i < length; i++)
            {
                stringNums[i] = nums[i].ToString();
            }

            stringNums.Sort((a, b) =>
            {
                string ab = a + b;
                string ba = b + a;
                return ba.CompareTo(ab);
            });

            if (stringNums[0] == "0") return "0";

            return string.Join("", stringNums);
        }
    }
}