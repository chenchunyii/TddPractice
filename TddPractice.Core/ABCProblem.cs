using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class ABCProblem
    {
        public readonly static string[] pairs =
        {
            "BO", "XK", "DQ", "CP", "NA", "GT", "RE", "TG", "QD", "FS",
            "JW", "HU", "VI", "AN", "OB", "ER", "FS", "LY", "PC", "ZM"
        };

        private List<string> _blocks;

        public ABCProblem()
        {
            _blocks = new List<string>(pairs);
        }



        public static bool CanMakeWord(char letter)
        {
            return true;
        }

        public bool CanMakeWord(string word)
        {
            string upperWord = word.ToUpper();

            List<string> availableBlocks = new List<string>(_blocks);

            int count = 0;

            foreach (char letter in upperWord)
            {
                for (int i = 0; i < availableBlocks.Count; i++)
                {

                    if (availableBlocks[i].Contains(letter))
                    {
                        count++;

                        if (count == word.Length) return true;

                        availableBlocks.RemoveAt(i);

                        break;
                    }
                }
            }

            return false;
        }
    }
}