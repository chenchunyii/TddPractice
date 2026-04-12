using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class BowlingGame
    {
        public int? CalculateTenPinBowlingScore(string game)
        {
            if (!isValidGame(game)) return null;

            List<int>? scores = ParseBalls(game);

            if (scores == null || scores.Count == 0) return null;

            return scores.Sum();
        }

        private bool isValidGame(string game)
        {
            return game.Contains('X') || game.Contains('/')
                                      || game.Contains('-')
                                      || game.Contains('|')
                                      ;
        }

        private List<int>? ParseBalls(string game)
        {
            List<int> balls = new List<int>();
            int prev = 0;

            string cleanGame = game.Replace("||", "|");
            string[] frames = cleanGame.Split("|");

            foreach (string frame in frames)
            {
                foreach (char c in frame)
                {
                    if (c == 'X') { balls.Add(10); prev = 10; }
                    else if (c == '/') { balls.Add(10 - prev); prev = 0; }
                    else if (c == '-') { balls.Add(0); prev = 0; }
                    else if (Char.IsDigit(c)) { prev = c - '0'; balls.Add(prev); }
                    else return null;
                }
            }
            return balls;
        }
    }
}