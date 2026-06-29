using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.L34_Recursion
{
    public  class L34
    {
        /// <summary>
        /// 👉 Take first character
        //👉 Reverse remaining string
        //👉 Add first character at the end
        /// </summary>
        /// <param name="str"></param>
        /// <returns>string</returns>
        public static string reversStringRecursive(string str  )
        {
            //base case 
            if (str.Length==1 || str.Length == 0)
            {
                return str;
            }
            return reversStringRecursive(str.Substring(1))+str[0];
             


        }
        public static string reversString(string str)
        {
            if(string.IsNullOrEmpty(str)) { return str; }  
            
            StringBuilder sb = new StringBuilder();
            int size = str.Length-1;
            while (size>=0) { 
                sb.Append(str[size]);
                size--;
            }
            return sb.ToString();
        } 
        public static bool isPalindrome(string str )
        {
            if (string.IsNullOrEmpty(str) ||str.Length<=1 )
            {
                return true;
            }
            int i = (str.Length - 1);
            if (str[0] != str[i])
            {
                return false;
            }
            return isPalindrome(str[1..i]);
           // return isPalindrome(str.Substring(1,i-1));
        }
        /// <summary>
        /// Time Complexity O(n) ans SC = O(1)
        /// </summary>
        /// <param name="str"></param>
        /// <param name="l"></param>
        /// <param name="r"></param>
        /// <returns></returns>
        public static bool isPalindrome(string str,int l ,int r)
        {
            if (string.IsNullOrEmpty(str) || r <= l)
            {
                return true;
            }

            if (str[l] != str[r])
            {
                return false;
            }
            return isPalindrome(str,l+1,r-1);

        }

        public static int aToPoewerB(int a, int b)
        {
            //base case 
            if (b==0)
            {
                Console.WriteLine($"Current Ans:{1}");
                return 1;
            }if (b == 1)
            {
                Console.WriteLine($"Current Ans:{a}");
                return a;
            }
            //Recursive Call
            int ans = aToPoewerB(a,b/2);
            //process 
            if (b%2==0)
            {
            Console.WriteLine($"Current Ans:{ans}*{ans}={ans * ans}");
                return ans * ans;
            }else
            {
                Console.WriteLine($"Current Ans:{a}*{ans}*{ans}={a*ans * ans}");
                return a*ans* ans;
            }
            
        }
        public static int aToPoewerByItrative(int a, int b)
        {
            //base case 
            if (b == 0)
            {
                return 1;
            }
            if (b == 1)
            {
                return a;
            }
            int ans = 1;

            while (b>0)
            {

                if (b % 2 != 0)
                {
                    ans *= a;
                }
                a =  a * a;
                b /= 2;

            }
            return ans;

        }

        public static void bubbleSortRecursive(ref int[] arr,int size)
        {
            //base case 
            if (size == 1)
            {
                return;
            }
            for (int j = 0; j < size-1 ; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;                 
                }

            }
            bubbleSortRecursive(ref arr, size-1);


        }
        public static void bubbleSort(ref int[] arr)
        {
            int size = arr.Length;
            for (int i=0;i<size-1;i++)
            {
               bool isSwaped = false;
                for (int j=0;j<size-i-1; j++)
                {
                    if (arr[j] > arr[j+1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j+1];
                        arr[j+1] = temp;
                        isSwaped = true;
                    }

                }
                if (!isSwaped)
                {
                    return;
                }


            }

        }


    }
}
