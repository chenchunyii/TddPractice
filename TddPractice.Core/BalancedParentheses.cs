using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class BalancedParentheses
    {
        public bool CheckStringBalance(string s)
        {
            if (s.Length == 0 || s.Length % 2 != 0) return false;

            Dictionary<char, char> map = new Dictionary<char, char>()
            {
              {')', '('},
              {']', '['},
              {'}', '{'}
            };

            Stack<char> stack = new Stack<char>();
            foreach (char c in s)
            {
                if (!map.ContainsKey(c))
                {
                    stack.Push(c);
                }
                else
                {
                    char pop = stack.Pop();
                    if (map[c] != pop) return false;
                }

            }

            return true;
        }
    }
}