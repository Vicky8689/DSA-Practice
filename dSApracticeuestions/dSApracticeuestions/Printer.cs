using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions
{
    public static class Printer
    {
        public static void PrinArray<T>(T[] arr)
        {
            Console.Write("Array :[ ");
            foreach (var item in arr) {
                Console.Write(item+" ");
            }
            Console.WriteLine("]");
            

        }
        //public static void PrinArray(string[] arr)
        //{
        //    Console.Write("Array :[ ");
        //    foreach (var item in arr)
        //    {
        //        Console.Write(item + " ");
        //    }
        //    Console.WriteLine("]");


        //}
        public static void PrinArray(int[] arr,int s,int e)
        {
            Console.Write("Array :[");
            for(int i=s ;i<=e;i++ )
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine("]");


        }
        public static void printBinary(int num)
        {
            int i = 0;
            if (num == 0)
            {
                Console.Write(" " + 0);
            }
            while (num>0)
            {
                int dig = num % 2;
                Console.Write(" "+dig);
                num /= 2;
            }
        }


    }
}
