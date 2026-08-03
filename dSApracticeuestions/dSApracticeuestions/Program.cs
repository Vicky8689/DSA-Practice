



using dSApracticeuestions;
using dSApracticeuestions.ArrayQ;
using dSApracticeuestions.L_38PhoneKeyPad_Recursion_;
using dSApracticeuestions.L_39PermutationofString;
using dSApracticeuestions.L_44LinkedList;
using dSApracticeuestions.L34_Recursion;
using dSApracticeuestions.L37_SubsetAndSubSequence;
using dSApracticeuestions.NewSeries_Java;
using dSApracticeuestions.NewSeries_Java_;
using System.Security.Cryptography;
using System.Text;

namespace dsaPrctive
{

    public class Program
    {
      
        static void Main(string[] arg)
        {





            #region practice qustions 
            //  PracticeClass.RunPractice();

            #endregion



            #region Basics of string or array
            //Console.WriteLine(L34.reversStringRecursive("vicky"));
            //Console.WriteLine(L34.isPalindrome("abcaba",0,5));
            //Console.WriteLine(L34.aToPoewerB(2,9));
            //Console.WriteLine(L34.aToPoewerByItrative(2,9));
            //int[] arr = { 11, 22, 3, 4, 2, 6, 0, 8, 9 };
            //Printer.PrinArray(arr);
            //L34.bubbleSortRecursive(ref arr, arr.Length);
            //Printer.PrinArray(arr);
            //int[] farr = { 1,5 };
            //int[] sarr = {2,9};
            //int[] mergeArray  = sotredArray.MergeTwoSortedArrey(farr,sarr);
            //Printer.PrinArray(mergeArray);
            #endregion
            ////L37

            #region Lecture 37 set and subsets and sub sequence
            //Console.WriteLine("=====================================SubSet And Sequence================================================================");
            //int[] subSetArr = { 1,2,3};
            ////int[][] AllSubSets = SubSetAndSequence.GiveAllSubSets(subSetArr);
            //List<List<int>> AllSubSets = SubSetAndSequence.GiveAllSubSetsRecursive(subSetArr);


            //foreach (var i in AllSubSets)
            //{
            //    Printer.PrinArray(i.ToArray());

            //}
            //Console.WriteLine("=====================================subsequenc of string================================================================");
            //List<string> subsqeuences = SubSetAndSequence.GiveAllSecquencesRecursive("abc");
            //Console.Write("[");
            //foreach (var i in subsqeuences)
            //{
            //    Console.Write(i+",");

            //}
            //Console.Write("]");


            #endregion

            #region L38 Phone keypad 
            Console.WriteLine("=====================================L38 Phone keypad Problem================================================================");

            var PphoneKeyPadData = L_38_PhoneKeyPad.Problem17_LetterCombination("23");
            Console.Write("[");
            foreach (var i in PphoneKeyPadData)
            {
                Console.Write(i + ",");

            }
            Console.Write("]");
            Console.WriteLine("");
            #endregion


            #region L39 PremutationOfString
            Console.WriteLine("=====================================L39 PremutationOfString Problem================================================================");

            var PremutationData = L39_PremutationOfString.GetPremutatuonOString("abc");
            Console.Write("[");
            foreach (var i in PremutationData)
            {
                Console.Write(i + ",");

            }
            Console.Write("]");
            Console.WriteLine("");
            #endregion


            //   L39_PremutationOfString.Print1ToN(10);
            // Console.WriteLine($"Factorial of 10 is {L39_PremutationOfString.Factorial(10)}");  
            // Console.WriteLine($"SumofN of 10 is {L39_PremutationOfString.SumofN(10)}");  
            // Console.WriteLine($"SumofN of 2^3 is {L39_PremutationOfString.Power(2,3)}");  
            //   Console.WriteLine($"ReverseString of abcde is {L39_PremutationOfString.ReverseString("abcde",0)}");  
            // Console.WriteLine($"ReverseNo of 123 is {L39_PremutationOfString.ReverseNo(123,0)}");
            //var ans = new  List<List<int>>();
            //L39_PremutationOfString.Subsets(new List<int>(){1,2,3},new List<int>(),0, ans);
            //foreach (var i in ans)
            //{
            //    Printer.PrinArray(i.ToArray());

            //}

            Console.WriteLine("----------------------Linked List-------------------------");

            MyLinkedList ll = new MyLinkedList(2);
           
            ll.AddAtEnd(4);
            ll.AddAtEnd(5);
            ll.AddAtEnd(6);
            ll.AddAtEnd(7);
            ll.AddAtEnd(8);
            ll.AddAtEnd(9);
            ll.AddAtEnd(10);
            ll.AddAtStart(1);
            
          //  ll.PrintLinkedList();
            ll.InsertAt(3,3);
           // ll.PrintLinkedList();
            Console.WriteLine($"Head :-{ll.Head.data}  and Tell:-{ll.Last.data}");
        //   ll.ReverseRecurSive();
          //  ll.PrintLinkedList();
           Console.WriteLine($"Reversed Head :-{ll.Head.data}  and Tell:-{ll.Last.data}");
            //l45
            Console.WriteLine("Length of list "+ll.Length); 
            Console.WriteLine("Middle of list " + ll.Middle); 
            Console.WriteLine("GetMiddle of list " + ll.GetMiddle().data); 
            Console.WriteLine("GetMiddleRecusive of list " + ll.GetMiddleRecusive().data);
            ll.PrintLinkedList();
           ll.Head= ll.ReverseKthList(ll.Head,3);

            ll.PrintLinkedList();

            // Console.WriteLine($"Reversed Head :-{ll.Head.data}  and Tell:-{ll.Last.data}");


            Console.WriteLine("---------------------- Stack -------------------------");

            Stack<int> s= new Stack<int>();
            s.Push(1);
            s.Push(2);
            s.Push(3);
            s.Push(4);
            s.Pop();
            s.Pop();
            s.Pop();
          //  s.Pop();
            Console.WriteLine(s.Peek());
            Console.WriteLine(s.Count==0);



            #region New Start 150 days 
            Console.WriteLine("---------------------- New series JAVA----------------------");
            Console.WriteLine("---------------------- Missing element of an array of duplicate -arr 1-->N(inclusive) ----------------------");
            L_31_MissingElement.MissingElementOfArray(5);

            Console.WriteLine("---------------------- MaximumSubArray (Kadans Algo )----------------------");
            L_32_kedens.MaximumSubArray([-2,1,-3,4,-1,2,1,-5,4]);// donot cary -ve number and updat sum

            Console.WriteLine("---------------------- 2D Array printing the sum of each row----------------------");

            L_33_2DArray.SumOfEachRow([[1, 2, 3], [4, 5, 6], [7,8,9]]);
            L_33_2DArray.PrintWave([[1, 2, 3], [4, 5, 6], [7,8,9]]);
            L_33_2DArray.TansposeofMatrix([[1, 2, 3], [4, 5, 6]]);

            Console.WriteLine("---------------------- 2D Array Rotate Matrix----------------------");
            L_34_2DArray_Part2.Rotateto90ofMatrix([[1, 2, 3], [4, 5, 6], [7, 8, 9]]);

            Console.WriteLine("---------------------- 2D Array Spirel Printing of matrix ----------------------");
            //L_34_2DArray_Part2.SpirelPrintofMatrix([[1, 2, 3], [4, 5, 6], [7, 8, 9]]);
            L_34_2DArray_Part2.SpirelPrintofMatrix([[1, 2, 3]]);

            Console.WriteLine("---------------------- Sorting Algorithems  ----------------------");


            L_35_sortingAlgoRithems.selectionSort([2,13,5,0,1,-1,35,1,75,4,3]);
            L_35_sortingAlgoRithems.BubbleSort([2,13,5,0,1,-1,35,1,75,4,3]);
            L_35_sortingAlgoRithems.InsertionSort([2,13,5,0,1,35,1,75,4,3, -1]);

            Console.WriteLine("---------------------- Binary Search ----------------------");
            L_36_BinarySearch.BinarySearchInArray([1,2,3,4,5,6,7,8,9],9);



            Console.WriteLine("---------------------- Binary Search Upper and Lower Bound ----------------------");
            L_37_BinarySearch_UpLB.FindLowerBound([10,20,30,30,30,30,40,55,60],32);
            L_37_BinarySearch_UpLB.FindUpperBound([10,20,30, 30,30,30,40,55,60],32);
            Console.WriteLine("---------------------- Binary Search Peak of mountain ----------------------");
            L_38_PeakOfMountain.FindPeakOfMountain([1,1, 3, 5,8,9, 4, 2]);
            Console.WriteLine("---------------------- Search in Rotated Array ----------------------");
           
            L_39_RotetedSortedArray.PivotElementInArray([50,60,70,90,5,10,20,30,40]); //compar with end is orefrabee
            L_39_RotetedSortedArray.SearchInSortedRotedArray([50,60,70,90,5,10,20,30,40],5); //step1: find pivot step2: then B search on l or r array accroding to target 

            Console.WriteLine("-------------------------BinarySearch On Answer  Pattern-----------------------------------");
            L_40_BinarySearchOnAnswerPattern.Sqrt(56); //is posibel function then staor search space 

            Console.WriteLine("------------------------- BookAllocation Min Max Pattern-----------------------------------");
            L_41_BookAllocation.AcclocateBookMinMax([10,20,30,40],2);
            Console.WriteLine("------------------------- Paint Wall Min Max Pattern-----------------------------------");
            L_42_PaintersPartition.PaintheWall([5,10,30,20,15],3);

            Console.WriteLine("------------------------- Aggresive Cow  Min Max Pattern-----------------------------------");
            //Can I place k cows such that every pair of adjacent cows has at least mid distance?
            L_43_AggressiveCow.MinDistanceBTCows([4,2,1,8,9],3); //is mid is minDistance check 
            Console.WriteLine("------------------------- EKO SPOJ Min Max Pattern-----------------------------------");
            L_44_EKO_Tree.saveTree([4, 42 ,40 ,26 ,46], 20);

            Console.WriteLine("------------------------- Make Paratha Min Max Pattern-----------------------------------");
            L_45_Paratha.minimumTimeToCookParatha([1,2,3,4],4,10);

            Console.WriteLine("------------------------- Nearly sorted array -----------------------------------");
            L_46_SearchInNearlySorted.SearchinNearlySortedArray([1,2,3,5,4,6,8,7,9] , 7);

            Console.WriteLine("------------------------- Nonduplicateelement in sorted array -----------------------------------");
            L_47_SingleNonDuplicateElement.findNonDuplicateElement([5, 5, 10, 2, 2, 3, 3, 4, 4, 9, 9]);

            Console.WriteLine("------------------------- search in unbounded sorted array  -----------------------------------");
            L_50_UnboundedSortedarray.Search(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 },7);

            Console.WriteLine("------------------------- Reverse String -----------------------------------");
            L_51_ReverseSantance.ReverseSentsance("The  sky is blue ");
            L_51_ReverseSantance.getMostOccrenceCharin("😀😀😀😁😁");
            L_51_ReverseSantance.getMostOccrenceCharM2("testsample");
            //L_52_StringProbalam.RemoveOccurenceofSubString("daabcbaabcbc","abc");
            L_52_StringProbalam.RemoveOccurenceofSubString("ccctltctlltlb", "ctl"); //also we can use removal of suffix
            L_52_StringProbalam.isPermutationPresent("ccctltctlltlb", "ctl");
            //  L_52_StringProbalam.IsValidString("{b}[a] [{(z)}] ");
            L_52_StringProbalam.IsValidString("");                          // True
            Console.WriteLine("------------------------- Compress  String -----------------------------------");
            L_53_StringProbalam.CompresString(['a','a','b','b','b','c','d','d']);


            L_54_Recursoin_D1.PrintNumbern1(10);
           L_54_Recursoin_D1.PrintNumber1N(10);
            L_54_Recursoin_D1.SumOfFirstN(10);
            // Console.WriteLine(L_54_Recursoin_D1.SumOfFirstN(10));
            //Console.WriteLine(L_54_Recursoin_D1.FactorialOfN(5));
            //  L_54_Recursoin_D1.FibonacciSeries(10);
            int[] arr1 = {1,2,3,4,5,6,7,8,9,10 }; 
            L_54_Recursoin_D1.ReverseArray( arr1 ,0,arr1.Length-1);
            Printer.PrinArray(arr1);
           var tp = L_54_Recursoin_D1.ArrayMinMax([2, 3, 1, 7, 30, 2, 10, 4]);
            Console.WriteLine($"the min is {tp.min} and max {tp.max}");
            Console.WriteLine(L_54_Recursoin_D1.BinarySearch([2], 0, 1, 0));
            Console.WriteLine(L_54_Recursoin_D1.OccuranceOfTarget([2,3,1,2,3,2,6,2], 0,3));
            Console.WriteLine(L_54_Recursoin_D1.printDigit(123));
            L_54_Recursoin_D1.printDigit(123);
            Console.WriteLine("===============climbing stairs====================");
            L_56_Recursoin.ClimbingStairs(4);
            Console.WriteLine("===============Subsequence of string ====================");
            L_59_SubsequenceOfString.AllSubSequence("abc");

            L_60_HouseRobber.MaxRobberAmount([1,2,3,1]);
            L_61_CoinchangeII.WayToCreatCoin(5, new int[] { 1, 2, 5 });
            Console.WriteLine("===============JumpGame PetrolPump ====================");

            L_65_JumpGame.CanIReachToGoal([2, 3, 1, 1, 4]);      // True
            L_53_StringProbalam.LongetUniqueSubSequence("abcabcbb");   // 3 -> "abc"
            L_70_PermutationOfString.GetAllPerMututation("abc");
            L_35_sortingAlgoRithems.QuickSort([2,3,41,2,40,7]);
            #endregion

        }

    }





}











