using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_70_PermutationOfString
    {
        public static List<string> GetAllPerMututation(string s)
        {
            List<string> ans = new List<string>();
            Solve(s, "", ans);
            return ans;
        }
        public static void Solve(string str , string op , List<string> ans )
        {
            if (0== str.Length)
            {
                ans.Add(op);
                return;
            }

            for (int i = 0; i<str.Length;i++)
            {
                char cur = str[i];
                string temp = str;
               // str = str.Substring(0,i)+ str.Substring(i+1);
                Solve(str.Substring(0, i) + str.Substring(i + 1), op + cur, ans);
              //  str = temp;
            }

            return;
        }
    }
}
