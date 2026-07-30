using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_54_Recursoin_D1
    {
        //Print 1 to N / N to 1
        public static void PrintNumbern1(int n)
        {
            if(n==0) { return; }
            Console.WriteLine(n);
            PrintNumbern1(n-1);

        }
        public static void PrintNumber1N(int n)
        {
            if (n == 0) { return ; }

            PrintNumber1N(n - 1);
            Console.WriteLine(n);
        }
        //Sum of first N numbers
        public static int SumOfFirstN(int n)
        {
            if (n == 1) { return n; }

           return n +SumOfFirstN(n - 1);
            
        }
        //Factorial
        public static int FactorialOfN(int n)
        {
            if (n == 0) { return 1; }

            return n * FactorialOfN(n - 1);

        }
        //Fibonacci
        public static void FibonacciSeries( int n)
        {

            int a = 0;
            int b = 1;
            Console.WriteLine(a);
            Console.WriteLine(b);
            FibonacciSeriesSolove(a,b ,n , 2 );

        }
        public static void FibonacciSeriesSolove(int a,int b, int n, int count )
        {

            if (n == count) { return; }

            Console.WriteLine(a+b);
            FibonacciSeriesSolove(b,a+b,n,count+1);

        }
        //Reverse a string or array
        public static void ReverseArray( int[] arr , int s , int e )
        {
            if (s>=e) { return ; }

            int temp = arr[s];
            arr[s] = arr[e];
            arr[e] = temp;
            ReverseArray( arr,s+1,e-1);

        }
        //Find max/sum in an array
        public static (int min,int max) ArrayMinMax(int[] arr ,int index = 0,int min = int.MaxValue , int max = int.MinValue)
        {
            //base case
            if (index>= arr.Length)
            {
                return (min ,max);
            }
            //preprocesing
            if (arr[index]>max)
            {
                max = arr[index];
            }
            if (arr[index] < min)
            {
                min = arr[index];
            }
            return ArrayMinMax(arr,index+1,min,max);


        }
        //Binary Search (recursive)
        public static bool BinarySearch(int[] arr, int s, int e,  int target)
        {
            int mid = s + (e - s) / 2;
            if (s >= e) { return false; }
            if (arr[mid]==target)
            {
                return true;
            }
            else if (arr[mid] > target)
            {
                s = mid + 1;
            }
            else
            {
                e = mid - 1;
            }
           
           return BinarySearch(arr,s,e,target);

        }

        //occurance of target
        public static int OccuranceOfTarget(int[] arr,int index ,int target , int ans=0)
        {
            if (arr.Length<=index)
            {
                return ans;
            }
            if (arr[index]==target)
            {
                 ans++;
            }
            return OccuranceOfTarget(arr,index+1,target ,ans);
           
        }
        public static int printDigit(int n ,int i=0,int ans = 0 )
        {
            if (n<=0)
            {
                return ans;

            }
             ans = ans * 10 + (n % 10);
            return printDigit(n / 10,i+1, ans);

          //  Console.Write(n % 10);

           // return ans;
        }
    }
}
