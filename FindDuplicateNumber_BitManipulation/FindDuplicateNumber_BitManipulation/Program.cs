using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindDuplicateNumber_BitManipulation
{
    internal class Program
    {
        static int FindDuplicate(int[] nums)
        {
            int xor = 0;
            int n = nums.Length - 1;

            // XOR all array elements
            for (int i = 0; i < nums.Length; i++)
            {
                xor = xor ^ nums[i];
            }

            // XOR all numbers from 1 to n
            for (int i = 1; i <= n; i++)
            {
                xor ^= i;
            }

            // The result is the duplicate number
            return xor;
        }
        static void Main(string[] args)
        {
            Console.Write("Enter the range: ");
            int size = int.Parse(Console.ReadLine());

            int[] nums = new int[size];

            Console.WriteLine("\n\nEnter elements of array: ");
            for(int i = 0;i < size; i++)
            {
                Console.Write($"Element[{i}]: ");
                nums[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("\n\nThe elements of the array are: ");
            Console.Write("[ ");
            foreach (int element in nums) 
            {
                Console.Write($"{element} ");
            }
            Console.Write("]");

            Console.WriteLine($"\n\nThe duplicate element in the array: {FindDuplicate(nums)}");

            Console.ReadLine();
        }
    }
}
