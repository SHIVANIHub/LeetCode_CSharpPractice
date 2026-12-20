using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckIfTwoArraysAreEqual_Sorting
{
    class Program
    {
        /*
         *  Input 1: A[] = {1,2,5,4,0} , B[] = {2,4,5,0,1}
            Output 1: true
            Explanation 1: Both the array can be rearranged to {0,1,2,4,5}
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
        static bool ArraysAreEquals(int[] array1, int[] array2)
        {
            if (array1.Length != array2.Length)
                return false;

            BubbleSort(array1);
            BubbleSort(array2);

            for(int i = 0; i < array1.Length; i++)
            {
                if (array1[i] != array2[i])
                    return false;
            }
            return true;
        }
        static void Main(string[] args)
        {
            int[] array1 = { 1, 2, 5, 4, 0 };
            int[] array2 = { 2, 4, 5, 0, 1 };

            Console.WriteLine($"Are both array equal ? \n{ ArraysAreEquals(array1, array2) }");

            Console.ReadLine();
        }
    }
}
