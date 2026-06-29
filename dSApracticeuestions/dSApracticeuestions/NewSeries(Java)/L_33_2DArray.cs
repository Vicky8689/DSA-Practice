using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public  class L_33_2DArray
    {

        public static void SumOfEachRow(int[][] arr)
        {
            List<int> ans = new List<int>();
            int rL= arr.Length;
            int cL = arr[0].Length;

            for (int row =0;row<rL;row++)
            {
                int sum = 0;
                for (int col = 0; col < cL; col++) 
                {
                    sum+= arr[row][col];
                }
                ans.Add(sum);
            }
            Printer.PrinArray(ans.ToArray());

        }



        public static void PrintWave(int[][] arr)
        {
            List<int> ans = new List<int>();
            int rL = arr.Length;
            int cL = arr[0].Length;

            for (int col = 0; col < cL; col++)
            {
                if (col%2==0) //(!(col&1))
                {
                    for (int row = 0; row < rL; row++)
                    {
                        ans.Add(arr[row][col]);

                    }
                }
                else 
                {
                    for (int row = rL - 1; row >= 0; row--)
                    {
                        ans.Add(arr[row][col]);
                    }
                } 

                

            }
            Printer.PrinArray(ans.ToArray());

        }


        public static void TansposeofMatrix(int[][] arr)
        {
            List<int> ans = new List<int>();
            int rL = arr.Length;
            int cL = arr[0].Length;

            int newrL = cL;
            int newcL = rL;
            int[][] newArr = new int[newrL][];
            for (int i =0; i< newrL; i++)
            {
                newArr[i] = new int[newcL];
            }

            Console.WriteLine("[");
            foreach (var item in arr)
            {
                Console.WriteLine();
                Printer.PrinArray(item);
                Console.WriteLine();
            }
            Console.WriteLine("]");

            for (int row = 0; row < rL; row++)
            {

                for (int col = 0; col < cL; col++)
                {
                    
                    newArr[col][row] = arr[row][col];
                   

                }                                                                                                                 

            }
            Console.WriteLine("[");
            foreach (var item in newArr)
            {
                Console.WriteLine();
                Printer.PrinArray(item);
                Console.WriteLine();
            }
            Console.WriteLine("]");


        }






    }
}
