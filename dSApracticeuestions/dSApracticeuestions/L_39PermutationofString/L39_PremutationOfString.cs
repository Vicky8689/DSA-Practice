using System.Text;

namespace dSApracticeuestions.L_39PermutationofString
{
    public class L39_PremutationOfString
    {
        public static string SwapString(string str , int s , int e )
        {
            int stringLength = str.Length;
            //if (stringLength >= s || stringLength >= e || s < 0 || e < 0)
            //{
            //    return str;
            //}
            char firstValue = str[s];
            StringBuilder stringBuilder = new StringBuilder(str);
            stringBuilder.Insert(s, str[e]);
            stringBuilder.Remove(s + 1, 1);
            stringBuilder.Insert(e, firstValue);
            stringBuilder.Remove(e + 1, 1);
            return stringBuilder?.ToString() ?? string.Empty;                  
        }
        public static void solove(string str, string op, List<string> ans, int i)
        {

            

            if (i >= op.Length)
            {

                ans.Add(op);
                return;
            } 
            for (int p = i; p < op.Length; p++)
            {

                op = SwapString(op,  i, p);
                Console.WriteLine(op);
                solove(str, op, ans, i + 1);
            }

        }


        public static void Print1ToN( int n)
        {
            if (n<=0)
            {
                return; 
            }
            //Console.WriteLine(n);
            Print1ToN(n - 1);
            Console.WriteLine(n);
        }

        public static int  Factorial(int n)
        {
            if (n <= 1)
            {
                return 1;
            }
            Console.WriteLine(n);

            return n * Factorial(n-1);
            Console.WriteLine(n);
        }

        public static int SumofN(int n)
        {
            if (n == 0)
            {
                return 0;
            }
            return n + SumofN(n-1);  
        }
        public static int Power(int b , int p)
        {
            if (p==0)
            {
                return 1;
            }
            return b*Power(b,p-1);
        }
        public static string ReverseString(string str ,int i  )
        {
            if (i>=str.Length-1)
            {
                return str[i].ToString();
            }
            Console.WriteLine(str[i]);
            return   ReverseString(str,i+1 )+ str[i];
        }
        public static int ReverseNo(int n , int ans)
        {
           
            if (n <=0){ return ans; } 

            int dig = n % 10;
            ans = (ans * 10) + dig;
               
            return ReverseNo(n/10,ans);
        }
       
        public static void Subsets(List<int> inp ,List<int> op , int i , List<List<int>> ans )
        {
            if (i>=inp.Count)
            {
                ans.Add( new List<int>(op));
                return;
            }
            //exclude
            Subsets(inp, op, i + 1, ans);
            //include 
            op.Add(inp[i]);
            Subsets(inp,op,i+1,ans);
            op.RemoveRange(op.Count-1,1);



        }



        public static List<string> GetPremutatuonOString(string str)
        {
             List<string> ans = new List<string>();
            int count = 0;
            //for (int p = 0; p < str.Length; p++)
            //{
                solove(str, str, ans,0);
                count++;
            //}

            return ans;

        }

    }
}
