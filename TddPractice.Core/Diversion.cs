using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class Diversion
    {
        public int? CountNoAdjacentOnes(int n)
        {
            if (n <= 0) return null;
            if (n == 1) return 2;
            if (n == 2) return 3;

            int f1 = 2;
            int f2 = 3;


            for (int i = 3; i <= n; i++)
            {
                int count = f1 + f2;
                f1 = f2;
                f2 = count;
            }

            return f2;
        }
    }
}