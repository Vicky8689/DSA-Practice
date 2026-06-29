using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions
{
    public static class SubArray
    {

        public static void PrinAllSubArray(int[] arr)
        {
            int n = arr.Length;
            //current array 
            Printer.PrinArray(arr);
            
                for (int i = 0; i < n; i++)
                {
                    for (int j = i; j < n; j++)
                    {
                         Printer.PrinArray(arr,i,j);
                    }
                    Console.WriteLine();

                } 
               
        }


    }
}
