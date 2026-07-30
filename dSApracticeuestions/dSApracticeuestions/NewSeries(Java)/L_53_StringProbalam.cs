using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_53_StringProbalam
    { 
        public static string CompresString(char[] s)
        {
            if (s.Length==0)
            {
                return "";
            }
            StringBuilder sb = new StringBuilder();
            int count = 1;
            char CurrChar = s[0];
            for (int i=1;i<s.Length;i++)
            {
                if (CurrChar == s[i])
                {
                    count++;

                }
                else
                {
                    sb.Append(CurrChar);
                    if (count>1)
                    {
                        sb.Append(count);
                    }
                    CurrChar = s[i];
                    count = 1;
                }

            }

            Console.WriteLine($"Compresed string {sb.ToString()}");
            return sb.ToString();

        }
        public static int LongetUniqueSubSequence(string s)
        {
            int max = 0;
            int left = 0;
            Dictionary<char, int> dic = new Dictionary<char, int>();
            for (int right = 0; right<s.Length; right++)
            {
                if (dic.ContainsKey(s[right]) && dic[s[right]]>=left)
                {
                    left = dic[s[right]]+1;
                }
                dic[s[right]] = right;
                max = Math.Max(max,right-left+1);
            }
            Console.WriteLine($"LongestSubsequence of str :{s}  length : {max}");
            return max;

        } 
    }
}
