



using dSApracticeuestions;
using dSApracticeuestions.ArrayQ;
using dSApracticeuestions.L_38PhoneKeyPad_Recursion_;
using dSApracticeuestions.L_39PermutationofString;
using dSApracticeuestions.L34_Recursion;
using dSApracticeuestions.L37_SubsetAndSubSequence;
using System.Diagnostics;
using System.Text;

namespace dsaPrctive
{

    public class ProgramPractice
    {

        static void  Main2(string[] arg)
        {

            //Fibonacci series
            //Console.Write("Enter Length :");
            //int n = Convert.ToInt32( Console.ReadLine());
            //int pre = 0;
            //int curr = 1;
            //if (n <= 1)
            //{
            //    Console.WriteLine(pre);
            //    return;
            //}
            //Console.WriteLine(pre);
            //Console.WriteLine(curr);
            //for (int i=3;i<=n;i++)
            //{
            //    int temp = pre + curr;
            //    pre = curr;
            //    curr = temp;
            //    Console.WriteLine(temp);

            //}

            //reverse number 

            //int num = 123;
            //int ans = 0;
            //while (num > 0) {
            //    int dig = num % 10;
            //    ans = ans*10 + dig;
            //    num /= 10;
            //}
            //Console.WriteLine(ans);

            //reverseString

            //string str = "VickyYadav";
            //StringBuilder ans = new StringBuilder();
            //reverseString(str, ans);
            //Console.WriteLine(ans);
            //string[] strArray = {"vicky", "yadav", "test" };
            //for(int i = 0;i<strArray.Length;i++ ) {
            //    StringBuilder ansNew = new StringBuilder();

            //    strArray[i]= reverseString(strArray[i], ansNew); 
            //    Console.WriteLine(ansNew);
            //}


            //character-occurrence-in-a-string

            //string str = "vicky Yadav";
            //str = str.Replace(" ",string.Empty);
            //Dictionary<char, int> pair = new Dictionary<char, int>();
            //foreach (char c in str) {
            //    if (pair.ContainsKey(c))
            //    {
            //        pair[c]++;
            //    }
            //    else
            //    {
            //        pair.Add(c, 1);
            //    }

            //}
            //foreach (var i in pair)
            //{
            //    Console.WriteLine($"{i.Key} --{i.Value} ");
            //}

            //Move Zeros 
            int[] arr = { 1, 0, 3, 0, 0, 6, 7,0 };
            //int j = 0; 

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (arr[i] != 0)
            //    {
            //        int temp = arr[i];
            //        arr[i] = arr[j];
            //        arr[j] = temp;
            //        j++;
            //    }
            //}



            //int index = 0;
            //for (int i=0;i<arr.Length;i++)
            //{

            //    if (arr[i]!=0)
            //    {
            //        arr[index] = arr[i];
            //        index++;
            //    }

            //}

            //for (int i = index; i < arr.Length; i++)
            //{
            //    arr[i] = 0;
            //}

            //for (int j = 0; j < arr.Length ; j++)
            //{
            //    bool isSwapped = false;
            //    for (int i = 0; i < arr.Length - 1-j; i++)
            //    {
            //        if (arr[i] == 0 && arr[i + 1] != 0)
            //        {
            //            arr[i] = arr[i + 1];
            //            arr[i + 1] = 0;
            //            isSwapped = true;
            //        }

            //    }
            //    if (!isSwapped) { break; }
            //}


            //foreach (var i in arr)
            //{
            //    Console.WriteLine(i);
            //}

            //find duplicate in array 
            //arr = new int[]{ 1, 0, 3, 5, 1, 7,3 };
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (arr[i] == -1)
            //    {
            //        continue;
            //    }
            //    int count = 1;
            //    for (int j = i+1; j < arr.Length; j++)
            //    {

            //        if (arr[j] == arr[i])
            //        {
            //            arr[j] = -1;
            //            count++;
            //        }
            //    }
            //    Console.WriteLine($"{arr[i]}={count}");
            //    arr[i] = -1;

            //}

            string str = "aaabbcdddd";
            int i = 0; int j = 0;
            StringBuilder sb = new StringBuilder();
            int count = 0;
            while (j<str.Length)
            {
                if (str[i]== str[j] )
                {
                    j++;
                    count++;
                }
                else {
                    sb.Append(str[i]);
                    sb.Append(count);
                    i = j;
                    count = 0;

                }


            }
            sb.Append(str[i]);
            sb.Append(count);
            Console.WriteLine(sb.ToString());
             
        }
        public static string reverseString(string str , StringBuilder ans)
        {
            for (int i = str.Length - 1; i >= 0; i--)
            {

                ans.Append(str[i]);
            }

            return ans.ToString();

        }


    }





}











