using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstNegativeNumberOfSizeK_SlidingWindow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { -8, 2, 3, -6, 10 };   //Ouput: [-8, 0, -6, -6]
            int k = 2;

            List<int> li = new List<int>();

            int left = 0, right = 0;

            while (right < arr.Length)
            {
                if (arr[right] < 0)
                {
                    li.Add(arr[right]);
                }

                if(right-left+1 < k)
                {
                    right++;
                }
            }
        }
    }
}
