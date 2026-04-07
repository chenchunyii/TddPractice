using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class ArrayShuffle
    {
        public int RandomInt(int min, int max)
        {
            Random rnd = new Random();
            return rnd.Next(min, max);
        }

    }
}