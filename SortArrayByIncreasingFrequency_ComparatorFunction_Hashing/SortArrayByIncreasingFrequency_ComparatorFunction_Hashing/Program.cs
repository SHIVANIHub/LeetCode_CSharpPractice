using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortArrayByIncreasingFrequency_ComparatorFunction_Hashing
{
    class Program
    {
        static int[] FrequencySort(int[] nums)
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();

            // Step 1: Count the frequency of each element
            foreach (int item in nums)
            {
                if (dict.ContainsKey(item))
                    dict[item]++;
                else
                    dict[item] = 1;
            }

            // Step 2: Sort the array using a custom Comparator function
            Array.Sort(nums, (x, y) =>
                            {
                                int freqX = dict[x];
                                int freqY = dict[y];

                                if (freqX == freqY)
                                    ///return x.CompareTo(y); // Sort by value if frequencies are the same -- in ascending order
                                    return y.CompareTo(x);  ////Sort in descending order of value, if multiple values have the same frequency.
                                else
                                    return freqX.CompareTo(freqY);  //// Sort by frequency
                            });

            return nums;
        }
        static void Main(string[] args)
        {
            int[] nums = { -1, 1, -6, 4, 5, -6, 1, 4, 1 };  //{ 2, 3, 1, 3, 2 }; //{ 1, 1, 2, 2, 2, 3 };
            int[] sorted = FrequencySort(nums);

            Console.WriteLine($"The sorted array by increasing frequency: ");

            foreach (int item in sorted)
            {
                Console.Write(item + " ");
            }

            Console.ReadLine();
        }
    }
}


/*
 * Example 1:

Input: nums = [1,1,2,2,2,3]
Output: [3,1,1,2,2,2]
Explanation: '3' has a frequency of 1, '1' has a frequency of 2, and '2' has a frequency of 3.
Example 2:

Input: nums = [2,3,1,3,2]
Output: [1,3,3,2,2]
Explanation: '2' and '3' both have a frequency of 2, so they are sorted in decreasing order.
Example 3:

Input: nums = [-1,1,-6,4,5,-6,1,4,1]
Output: [5,-1,4,4,-6,-6,1,1,1]
 



Constraints:

1 <= nums.length <= 100
-100 <= nums[i] <= 100
*/
