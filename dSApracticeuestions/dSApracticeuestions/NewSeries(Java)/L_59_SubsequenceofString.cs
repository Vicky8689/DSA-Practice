using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_59_SubsequenceOfString
    {
        public static List<string> AllSubSequence(string str)
        {
            var ans = new List<string>();
            Solve(str, 0, "", ans);
            Printer.PrinArray(ans.ToArray());
            return ans;
        }

        public static List<string> Solve(string str ,int index ,string word , List<string> ans )
        {
            //base case 
            if (str.Length<=index)
            {
                if (word.Length>0)
                {
                    ans.Add(word);
                }
                
                return ans;

            }
            //include call
            Solve(str, index + 1, word + str[index],ans);
            //exclude call
            Solve(str, index + 1, word , ans);

            return ans;
        }


    }
}
