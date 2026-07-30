using System;
using System.Collections;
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

        public static bool isPermutationPresent(string str ,string part)
        {
            //setp 1 :store frequency for of part  
            Dictionary<char,int> dict = new Dictionary<char,int>();
            foreach (char c in part)
            {
                if (dict.ContainsKey(c))
                {
                    dict[c]++;
                }
                else
                {
                    dict.Add(c, 1);
                }
            }

            int start = 0;
            //step 2 start window
            while (start<=str.Length-part.Length)
            {
                //int i = start;
                //step 3 store frequency of new window
                Dictionary<char, int> newdict = new Dictionary<char, int>();
                for (int i =0;i<part.Length;i++)
                {
                    if (newdict.ContainsKey(str[start+i]))
                    {
                        newdict[str[start+i]]++;
                    }
                    else
                    {

                        newdict.Add(str[start + i],1);
                    }
                }
              
                if (dict.Count != newdict.Count)
                {
                    start++;
                    continue;
                }
                bool Equal = true;
                foreach (var d in dict)
                {
                    if (!newdict.TryGetValue(d.Key,out int value) && value != d.Value)
                    {
                        Equal = false;
                        break;
                    }
                }
                if (Equal)
                {
                    Console.WriteLine("Permutation found");
                    return true;
                }
                start++;

            }

            Console.WriteLine("Permutation Not found");
            return false;
        }


        public static bool isValidString(string str)
        {
            Dictionary<char,char> dict = new Dictionary<char, char>() 
            {
               { '{','}'},
               { '(',')'},
               { '[',']'},
            };
            List<char> li = new List<char>();

            foreach (char c in str) 
            {
                if (dict.ContainsKey(c) || dict.ContainsValue(c))
                {
                    li.Add(c);
                }
            }
            var dictList = new Dictionary<List<char>, int>()
            {
               {[ '{','}'],0},
               { ['(',')'],0},
               { ['[',']'],0},
            };

            foreach (char i in li)
            {
                var currentPair = dictList.FirstOrDefault(x=>x.Key.Contains(i));

              //  Console.WriteLine(currentPair.Key);
                //var keyli = curentkey.;
                if (currentPair.Key[0]==i) 
                {
                    dictList[currentPair.Key]++;
                    //currentPair.Key[0]++;
                }
                else
                {
                    dictList[currentPair.Key]--;
                }
                if (dictList[currentPair.Key] < 0)
                {
                    Console.WriteLine($"{str} is Not Valid String");
                    return false;
                }

            }
            foreach (var d in dictList)
            {
                if (d.Value>0 )
                {
                    Console.WriteLine($"{str} is Not Valid String");
                    return false;
                }
            }

            //{}[] [{()}]  
            ///   is

            Console.WriteLine($"{str} is Valid String");
            return true;

        }


        public static bool IsValidString(string str)
        {
            Dictionary<char, char> pairs = new Dictionary<char, char>
            {
                { ')', '(' },
                { '}', '{' },
                { ']', '[' }
            };

            Stack<char> stack = new Stack<char>();

            foreach (char c in str)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else if (pairs.ContainsKey(c))
                {
                    if (stack.Count == 0 || stack.Pop() != pairs[c])
                    {
                        Console.WriteLine($"{str} is Not Valid String");
                        return false;
                    }
                }
            }

            bool valid = stack.Count == 0;

            Console.WriteLine($"{str} is {(valid ? "Valid" : "Not Valid")} String");
            return valid;
        }



    }
}
