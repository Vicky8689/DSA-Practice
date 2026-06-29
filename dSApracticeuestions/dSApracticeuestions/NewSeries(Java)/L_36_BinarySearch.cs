using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_36_BinarySearch
    {
        public static int BinarySearchInArray(int[] arr ,int target)
        {
            int s = 0;
            int n = arr.Length;
            int e = n - 1;
            int mid = s + (e - s) / 2;

            while (s<=e)
            {
                if (arr[mid] == target)
                {
                    Console.WriteLine($"Target Index is :{mid}");
                    return mid;
                }
                if (arr[mid] > target)
                {
                    e=mid-1;
                }
                if (arr[mid] < target)
                {
                    s=mid+1;
                }
                mid = s + (e - s) / 2;

            }
            Console.WriteLine("Target is not found");
            return -1;

        }

        public static int BinarySearchInArray(int[] arr, int target,int s ,int e )
        {
            //int s = 0;
            //int n = arr.Length;
            //int e = n - 1;
            int mid = s + (e - s) / 2;

            while (s <= e)
            {
                if (arr[mid] == target)
                {
                    Console.WriteLine($"Target Index is :{mid}");
                    return mid;
                }
                if (arr[mid] > target)
                {
                    e = mid - 1;
                }
                if (arr[mid] < target)
                {
                    s = mid + 1;
                }
                mid = s + (e - s) / 2;

            }
            Console.WriteLine("Target is not found");
            return -1;

        }
    }
}
