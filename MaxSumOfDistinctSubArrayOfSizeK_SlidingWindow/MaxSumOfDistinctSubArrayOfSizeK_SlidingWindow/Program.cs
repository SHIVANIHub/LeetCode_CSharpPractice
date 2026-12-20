using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MaxSumOfDistinctSubArrayOfSizeK_SlidingWindow
{
    internal class Program
    {
        public static T[] RemoveDuplicates<T>(T[] nums) 
        {
            HashSet<T> set = new HashSet<T>(nums);
            T[] result = new T[set.Count];
            set.CopyTo(result);
            return result;
        }
        static void Main(string[] args)
        {
            int[] nums = { 1, 5, 4, 2, 9, 9, 9 };   //Output: 15  ----> [4,2,9]
            int k = 3;

            int[] distinct = RemoveDuplicates(nums);
            /////////Console.WriteLine(distinct);
            Console.WriteLine(String.Join(",", distinct));

            int left = 0, right = 0, sum = 0, maxSum = 0;
            while (right < distinct.Length) 
            {
                sum = sum + distinct[right];
                if (right - left + 1 < k)
                {
                    right++;
                }
                else if (right - left + 1 == k) 
                {
                    maxSum = Math.Max(maxSum, sum);
                    right++;
                    sum = sum - distinct[left];
                    left++;
                }
            }

            Console.WriteLine(maxSum);

            Console.ReadLine();
        }
    }
}





/*
 * Example 1:

Input: nums = [1,5,4,2,9,9,9], k = 3
Output: 15
Explanation: The subarrays of nums with length 3 are:
- [1,5,4] which meets the requirements and has a sum of 10.
- [5,4,2] which meets the requirements and has a sum of 11.
- [4,2,9] which meets the requirements and has a sum of 15.
- [2,9,9] which does not meet the requirements because the element 9 is repeated.
- [9,9,9] which does not meet the requirements because the element 9 is repeated.
We return 15 because it is the maximum subarray sum of all the subarrays that meet the conditions



Example 2:

Input: nums = [4,4,4], k = 3
Output: 0
Explanation: The subarrays of nums with length 3 are:
- [4,4,4] which does not meet the requirements because the element 4 is repeated.
We return 0 because no subarrays meet the conditions.

*/


/*
//this fails as am using HashSet while doesnt contain duplicates

Wrong Answer
73 / 93 testcases passed

Input
nums = [3,5,3,4]
k = 2

Output
9

Expected
8
*/