using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public  class L_34_2DArray_Part2
    {


        public static void Rotateto90ofMatrix(int[][] arr)
        {

            //Step 1: get Transpose 
            List<int> ans = new List<int>();
            int rL = arr.Length;
            int cL = arr[0].Length;

            int newrL = cL;
            int newcL = rL;
            int[][] newArr = new int[newrL][];
            for (int i = 0; i < newrL; i++)
            {
                newArr[i] = new int[newcL];
            }

            for (int row = 0; row < rL; row++)
            {

                for (int col = 0; col < cL; col++)
                {

                    newArr[col][row] = arr[row][col];


                }

            }

            //Step 2 : Reverse Matrix 

            for (int row = 0; row < newrL; row++)
            {
                int s = 0;
                int e  = newcL-1;
                while (s<=e)
                {
                    int temp = newArr[row][s];
                    newArr[row][s] = newArr[row][e];
                    newArr[row][e] = temp;
                    s++;
                    e--;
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


        public static void SpirelPrintofMatrix(int[][] arr)
        {
            int rl = arr.Length;
            int cl = arr[0].Length;
            int count = 0;
            int sC = 0;
            int sR = 0;
            int eC = cl - 1;
            int eR = rl - 1;
            int total = rl * cl;
            while (total > count)
            {
                for (int col = sC;col<=eC && total > count; col++)
                {
                    count++;
                    Console.WriteLine(arr[sR][col]);
                }
                sR++;

                for (int row = sR ; row <= eR && total > count; row++)
                {
                    count++;
                    Console.WriteLine(arr[row][eC]);
                }
                eC--;

                for (int col = eC; col >= sC && total > count; col--)
                {
                    count++;
                    Console.WriteLine(arr[eR][col]);
                    
                }
                eR--;

                for (int row = eR; row >= sR && total > count; row--)
                {
                    count++;
                    Console.WriteLine(arr[row][sC]);

                }
                sC++;

            }
            
        }
    }
}
