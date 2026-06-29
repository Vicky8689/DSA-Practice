using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_40_BinarySearchOnAnswerPattern
    {
        public static double Sqrt(int num)
        {

            double s = 0;
            double e = (num / 2) + 1;
            double ans = -1;
            double mid = s + (e - s) / 2;
            while (s<=e)
            {
                if (mid*mid<=num)
                {
                    ans = mid;
                    s = mid + 0.001;
                }
                else
                {
                    e = mid - 0.001;
                }
                mid = s + (e - s) / 2;

            }
            Console.WriteLine($"SquareRoot of {num} is {ans}");
            return ans;

        }
    }
}
