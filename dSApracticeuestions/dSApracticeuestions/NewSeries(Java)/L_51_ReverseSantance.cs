using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_51_ReverseSantance
    {
        public static string ReverseSentsance(string str)
        {
            
         
            StringBuilder sb = new StringBuilder();
            sb.Append("-");
            int j = str.Length-1;
           
            int i = j;
            //step 1  removie taling space 
            while (i >= 0 && str[i] == ' ')
            {
                i--;
            }
            j = i;
            while (j>=0)
            {
                //step 2: find starting point of word
                while (j>=0 && str[j]!=' ')
                {
                    j--;
                }
                //step 3 add 
                sb.Append(str.Substring(j + 1, i -j));
                //step 4 remove unwanted space
                while (j>=0 && str[j]==' ')
                {
                    j--;
                }
                //step 5 :append space
                if (j>=0)
                {
                    sb.Append(' ');
                }
                //step 6 place i to j 
                i = j;

            }
                  
            sb.Append("-");
            Console.WriteLine(sb.ToString());
            return sb.ToString();


        } 

        public static char getMostOccrenceCharin(String str)
        {
            int n= str?.Length?? 0;
            if (n==0)
            {
                Console.WriteLine($"str:{str}this is empty or null");
                return '0';
            }
            char ans =str[0];
            int max = 0;
            Dictionary<char,int> map = new Dictionary<char,int>();

            //step 1 add in dictionary
            for (int i=0;i<n;i++)
            {
              
                if (map.ContainsKey(str[i]))
                {
                    map[str[i]]++;
                }
                else
                {
                    map.Add(str[i],1);
                }
            }
            //step 2 find in dictionare

            foreach (var c in map) 
            {
                if (c.Value > max)
                {
                    max = c.Value;
                    ans = c.Key;
                }
                else if (c.Value==max)
                {
                    if (c.Key<ans)
                    {
                        ans = c.Key;
                    }
                }
            }


            Console.WriteLine($"The most Occurring char for {str} is {ans}");
            return ans; 
        }


        public static char getMostOccrenceCharM2(String str)
        {
            int n = str?.Length ?? 0;
            if (n == 0)
            {
                Console.WriteLine($"str:{str}this is empty or null");
                return '0';
            }
            char ans = str[0];
            int max = 0;
            int[] arr = new int[26];
            
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = 0;
            }

            for (int i = 0; i < str.Length; i++)
            {
                int index = str[i]-'a';
                arr[index]++;
            }
            int maxindex=0; 
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > arr[maxindex]) 
                {
                    maxindex = i;
                }
                    
            }
            maxindex += 97;
            ans = (char)maxindex;


            Console.WriteLine($"The most Occurring char for {str} is {ans}");
            return ans;
        }
    }
}
