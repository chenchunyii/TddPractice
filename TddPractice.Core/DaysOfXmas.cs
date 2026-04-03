using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class DaysOfXmas
    {
        private static readonly string[] Ordinals = {
            "first", "second", "third", "fourth", "fifth", "sixth",
            "seventh", "eighth", "ninth", "tenth", "eleventh", "twelfth"
        };

        private static readonly string[] Gifts = {
            "A partridge in a pear tree.",
            "Two turtle doves",
            "Three french hens",
            "Four calling birds",
            "Five golden rings",
            "Six geese a-laying",
            "Seven swans a-swimming",
            "Eight maids a-milking",
            "Nine ladies dancing",
            "Ten lords a-leaping",
            "Eleven pipers piping",
            "Twelve drummers drumming"
        };

        public static string GetVerse(int day)
        {
            // 這裡是你需要發揮的地方：
            // 1. 組合首兩句
            string ordinal = Ordinals[day - 1];

            string lyrics =
                $"On the {ordinal} day of Christmas\n" +
                "My true love gave to me:\n"
                ;
            // 2. 倒序迴圈處理禮物
            for (int i = day; i > 0; i--)
            {
                string gift = Gifts[i - 1];

                if (i == 1)
                {
                    lyrics += gift;
                }
                else if (i == 2)
                {
                    lyrics += gift + " and" + "\n";
                }
                else
                {
                    lyrics += gift + "\n";
                }
            }

            // 3. 處理 "and" 

            return lyrics;
        }

        public static string OutputLyrics()
        {
            // 修正：回傳累積的字串，並注意段落間的雙換行
            var verses = new List<string>();
            for (int i = 1; i <= 12; i++)
            {
                verses.Add(GetVerse(i));
            }
            return string.Join("\n\n", verses);
        }

        // public static string OutputLyrics()
        // {
        //     string filePath =
        //     "/home/chun/applications/cyber_dojo/TddPractice/TddPractice.Core/DaysOfXmas.txt";
        //     string result = File.ReadAllText(filePath);

        //     return result;
        // }
    }


}