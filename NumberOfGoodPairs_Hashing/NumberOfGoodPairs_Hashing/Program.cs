using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberOfGoodPairs_Hashing
{
    class Program
    {
        static int CountGoodPairs(int[] arr)
        {
            /*
             *  Input 1: nums = [1,2,3,1,1,3]
                Output 1: 4
                Explanation 1: There are 4 good pairs (0,3), (0,4), (3,4), (2,5) 0-indexed.
            */

            /*
            //Approach1: Bruteforce -- without using Dictionary
            int pairs = 0;
            for(int i = 0; i < arr.Length - 1; i++)
            {
                for(int j = i + 1; j < arr.Length; j++)
                {
                    if (i < j && arr[i] == arr[j])
                        pairs++;
                }
            }
            return pairs;
            */


            //Approach2: using Dictionary
            Dictionary<int, int> dict = new Dictionary<int, int>();
            int pairs = 0;

            //For each element, if it already exists in the dictionary, the number of good pairs is incremented by the current count of that element.
            //Then, the count of that element is incremented.
            for (int i = 0; i < arr.Length; i++)
            {
                if (dict.ContainsKey(arr[i]))
                {
                    pairs = pairs + dict[arr[i]];
                    dict[arr[i]]++;
                }
                else
                    dict[arr[i]] = 1; //or  dict.Add(arr[i], 1);
            }
            return pairs;

        }
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 1, 1, 3 };

            Console.WriteLine($"The number of good pairs: {CountGoodPairs(arr)}");

            Console.ReadLine();
        }
    }
}


/*
 * Example:
For the array { 1, 2, 3, 1, 1, 3 }:

When processing the first 1, the dictionary becomes { 1: 1 }.
When processing the second 1, the dictionary becomes { 1: 2 } and pairs become 1.
When processing the third 1, the dictionary becomes { 1: 3 } and pairs become 3.
When processing the first 3, the dictionary becomes { 1: 3, 3: 1 }.
When processing the second 3, the dictionary becomes { 1: 3, 3: 2 } and pairs become 4.
Total good pairs = 4.
*/
