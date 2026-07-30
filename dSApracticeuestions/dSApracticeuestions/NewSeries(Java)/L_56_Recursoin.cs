using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_56_Recursoin
    {
        public static int ClimbingStairs(int n)
        {
            if (n==0)
            {
                return 1;
            }
            if (n == 1) { return 1; }

            int ans = ClimbingStairs(n-1) + ClimbingStairs(n-2);
            Console.WriteLine(ans);
            return ans;
        }

    }
}
