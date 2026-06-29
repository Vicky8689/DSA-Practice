using dSApracticeuestions.L34_Recursion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.L37_SubsetAndSubSequence
{
    public class SubSetAndSequence
    {

        public static int[][] GiveAllSubSets(int[] arr)
        {
            int n = L34.aToPoewerB(2, arr.Length);
            int[][] ans = new int[n][];
            for (int i = 0; i < n; i++) {
                List<int> temp = new List<int>();
                for (int j = 0;j<arr.Length;j++)
                {
                    if ((i & (1<<j))!=0)
                    {
                        temp.Add(arr[j]);
                    }
                }
                ans[i] = temp.ToArray(); 
            }
            return ans;

        }

        public static List<List<int>> GiveAllSubSetsRecursive(int[] arr)
        {
            List<List<int>> ans = new List<List<int>>();
            List<int> output = new List<int>();
            GiveAllSubSetsRecursive(arr, output, 0, ans);
            return ans;
        }

        public static void GiveAllSubSetsRecursive(int[] arr,List<int> output,int index, List<List<int>> ans)
        {
            // Base case
            if (index >= arr.Length)
            {
                ans.Add(new List<int>(output));  
                return;
            }

            // Exclude
            GiveAllSubSetsRecursive(arr, output, index + 1, ans);

            // Include
            output.Add(arr[index]);
            GiveAllSubSetsRecursive(arr, output, index + 1, ans);

            //// 🔥 Backtrack
            output.RemoveAt(output.Count - 1);
        }



        public static List<string> GiveAllSecquencesRecursive(string str)
        {
            List<string> ans = new List<string>();
            string output = string.Empty;
            GiveAllSecquencesRecursive(str, output, 0, ans);
            return ans;
        }
        public static void GiveAllSecquencesRecursive(string? str ,string op , int i , List<string> ans  )
        {
            if (i>=str?.Length)
            {
                ans.Add(op);
                return;
            }
            //exclude
            GiveAllSecquencesRecursive(str,op,i+1,ans);
            //include
            op = op + str[i];
            GiveAllSecquencesRecursive(str,op,i+1,ans);

            //back tracking
            op=op.Substring(0,op.Length-1);


        }

    }
}
