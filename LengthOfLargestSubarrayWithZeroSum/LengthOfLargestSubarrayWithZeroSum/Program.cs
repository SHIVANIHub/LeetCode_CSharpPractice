using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LengthOfLargestSubarrayWithZeroSum
{
    internal class Program
    {
        /*
        Given an array arr[] of length N, find the length of the longest sub-array with a sum equal to 0.
        Input: arr[] = {15, -2, 2, -8, 1, 7, 10, 23}
        Output: 5
        Explanation: The longest sub-array with elements summing up-to 0 is {-2, 2, -8, 1, 7}

        Input: arr[] = {1, 2, 3}
        Output: 0
        Explanation: There is no subarray with 0 sum
        */
        static int MaxLengthSubarrayZeroSum(int[] array)
        {
            Dictionary<int, int> sumMap = new Dictionary<int, int>();
            int cumulativeSum = 0, maxLength = 0;

            for (int i = 0; i < array.Length; i++)
            {
                cumulativeSum += array[i];
                if (cumulativeSum == 0)
                {
                    maxLength = i + 1;
                } 
                else
                {
                    if (sumMap.ContainsKey(cumulativeSum))
                    {
                        maxLength = Math.Max(maxLength, i - sumMap[cumulativeSum]);
                    }
                    else 
                    { 
                        sumMap[cumulativeSum] = i;
                    }
                }
            }
            return maxLength;
        }
        static void Main(string[] args)
        {
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine());

            int[] array = new int[size];
            Console.WriteLine("\n\nEnter elements of array: ");
            for(int i = 0; i < size; i++)
            {
                Console.Write($"Element[{i}]: ");
                array[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n\nThe elements of array are: ");
            Console.Write("[ ");
            foreach(int element in array) 
            { 
                Console.Write($"{element} ");
            }
            Console.Write("]");

            Console.WriteLine($"\n\nThe length of largest subarray with Zero sum: {MaxLengthSubarrayZeroSum(array)}");

            Console.ReadLine();
        }
    }
}


/*
 * 
 * Explanation:
Initialize Dictionary and Variables: Use a dictionary (sumMap) to store the cumulative sum and its corresponding index. Initialize maxLength to 0 and cumulativeSum to 0.
Iterate Through Array: Loop through each element in the array.

Update Cumulative Sum: Add the current element to the cumulative sum.

Check for Zero Sum: If the cumulative sum is 0, update maxLength to the current index + 1.

Check for Existing Cumulative Sum: If the cumulative sum already exists in the dictionary, calculate the length of the subarray and update maxLength if it's larger.

Store Cumulative Sum: If the cumulative sum doesn't exist in the dictionary, store it with the current index.

Return Maximum Length: Return the length of the largest subarray with a sum of 0.

This approach ensures that we efficiently find the length of the largest subarray with a sum of 0 using a single pass through the array and a hash map to track the cumulative sums.


why this ?

if (sumMap.ContainsKey(cumulativeSum))
                {
                    maxLength = Math.Max(maxLength, i - sumMap[cumulativeSum]);
                }

Explanation:
Check if Cumulative Sum Exists in Dictionary:

sumMap.ContainsKey(cumulativeSum): This checks if the current cumulative sum has been seen before. The dictionary sumMap stores cumulative sums as keys and their corresponding indices as values.
Calculate Subarray Length:

If the cumulative sum has been seen before, it means there is a subarray with a sum of 0 between the previous occurrence of this cumulative sum and the current index i.
i - sumMap[cumulativeSum]: This calculates the length of the subarray with a sum of 0. The difference between the current index i and the index stored in sumMap[cumulativeSum] gives the length of the subarray.
Update Maximum Length:

maxLength = Math.Max(maxLength, i - sumMap[cumulativeSum]): This updates maxLength to be the maximum of the current maxLength and the length of the newly found subarray with a sum of 0.
Why This Works:
Cumulative Sum Concept: The cumulative sum up to a certain index represents the sum of all elements from the start of the array to that index. If the same cumulative sum appears again at a later index, it means the elements between these two indices sum to 0.
Efficient Tracking: By storing the first occurrence of each cumulative sum in the dictionary, we can efficiently find and calculate the length of subarrays with a sum of 0.
Example:
For the array {15, -2, 2, -8, 1, 7, 10, 23}:

When the cumulative sum 15 is seen again at index 5, it indicates that the subarray from index 1 to 5 has a sum of 0.
The length of this subarray is 5 - 0 = 5.
This approach ensures that we find the longest subarray with a sum of 0 in an efficient manner.

*/