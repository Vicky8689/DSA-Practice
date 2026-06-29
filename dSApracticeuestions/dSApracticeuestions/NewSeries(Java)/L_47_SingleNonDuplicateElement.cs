using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java
{
    public class L_47_SingleNonDuplicateElement
    {
        //use binary search 
        public static int findNonDuplicateElement(int[] arr)
        {
            int n = arr.Length;

            if (n == 0)
                return -1;

            if (n == 1)
                return 0;

            int s = 0;
            int e = n - 1;

            while (s < e)
            {
                int mid = s + (e - s) / 2;

                // Make mid even
                if (mid % 2 == 1)
                    mid--;

                if (arr[mid] == arr[mid + 1])
                {
                    s = mid + 2;
                }
                else
                {
                    e = mid;
                }
            }

            Printer.PrinArray(arr);
            Console.WriteLine($"Nonduplicat Element is {arr[s]}");

            return s;
        }
    }
}
