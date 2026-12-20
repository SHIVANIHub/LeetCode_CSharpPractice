using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PermutationsOfArray_UsingRecursion_Backtracking
{
    internal class Program
    {
        //Global List to store all permutations of a Array
        static List<List<int>> result;

        static List<List<int>> Permute(int[] nums) 
        {
            result = new List<List<int>>();
            Helper(nums, new List<int>());
            return result;
        }

        static void Helper(int[] arr, List<int> used) 
        {
            if(used.Count == arr.Length)
            {
                result.Add(new List<int>(used));
                return;
            }

            for (int i = 0; i < arr.Length; i++) 
            {
                if (!used.Contains(arr[i]))
                {
                    used.Add(arr[i]);
                    Helper(arr, used);
                    used.RemoveAt(used.Count - 1);
                }
            }
        }
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3 };

            Permute(nums);

            foreach(var item in result)
            {
                Console.WriteLine(item);
            }
        }
    }
}
