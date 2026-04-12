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

            List<int>? balls = ParseBalls(game);

            if (balls == null || balls.Count == 0) return null;

            return CalculateScore(balls);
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

        private int CalculateScore(List<int> balls)
        {
            int score = 0;
            int i = 0; // index

            for (int frame = 0; frame < 10; frame++)
            {
                if (balls[i] == 10) // strike
                {
                    score += 10 + balls[i + 1] + balls[i + 2];
                    i += 1;
                }
                else if (balls[i] + balls[i + 1] == 10) // spare
                {
                    score += 10 + balls[i + 2];
                    i += 2;
                }
                else
                {
                    score += balls[i] + balls[i + 1];
                    i += 2;
                }
            }

            return score;

        }
    }
}