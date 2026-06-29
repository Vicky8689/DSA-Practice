using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public  class L_43_AggressiveCow
    {
        //O(N log(MaxDistance))
        public static int MinDistanceBTCows(int[] arr , int k )
        {
            Array.Sort(arr);
            int s = 0;
            int n = arr.Length;
            int e = arr[n - 1] - arr[0];
            int mid = s + (e-s) / 2;
            int ans = -1;
            while (s<=e)
            {
                if (isPossibleAns(arr,k,mid))
                {
                    //stor ans 
                    ans = mid;
                    s = mid + 1;
                   

                }
                else
                {
                    e = mid - 1;

                }
                mid = s + (e - s) / 2;
            }
            Console.WriteLine($"Min distance B/T {k} cows is {ans}");
            return ans;
        }
        public static bool isPossibleAns(int[] arr, int k, int mid )
        {
            int count = 1;
            int n = arr.Length;
            int lastplace = arr[0];
            for (int i=1; i<n;i++)
            {
                if (arr[i]-lastplace>=mid)
                {
                    //place the cow 

                    lastplace = arr[i];
                    count++;

                }
                if (count>=k)
                {
                    return true;
                }

            }
            return false;

        }

    }
}
