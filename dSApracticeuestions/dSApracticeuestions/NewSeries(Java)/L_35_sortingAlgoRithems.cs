using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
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

        public static void QuickSort(int[] arr)
        {
            Console.WriteLine("QuickSort");
            Printer.PrinArray(arr);
            int s = 0;
            int e = arr.Length - 1;
            SolveQuickSort(arr,s,e);
            Printer.PrinArray(arr);

        }
        public static void SolveQuickSort(int[] arr, int s ,int e)
        {
            //base case 
            if (s>=e)
            {
                return;
            }
            int pivot = Partition(arr,  s,  e);
            SolveQuickSort(arr,s,pivot-1);
            SolveQuickSort(arr,pivot+1,e);
        }
        public static int Partition(int[] arr, int s, int e)
        {
            //find correct potion of element
            int count = 0;
            for (int i =s+1; i<=e;i++)
            {
                if (arr[i] <= arr[s])
                {
                    count++;
                }
            }
            int pivotIndex = s + count;
            //swap or fixe at correct postion
            int temp = arr[s];
            arr[s] = arr[pivotIndex];
            arr[pivotIndex] = temp;
            int pivot = arr[pivotIndex];
            //ensure all left <arr[pivot]<right elements
            int p = s;
            int q = e;
            while (p<pivotIndex && q>pivotIndex)
            {
                while (p < pivotIndex && arr[p] <= arr[pivotIndex])
                {
                    p++;
                }
                while (q > pivotIndex && arr[q] > arr[pivotIndex])
                {
                    q--;
                }
                //at position both are at wrong position 
                temp = arr[p];
                arr[p] = arr[q];
                arr[q] = temp;

            }
            return pivotIndex;

        }



    }
}
