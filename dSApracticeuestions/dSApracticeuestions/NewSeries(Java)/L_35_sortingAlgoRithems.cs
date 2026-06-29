using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_35_sortingAlgoRithems
    {
        public static void selectionSort(int[] arr)
        {
            Console.WriteLine("Selection Sort");
            int n = arr.Length;

            for (int i = 0;i<n-1;i++)
            {
                //inialy we asum i is min index and now we want to replace this min value to new min value 
                int minindex = i;
                for (int j = i+1; j<n;j++)
                {
                    if (arr[j] < arr[minindex])
                    {
                        minindex = j;
                    }

                }
                //swap
                int temp = arr[i];
                arr[i] = arr[minindex];
                arr[minindex] = temp;
               
            }

            Printer.PrinArray(arr);

        }


        public static void BubbleSort(int[] arr)
        {
            Console.WriteLine("Bubble Sort");
            int n = arr.Length;
            
            for (int i = 0; i < n -1; i++) //n-1
            {
               
                for (int j = 0; j < n-i-1; j++)  //n-i-1 
                {
                    if (arr[j] > arr[j+1])
                    {
                        //swap element 
                       int temp = arr[j];
                        arr[j] = arr[j+1];
                        arr[j+1] = temp;
                    }

                }
            }

            Printer.PrinArray(arr);

        }


        public static void InsertionSort(int[] arr)
        {
            Console.WriteLine("Insertion Sort");
            int n = arr.Length;

            for (int i = 1; i < n ; i++)
            {
               
                int prv = i - 1;
                int currValue = arr[i]; //value ko stro k ke rakh lo isko sahi potion pe rkhna hia 
                //moving prv back word
                //sort from start and shift to correct potion 
                while ( prv>=0 && currValue < arr[prv]) 
                {
                    //shifting
                    arr[prv+1] = arr[prv];
                    prv--; 

                }
                //updat current value
                arr[prv+1]=currValue;

                

            }

            Printer.PrinArray(arr);

        }




    }
}
