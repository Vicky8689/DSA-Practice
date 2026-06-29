using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_37_BinarySearch_UpLB
    {

        public static int FindLowerBound(int[] arr ,int target)
        {
            Printer.PrinArray(arr);
            int s = 0;
            int e = arr.Length;
            int mid = s + (e-s) / 2;
            int ans = -1;
            while(s<=e)
            {
                
                if (arr[mid] >= target)//if midd is equal to target or greter then then move to left 
                {
                    //move to left 
                    ans = mid;
                    e = mid - 1;

                }
                else {
                    //move to right
                    s = mid + 1;
                }
                mid = s + (e - s) / 2;
            }

            Console.WriteLine($"LowerBound Index is :{ans}");
            return ans;

        }





        public static int FindUpperBound(int[] arr, int target)
        {
            Printer.PrinArray(arr);
            int s = 0;
            int e = arr.Length;
            int mid = s + (e - s) / 2;
            int ans = -1;
            while (s <= e)
            {

                if (arr[mid] <= target)
                {
                  
                    s = mid + 1;

                }
                else
                {
                    ans = mid;
                    e = mid -1;
                }
                mid = s + (e - s) / 2;
            }

            Console.WriteLine($"Upper Bound Index is :{ans}");
            return ans;

        }
    }
}
