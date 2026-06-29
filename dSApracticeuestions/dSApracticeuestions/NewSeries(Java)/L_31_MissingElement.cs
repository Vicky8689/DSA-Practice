using dSApracticeuestions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java
{
    public class L_31_MissingElement
    {


        /// </summary>
        /// <param name="n"></param>
        /// <param name="isOptimize"></param>
        ///  | Complexity | Value  |
        ///  | ---------- | ------ |
        ///  | Time       | `O(n)` |
        ///  | Space      | `O(1)` |

        public static void MissingElementOfArray(int n , bool isOptimize = true )
        {
          
            int[] arr = new int[n];
            
            var ran = new Random();
            for (int i = 0; i < n; i++)
            {
                arr[i] = ran.Next(1, n + 1);
            }
           var  anslist = new List<int>();
            arr = [4, 5, 3 ,2 ,4];
            Printer.PrinArray(arr);

            //Solution (the Array contains 1 to n and length is n and in this array some are duplicat the n find missing element)

            if (isOptimize)
            {
                for (int i = 0; i < n; i++)
                {

                   int index = (Math.Abs( arr[i] )- 1);

                    if (arr[index] >= 0)
                    {
                        arr[index] *= -1  ;
                    }

                }
               for (int i =0;i<n;i++)
               {
                    if (arr[i] >=0)
                    {   
                        anslist.Add(i+1);
                    }

                }
               

            }
            else 
            {
                for (int i = 1; i <= n; i++)
                {
                    bool isPresent = false;
                    for (int j = 0; j < n; j++)
                    {
                        if (arr[j] == (i))
                        {
                            isPresent = true;
                        }
                    }
                    if (!isPresent)
                    {
                        anslist.Add(i);
                    }

                }
            }

            Printer.PrinArray(anslist.ToArray());
        

        }










    }
}
