using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public  class L_50_UnboundedSortedarray
    {

        public static int Search(int[] arr, int target)
        {
            Printer.PrinArray(arr);
            if (arr[0]==target)
            {
                return 0;
            }
            int start = 0;
            int end = 1;
            while (arr[end]<=target)
            {
                end *= 2;
            }
            start = end/2;
            //1 
            //[0,1,2,3,4,5,6,7,8,9,10] t =7 
            // Perform binary search in the found range
            var index =  BinarySearch(arr, start, end, target);
            if (index > 0)
            {
                Console.WriteLine($"ther targe found at index at {index} and value is {arr[index]}");
            }
            else
            {
                Console.WriteLine($"ther targe not found ");
            }
            return index;
        }

        private static int BinarySearch(int[] arr, int start, int end, int target)
        {
            while (start <= end)
            {
                int mid = start + (end - start) / 2;

                if (arr[mid] == target)
                    return mid;
                else if (arr[mid] < target)
                    start = mid + 1;
                else
                    end = mid - 1;
            }
            return -1; // Target not found
        }
    }
}
