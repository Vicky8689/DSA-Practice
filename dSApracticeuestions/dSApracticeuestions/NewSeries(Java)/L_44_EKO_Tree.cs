using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_44_EKO_Tree
    {
        public static int saveTree(int[] tree  , int m )
        {
            Array.Sort(tree);
            int n = tree.Length;
            int s = 0;
            int e = tree[n-1];
            int mid = s + (e-s) / 2;
            int ans = -1;
            while (s<=e)
            {
                if (isPosible(tree,m,mid))
                {
                    //sace ans 
                    ans = mid;
                    s = mid + 1;

                }
                else
                {
                    e = mid - 1;
                }
                mid = s + (e - s) / 2;

            }
            Console.WriteLine($"Max Hight to Collect Wood from {m} Trees is {ans} ");
            return ans;


        } 
        public static bool isPosible(int[] arr , int m , int mid )
        {
            int H = 0;

            for (int i=0;i<arr.Length;i++)
            {
                if (arr[i]>mid)
                {
                    H = H + arr[i] - mid;

                }
                if (H>=m)
                {
                    return true; 

                }
            }
            return false;
        }
    }
}
