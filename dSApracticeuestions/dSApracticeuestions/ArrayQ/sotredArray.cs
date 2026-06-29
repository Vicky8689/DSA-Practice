using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.ArrayQ
{
    public class sotredArray
    {
       public static int[] MergeTwoSortedArrey(int[] first , int[] second)
        {

            int findex = 0;
            int sindex = 0;
            int n = first.Length + second.Length;
            int[] arr= new int[n];
            int mainIndex = 0;
            while (first.Length > findex && second.Length>sindex )
            {
                if (first[findex] > second[sindex])
                {
                    arr[mainIndex] = second[sindex];
                  
                    sindex++;
                }
                else
                {
                    arr[mainIndex] = first[findex];
                   
                    findex++;
                }
                mainIndex++;
            }
            while (first.Length > findex)
            {
                arr[mainIndex] = first[findex];
                
                findex++;
                mainIndex++;
            }
            while (second.Length > sindex)
            {
                arr[mainIndex] = second[sindex];
              
                sindex++;
                mainIndex++;
            }
            return arr;


        }
    


    }
}
