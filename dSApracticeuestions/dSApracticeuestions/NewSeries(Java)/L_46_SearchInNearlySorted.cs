using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java
{
    public  class L_46_SearchInNearlySorted
    {
        public static int SearchinNearlySortedArray(int[] arr , int target)
        {
            int index = -1;

            int s = 0; 
            int e = arr.Length-1;
            int mid = s + (e-s) / 2;
            while (s<=e)
            {
                if (arr[mid] == target)
                {
                    index  = mid;
                    break;
                }
                else if (arr[mid+1] == target)
                {
                    index = mid +1;
                    break;
                }
                else if (arr[mid-1] == target) {
                    index = mid - 1;
                    break;
                }
                else if (arr[mid]< target) {
                    s = mid + 2;
                    
                }
                else {
                    e = mid - 2;

                }

                mid = s + (e - s) / 2;
            }

            Printer.PrinArray(arr);
            Console.WriteLine($"the index at target is {index}");

            return index;
        }
    }
}
