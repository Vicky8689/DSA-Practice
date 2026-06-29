using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_38_PeakOfMountain
    {
        public static void FindPeakOfMountain(int[] arr)
        {
           


            Printer.PrinArray(arr);
            int s = 0;
            int n = arr.Length;
            int e = n - 1;
            int mid = s + (e-s) / 2;
            int ans = -1;
            while (s<e)
            {
                //increasing slope
                if (arr[mid] < arr[mid+1] )
                {
                    s = mid + 1;

                }//Decreasing Slope 
               else  
                {
                    e =mid;

                }

                mid = s + (e - s) / 2;

            }

            Console.WriteLine($"The Peak of mountain is : {arr[s]}");
        }
    }
}
