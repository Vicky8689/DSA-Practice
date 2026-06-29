using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace dSApracticeuestions
{
    public class PracticeClass
    {
        public static string reverseString(string str)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = str.Length - 1; i >= 0; i--)
            {
                sb.Append(str[i]);

            }
            return sb.ToString();

        }
        public static string reverseStringOfSantance(string str)
        {
            string[] strArr = str.Split(' ');
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < strArr.Length; i++) {
                sb.Append(reverseString(strArr[i]));
                sb.Append(" ");
            }
            return sb.ToString();
        }

        public static string reverseStringOfSantance2(string str)
        {

            StringBuilder sb = new StringBuilder();
            string s = string.Empty;
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == ' ')
                {
                    s = s + str[i];
                    sb.Append(s);
                    s = string.Empty;
                }
                else
                {
                    s = str[i] + s;

                }

            }

            sb.Append(s);
            return sb.ToString();
        }

        public static string reverseStringOfSantance3(string str)
        {

            StringBuilder sb = new StringBuilder();
            StringBuilder word = new StringBuilder();


            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == ' ')
                {
                    word.Append(str[i]);
                    sb.Append(word);
                    word.Clear();
                }
                else
                {
                    word.Insert(0, str[i]);

                }

            }

            sb.Append(word);
            return sb.ToString();
        }
        public static Dictionary<char,int> countOfCharatoreINString(string str){

            Dictionary<char, int> ans = new Dictionary<char, int>();
            foreach (var c in str)
            {
                if (!ans.ContainsKey(c))
                {
                    ans[c]=1;
                }
                else
                {
                    ans[c] ++; 
                }

            }
            return ans;

            }

        public static string removeDuplicatFromString(string str)
        {
            StringBuilder sb = new StringBuilder();
            Dictionary<char, int> ans = new Dictionary<char, int>();
            foreach (var c in str)
            {
                if (!ans.ContainsKey(c))
                {
                    ans[c] = 1;
                    sb.Append(c);
                }
                else
                {
                    ans[c]++;
                }

            }
            
            return sb.ToString();

        }
        public static void RunPractice()
        {
            //            🔹 String Based Logic

            //Reverse a string without using inbuilt function

            Console.WriteLine(reverseString("abcde"));


            //Reverse words in a sentence
            Console.WriteLine(reverseStringOfSantance("vicky is good boy."));
            Console.WriteLine(reverseStringOfSantance2("vicky is good boy."));
            Console.WriteLine(reverseStringOfSantance3("vicky is good boy."));
            //Count occurrence of each character in a string
            var ans = countOfCharatoreINString("vicky is good boy.");
            foreach (var i in ans)
            {
                Console.WriteLine(i.Key+"  "+i.Value);
            }
            Console.WriteLine(removeDuplicatFromString("aabcdeb"));
            
            //Remove duplicate characters from string

            //Find first non - repeated character

            //Check if two strings are anagrams

            //Find longest substring without repeating characters

            //🔹 Array Based Logic
            //            Find second largest number in array

            //Find missing number in array(1 to n)

            //Find duplicate numbers in array

            //Remove duplicates from array

            //Sort array without using inbuilt sort

            //Move all zeros to end

            //Find pair whose sum equals target

            //Find maximum subarray sum(Kadane's logic)

            //Merge two sorted arrays

            //Rotate array by k positions

            //🔹 Number Based Logic

            //Check prime number

            //Print Fibonacci series

            //Factorial using recursion

            //Armstrong number

            //Swap two numbers without third variable

            //Reverse a number

            //Count digits in number

            //🔹 Collection / HashMap Logic(Important)

            //How to remove duplicates using HashSet

            //Count frequency using HashMap

            //How HashMap works internally

            //Difference between HashSet and HashMap

            //Convert List to Set
        }






    }
}
