using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_61_CoinchangeII
    {
        public static int WayToCreatCoin(int amount , int[] coins)
        {
            int ans = WayToCreatCoinSolve(amount, coins,0);
            return ans;
        }
        public static int WayToCreatCoinSolve(int amount, int[] coins ,int index)
        {
            if (amount==0)
            {
                return 1;
            }
            if (amount < 0)
            {
                return 0;
            }
            if (coins.Length <= index)
            {
                return 0;
            }
            int include = WayToCreatCoinSolve(amount- coins[index], coins, index);
            int exclude = WayToCreatCoinSolve(amount , coins, index+1);
            return include + exclude;
        }
    }
}
