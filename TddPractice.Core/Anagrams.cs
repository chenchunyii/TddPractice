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

            result.Add(word);

            return result;
        }
    }
}