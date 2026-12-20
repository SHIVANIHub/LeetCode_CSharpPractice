using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinarySearch
{
    internal class Program
    {
        public static int BinarySearching(int[] array, int target)
        {
            int left = 0, right = array.Length - 1;

            while (left <= right) 
            {
                int mid = (left + right) / 2;

                if (array[mid] == target)
                {
                    return mid;
                }
                else if (array[mid] < target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return -1;
        }
        static void Main(string[] args)
        {
            int[] numbers = { 10, 17, 25, 35, 52, 55, 62, 77, 90, 95 };
            int target = 62;

            int index = BinarySearching(numbers, target);

            if(index != -1)
            {
                Console.WriteLine($"The target value {target} is found at the index {index}");
            }
            else
            {
                Console.WriteLine($"The target value {target} is not present/found in the sorted array.");
            }

            Console.ReadLine();
        }
    }
}


/*
Example1:

Input:  
Target = 62;

Output:
The target value 62 is found at the index 6


Example2:

Input:  
Target = 28;

Output:
The target value 28 is not present/found in the sorted array.

*/