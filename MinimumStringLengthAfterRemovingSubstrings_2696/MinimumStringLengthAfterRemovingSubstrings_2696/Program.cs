using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinimumStringLengthAfterRemovingSubstrings_2696
{
    internal class Program
    {
        static int MinLength(string s)
        {
            char[] c = s.ToCharArray();
            Stack<char> stack = new Stack<char>();

            for (int i = 0; i < c.Length; i++)
            {
                //if (stack.Count == 0 || (int)c[i] != (int)stack.Peek() + 1)     //Input: s = "ABFCACDB"  Output: 2  --------- for the logiv written this will succeed
                    //but Input: s = "BJKDKABJ"   Output: 4  Expected: 6 ------- will fail (read the question properly as it says only substrings AB or CD and rest of the combinations)

                if (stack.Count == 0 || (int)c[i] != (int)stack.Peek() + 1)   
                {
                    stack.Push(c[i]);
                }
                else if ((int)c[i] == 66 || (int)c[i] == 68)      //this will work - Input: s = "BJKDKABJ"   Output: 6 
                {
                    stack.Pop();
                }
                else
                {
                    stack.Push(c[i]);
                }
            }

            return stack.Count;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter input string:");
            string input = Console.ReadLine();

            Console.WriteLine($"\nOutput length: {MinLength(input)}");

            Console.ReadLine();
        }
    }
}



/*
 * You are given a string s consisting only of uppercase English letters.

You can apply some operations to this string where, in one operation, you can remove any occurrence of one of the substrings "AB" or "CD" from s.

Return the minimum possible length of the resulting string that you can obtain.

Note that the string concatenates after removing the substring and could produce new "AB" or "CD" substrings.

 

Example 1:

Input: s = "ABFCACDB"
Output: 2
Explanation: We can do the following operations:
- Remove the substring "ABFCACDB", so s = "FCACDB".
- Remove the substring "FCACDB", so s = "FCAB".
- Remove the substring "FCAB", so s = "FC".
So the resulting length of the string is 2.
It can be shown that it is the minimum length that we can obtain.
Example 2:

Input: s = "ACBBD"
Output: 5
Explanation: We cannot do any operations on the string so the length remains the same.
 
*/