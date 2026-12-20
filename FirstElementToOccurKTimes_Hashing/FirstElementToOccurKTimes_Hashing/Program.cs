using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstElementToOccurKTimes_Hashing
{
    class Program
    {
        static int FirstElement(int[] array, int k)
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();

            foreach(int num in array)
            {
                if (dict.ContainsKey(num))
                    dict[num]++;
                else
                    dict[num] = 1;

                //Checking if key's value is equal to k ==> if true then returning that key
                if (dict[num] == k)
                    return num;
            }

            return -1;
        }
        static void Main(string[] args)
        {
            /*
            int[] array = { 1, 7, 4, 3, 4, 8, 7 };
            int k = 2;
            */
            int[] array = { 1, 7, 4, 3, 4, 8, 7 };
            int k = 1;

            Console.WriteLine($"The first element in the array to occur {k} times: {FirstElement(array, k)}");

            Console.ReadLine();
        }
    }
}



/*
 * Given an array of N integers. Find the first element that occurs at least K number of times. 
 * If the answer is not present in the array, return -1.

Input 1:  A[] = {1, 7, 4, 3, 4, 8, 7}; K = 2
Output 1: 4
Explanation 1: Both 7 and 4 occur 2 times. 
But 4 is first that occurs 2 times. As at 4th index, 4 has occurred atleast 2 times 
whereas at 6th index, 7 has occurred atleast 2 times.


Input 2: N = 7, K = 1, A[] = {1, 7, 4, 3, 4, 8, 7}
Output 2: 1


Constraints:
1 <= A.length <= 10000
1 <= K <= 100
1 <= A[i] <= 103

*/