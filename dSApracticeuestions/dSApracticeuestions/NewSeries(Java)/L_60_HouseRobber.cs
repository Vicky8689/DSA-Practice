using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_60_HouseRobber
    {
        public static int MaxRobberAmount(int[] arr)
        {

            int ans = MaxRobberAmountSolve(arr,0, 0);
            return ans;
        }
        public static int MaxRobberAmountSolve(int[] arr ,int index , int max)
        {
            //[1,2,3,1]
            if (index>=arr.Length)
            {
                return max;
            }
            //enclude
            int enc = MaxRobberAmountSolve(arr, index+2, max + arr[index]);
            //exclude
            int exc = MaxRobberAmountSolve(arr, index+1, max);

            return Math.Max(enc, exc);

        }

    }
}
