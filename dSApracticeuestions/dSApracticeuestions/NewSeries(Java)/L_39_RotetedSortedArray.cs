using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_39_RotetedSortedArray
    {
        public static int PivotElementInArray(int[] arr) //compair with end is more easy 
        {
            Printer.PrinArray(arr);
            int n= arr.Length;
            int s = 0;
            int e = n - 1;
            int ans = -1;
            int mid = s + (e - s) / 2;
            while (s<=e)
            {
                if (arr[n-1] >=arr[mid])
                {
                    e = mid - 1;
                   
                }
                else{
                    ans = mid;
                    s = mid + 1;
                }
                mid = s + (e - s) / 2;
            }

            Console.WriteLine($"Pivot index is : {ans} and element is : {(ans != -1 ? arr[ans]:ans)}");
            return ans; 
        }


        public static int SearchInSortedRotedArray(int[] arr ,int target) 
        {
           
            int n= arr.Length;
            int pivot = PivotElementInArray(arr);
            if (pivot==-1)
            {
                return L_36_BinarySearch.BinarySearchInArray(arr, target);
                 
            }
            if (arr[0]<=target && target <= arr[pivot])
            {
                return L_36_BinarySearch.BinarySearchInArray(arr, target , 0,pivot);
            }
            else
            {
                return L_36_BinarySearch.BinarySearchInArray(arr, target,pivot+1,n);
            }

        }
    }
}
