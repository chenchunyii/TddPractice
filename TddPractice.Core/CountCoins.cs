using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TddPractice.Core
{
    public class CountCoins
    {

        private readonly int[] Coins = [1, 5, 10, 25];
        public int? CountWays(int amount)
        {
            if (amount < 0) return null;
            if (amount == 0) return 0;

            int[] dp = new int[amount + 1];
            dp[0] = 1;

            foreach (int coin in Coins)
            {
                for (int i = coin; i <= amount; i++)
                {
                    dp[i] += dp[i - coin];
                }
            }

            return dp[amount];
        }
    }
}