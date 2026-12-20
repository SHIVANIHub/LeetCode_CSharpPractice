using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlternativeSorting
{
    class Program
    {
        /*
         *  Input: N = 7, arr[] = {7, 1, 2, 3, 4, 5, 6}
            Output: [7 1 6 2 5 3 4]
            Explanation: The first element is first maximum and second element is first minimum and so on.
        */
        static int[] BubbleSort(int[] arr)
        {
            for(int i = 0; i < arr.Length - 1; i++)
            {
                for(int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
            return arr;
        }
        static int[] AlternativeSort(int[] array)
        {
            BubbleSort(array);

            int[] alternate = new int[array.Length];

            // Pointers for the smallest and largest elements respectively
            int left = 0, right = array.Length - 1;

            // Fill the result array alternatively with largest and smallest elements
            for (int i = 0; i < array.Length; i++)
            {
                if (i % 2 == 0)  //for largest
                    alternate[i] = array[right--];
                else   //for smallest
                    alternate[i] = array[left++];
            }
            return alternate;
        }
        static void Main(string[] args)
        {
            int[] array = { 7, 1, 2, 3, 4, 5, 6 };

            int[] alternate = AlternativeSort(array);

            Console.WriteLine($"Alternative sorted array is: ");
            Console.Write("\n[");
            foreach(int item in alternate)
            {
                Console.Write($"{item} ");
            }
            Console.Write("]");
            
            Console.ReadLine();
        }
    }
}
