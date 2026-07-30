using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.NewSeries_Java_
{
    public class L_65_JumpGame
    {
        public static bool CanIReachToGoal(int[] nums)
        {
            int goal = nums.Length - 1;
            for (int i = nums.Length-2; i >=0; i--) 
            {
                if (nums[i]+i>= goal)
                {
                    goal = i;
                }
            }
            Printer.PrinArray(nums);
            Console.WriteLine($"{goal == 0}");
            return goal == 0;

        }
    }
}
