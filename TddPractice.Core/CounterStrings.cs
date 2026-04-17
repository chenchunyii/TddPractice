using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class CounterStrings
    {
        public string? GenerateCounterString(int length)
        {
            if (length <= 0) return null;
            return "";
        }
    }
}