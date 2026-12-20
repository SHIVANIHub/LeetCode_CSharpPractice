using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSumSubarrayOfSizeK_SlidingWindow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 100, 200, 300, 400, 400, 100 };   //Output: 800
            int k = 2;

            int left = 0, right = 0, sum = 0, maxSum = 0;

            while(right < arr.Length)
            {
                sum = sum + arr[right];
                if(right-left+1 < k)
                {
                    right++;
                }
                else if(right-left+1 == k)
                {
                    maxSum = Math.Max(maxSum, sum);
                    sum = sum - arr[left];
                    left++;
                    right++;
                }
            }

            Console.WriteLine($"Maximum sum of a subarray of size {k} is {maxSum}");

            Console.ReadLine();
        }
    }
}
