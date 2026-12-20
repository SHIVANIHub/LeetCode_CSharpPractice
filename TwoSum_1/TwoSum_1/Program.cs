using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwoSum_1
{
    internal class Program
    {
        //nums = [2,7,11,15], target = 9
        //nums = [3,2,4], target = 6
        //nums = [3,3], target = 6
        //nums = [2, 11, 7, 15], target = 9
        public static int[] TwoSum(int[] nums, int target)
        {
            //Using Dictionary
            Dictionary<int, int> dict = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                //if(nums[i] <= target)
                //{
                    if (dict.ContainsKey(target - nums[i]))
                    {
                        Console.WriteLine($"[{dict[target - nums[i]]}, {i}]");
                        return new int[] { dict[target - nums[i]], i };
                    }
                    
                    dict.TryAdd(nums[i], i);
                //}  
            }

            return new int[]{};
        }
        static void Main(string[] args)
        {
            int[] nums = { 1, 1, 1, 1, 1, 4, 1, 1, 1, 1, 1, 7, 1, 1, 1, 1, 1 };

            var output = TwoSum(nums, 11);
            Console.WriteLine($"The output: {output}");
        }
    }
}



/*
 * 
 * Example 1:

Input: nums = [2,7,11,15], target = 9
Output: [0,1]
Explanation: Because nums[0] + nums[1] == 9, we return [0, 1].
Example 2:

Input: nums = [3,2,4], target = 6
Output: [1,2]
Example 3:

Input: nums = [3,3], target = 6
Output: [0,1]
 

Constraints:

2 <= nums.length <= 104
-109 <= nums[i] <= 109
-109 <= target <= 109
Only one valid answer exists.
 

Follow-up: Can you come up with an algorithm that is less than O(n2) time complexity?

*/