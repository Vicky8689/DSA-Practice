using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_32_kedens
    {

        public static void MaximumSubArray(int[] arr)
        {
            int max_Sum = int.MinValue;
            int sum = 0; //storing current sum 
            for (int i = 0; i < arr.Length; i++)
            {
                //Step 1 : add current item 
                sum += arr[i];
                //Step 2 : update max_sum 
                if (sum>max_Sum)
                {
                    max_Sum = sum;
                }
                //Step 3 :  Dont Cary -ve number then reset it 
                if (sum<0)
                {
                    sum= 0;
                }
               

            }
            Console.WriteLine(max_Sum);
        }

        public static void MaximumSubArrayNsquare(int[] arr)
        {

            List<int> temp = new List<int>();
            int max = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                int currentSum = arr[i];
                for (int j = i + 1; j < arr.Length; j++)
                {
                    currentSum = currentSum + arr[j];
                    if (currentSum > max)
                    {
                        max = currentSum;
                    }
                }
            }
            Console.WriteLine(max);
        }
    }
}
