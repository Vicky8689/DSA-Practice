using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.L_38PhoneKeyPad_Recursion_
{
     public class L_38_PhoneKeyPad
    {
        public static void Sovle(string num ,int i,string op , List<string> ans, List<string> key)
        {
            if (i>=num.Length)
            {

                ans.Add(op);
                return;
            }
            int curentNum = num[i] - '0';
            //mapping
            string maping = key[curentNum];
            for (int k=0; k<maping.Length;k++)
            {
                op += maping[k];
                Sovle(num, i + 1, op, ans, key);
                op= op.Substring(0, op.Length-1);
            }
            op = "";


        }
        public static List<string> Problem17_LetterCombination(string num)
        {

            List<string> ans = new List<string>();
            string op = string.Empty;
            List<string> key = new List<string>() {"","", "abc","def","ghi","jkl","mno","pqrs","tuv","wxyz" };
            Sovle(num, 0, op, ans, key);
            return ans;
        }
    }
}
