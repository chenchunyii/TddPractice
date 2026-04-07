using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class Anagrams
    {
        public HashSet<string> MakeAnagrams(string word)
        {
            HashSet<string> result = new HashSet<string>();

            recursive("", word, result);

            return result;
        }

        private void recursive(string prefix, string remainder, HashSet<string> result)
        {
            if (remainder.Length == 0)
            {
                result.Add(prefix);
                return;
            }

            for (int i = 0; i < remainder.Length; i++)
            {
                string nextPrefix = prefix + remainder[i];

                string nextRemainder = remainder.Substring(0, i) + remainder.Substring(i + 1);

                recursive(nextPrefix, nextRemainder, result);
            }

        }
    }
}