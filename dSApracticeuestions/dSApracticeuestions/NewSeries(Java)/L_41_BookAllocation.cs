using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_41_BookAllocation
    {
        public static int AcclocateBookMinMax(int[] arr, int k )
        {
            Printer.PrinArray(arr);
            int sum = arr.TotalSum();
            int s = 0;
            int e = sum;
            int ans = -1;
            int mid = s + (e - s) / 2;
            while (s<=e)
            {
                if (isMidisValid(arr,k ,mid))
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
            Console.WriteLine($"The max of min book allocation is : {ans}");
            return ans; 


        }
        public static bool isMidisValid(int[] arr, int k , int mid)
        {
            int sum = 0;
            int count = 1;
         
            for (int i = 0; i < arr.Length; i++) 
            {
                if (arr[i]>mid)
                {
                    return false;
                }
                sum += arr[i];
                if (sum<=mid)
                {
                    continue;
                }
                else
                {
                    count++;
                    sum = arr[i];
                }
                if (count>k)
                {
                    return false;
                }
            }
            if (count < k)
            {
                return false;
            }
            return true;


        }
    }
}
