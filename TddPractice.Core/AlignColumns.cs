using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice
{
    public class AlignColumns
    {
        public string Align(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";

            List<string[]> grid =
                s.Split("\n")
                .Select(line => line.TrimEnd('$').Split('$'))
                .ToList();

            // 計算出每個欄位最大寬度
            List<int> maxWidths = GetMaxWidths(grid);

            // 格式化輸出
            List<string> result = FormatRow(grid, maxWidths);


            return string.Join("\n", result);
        }

        private List<string> FormatRow(List<string[]> grid, List<int> maxWidths)
        {
            List<string> result = new List<string>();
            foreach (string[] row in grid)
            {
                string stringAddWidth = "";
                for (int col = 0; col < row.Length; col++)
                {
                    if (col < row.Length - 1)
                    {
                        stringAddWidth += row[col].PadRight(maxWidths[col] + 1);
                    }
                    else
                    {
                        stringAddWidth += row[col];
                    }
                }
                result.Add(stringAddWidth);
            }
            return result;
        }
        private List<int> GetMaxWidths(List<string[]> grid)
        {
            List<int> maxWidths = new List<int>();

            foreach (string[] row in grid)
            {

                for (int col = 0; col < row.Length; col++)
                {
                    if (col >= maxWidths.Count)
                    {
                        maxWidths.Add(row[col].Length);
                    }
                    else
                    {
                        maxWidths[col] = Math.Max(row[col].Length, maxWidths[col]);
                    }
                }
            }
            return maxWidths;
        }
    }
}