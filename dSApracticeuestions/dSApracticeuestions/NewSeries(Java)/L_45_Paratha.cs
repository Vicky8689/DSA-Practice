using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_45_Paratha
    {
        public static int minimumTimeToCookParatha(int[] Rank, int i,int paratha )
        {

            int s = 0;
            Array.Sort( Rank );
            int e = Rank[Rank.Length - 1]*(paratha*(paratha+1) /2);
            int mid = s + (e-s) / 2;
            int ans = -1;
            while (s<=e)
            {
                if (isPosibleSoulution( Rank,  i,  paratha , mid))
                {
                    ans = mid;
                    e = mid - 1;
                }
                else
                {
                    s = mid + 1;

                }
                mid = s + (e - s) / 2;
            }
            Console.WriteLine($"Minimum {ans}");
            return ans;

        }
        public static bool isPosibleSoulution(int[] Rank, int cook, int paratha,int  min)
        {
            int pcount = 0;
            int currtime = 0;
            for (int i=0; i<cook; i++)
            {
                currtime = 0;
                for (int j = 1; j <= cook; j++)
                {
                    if (currtime + (Rank[i] * j)<=min)
                    {
                        currtime = currtime + (Rank[i]*j);
                        pcount++;
                    }
                    else
                    {
                        break;
                    }



                }
                if (pcount>=paratha)
                {
                    return true;
                }

            }
            return false;

        }
    }
}
