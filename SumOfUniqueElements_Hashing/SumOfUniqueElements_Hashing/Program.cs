using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SumOfUniqueElements_Hashing
{
    class Program
    {
        /*
         * You are given an integer array nums. The unique elements of an array are the elements that appear exactly once in the array.
            Return the sum of all the unique elements of nums.
        Input: nums = [1, 2, 3, 2]
        Output: 4
        Explanation: The unique elements are[1, 3], and the sum is 4.

        Input: nums = [1, 1, 1, 1, 1]
        Output: 0
        */
        static int UniqueElementsSum(int[] arr)
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();
            int sum = 0;

            for(int i = 0; i < arr.Length; i++)
            {
                if (dict.ContainsKey(arr[i]))
                    dict[arr[i]]++;
                else
                    dict[arr[i]] = 1;
            }

            foreach(var item in dict)
            {
                if (item.Value >= 2)
                    continue;
                else
                    sum += item.Key;
            }
            return sum;
        }
        static void Main(string[] args)
        {
            int[] arr = { 1, 1, 1, 1, 1 }; //{ 1, 2, 3, 2 };

            Console.WriteLine($"Sum of unique elements in an array: {UniqueElementsSum(arr)}");

            Console.ReadLine();
        }
    }
}
