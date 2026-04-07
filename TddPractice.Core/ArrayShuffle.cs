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

        public int[] Shuffle(int[] array)
        {
            int[] result = (int[])array.Clone();

            for (int i = 0; i < result.Length; i++)
            {
                int r = RandomInt(i, result.Length);

                int temp = result[i];
                result[i] = result[r];
                result[r] = temp;
            }

            return result;
        }

    }
}