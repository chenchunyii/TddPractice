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
            if (length < 0) return null;
            if (length == 0) return string.Empty;

            char[] chars = new char[length];
            int position = length;

            while (position > 0)
            {
                chars[position - 1] = '*';
                position--;

                string label = (position + 1).ToString();

                for (int i = label.Length - 1; i >= 0 && position > 0; i--)
                {
                    chars[position - 1] = label[i];
                    position--;
                }
            }

            return new string(chars);
        }
    }
}