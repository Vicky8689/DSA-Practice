using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_52_StringProbalam
    {
        public static string RemoveOccurenceofSubString(string str,string part )
        {
         
            StringBuilder sb = new StringBuilder(str);
            int s = 0;
          //  int e = part.Length - 1;
            while (s+part.Length<=sb.Length) {

                int i = s;
                //int j = 0;
                bool isbreak = false;
                for (int j = 0;j<part.Length;j++)
                {
                    
                    if (i >= sb.Length  || part[j] != sb[i] )
                    {
                        isbreak = true;
                        break;
                    }
                    else
                    {
                        i++;
                    }
                }
                if (isbreak)
                {
                    s++;
                   
                }
                else
                {
                    sb.Remove(s,part.Length);
                    s=Math.Max(0,s-part.Length-1);
                 
                }


            }
            Console.WriteLine($"The string is {sb.ToString()}");
            return sb.ToString();
        }
    }
}
