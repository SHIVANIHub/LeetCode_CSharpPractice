using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IsArithmeticProgression_UsingHashing
{
    class Program
    {
        static bool IsArithmeticProgression(int[] arr)
        {
            /*
             * Input: arr[] = { 0,12,4,8 }
               Output: true
               Explanation: Rearrange given array as {0, 4, 8, 12} which forms an arithmetic progression.
                
                Input 2: arr[] = {12, 40, 11, 20}
                Output 2: false

                Constraints:
                2 <= A.length <= 105
                -105 <= A[i] <= 105
            */

            if (arr.Length <= 1)   //if length is 1
                return true;

            //To find min and max element in the array
            int min = int.MaxValue;
            int max = int.MinValue;
            foreach(int item in arr) 
            {
                if (item < min)
                    min = item;
                if (item > max)
                    max = item;
            }

            //To find the common difference
            if ((max - min) % (arr.Length - 1) != 0)
                return false;
            
            int diff = (max - min) / (arr.Length - 1);   //common difference formula

            //Creating Dictionary to store if element is present or not
            Dictionary<int, bool> dict = new Dictionary<int, bool>();
            foreach(int item in arr)
            {
                if (dict.ContainsKey(item))
                    return false; // Duplicate element found
                else
                    dict[item] = true;
            }

            //Verifying Arithmetic Progression: The loop iterates through the array, checking if each expected element (calculated using the common difference) is present in the Dictionary or not.
            for (int i = 0; i < arr.Length; i++)
            {
                ////Formula for AP:   min + i * diff   
                ///for i = 0 =========> 0 + 0 * 4 = 0  ========> checks in Dictionary if the Key is present ====> Yes, 0 is present
                ///for i = 1 =========> 0 + 1 * 4 = 4  ========> checks in Dictionary if the Key is present ====> Yes, 4 is present
                ///for i = 2 =========> 0 + 2 * 4 = 8  ========> checks in Dictionary if the Key is present ====> Yes, 8 is present
                ///for i = 3 =========> 0 + 3 * 4 = 12 ========> checks in Dictionary if the Key is present ====> Yes, 12 is present
                ///if all elements are present then it returns true.
                if (dict.ContainsKey(min + i * diff) && dict.ContainsValue(true))  ////this condition is not needed ---> dict.ContainsValue(true) 
                    continue;
                else
                    return false;
            }

            return true;
        }

        static void Main(string[] args)
        {
            //int[] arr = { 3, 6, 9, 12, 15 };
            Console.WriteLine("Enter the size of the array: ");
            int size = int.Parse(Console.ReadLine());

            int[] arr = new int[size];

            Console.WriteLine("\n\nEnter the elements of the array:");
            for (int i = 0; i < size; i++)
            {
                Console.Write("Element[{0}]: ", i);
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n\nThe elements of the array are: ");
            Console.Write("[ ");
            foreach (int element in arr)
            {
                Console.Write($"{element} ");
            }
            Console.WriteLine("]");


            //bool result = IsArithmeticProgression(arr);

            Console.WriteLine($"\n\n\nIs the array in arithmetic progression? \n{IsArithmeticProgression(arr)}");

            Console.ReadKey();

        }
    }
}
