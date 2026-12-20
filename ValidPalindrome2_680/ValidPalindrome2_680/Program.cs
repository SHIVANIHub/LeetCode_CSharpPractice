using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidPalindrome2_680
{
    internal class Program
    {
        /*static bool IsPalindrome(string s, int left, int right)
        {
            while (left < right)
            {
                if (s[left] != s[right]) return false;

                else
                {
                    left++;
                    right--;
                }
                
            }
            return true;
        }*/

        public static bool ValidPalindrome(string s)
        {
            int left = 0, right = s.Length - 1;

            while (left < right)
            {
                if (s[left] == s[right])
                {
                    left++;
                    right--;
                }
                else
                {
                    //return IsPalindrome(s, left + 1, right) || IsPalindrome(s, left, right - 1);
                    if( (s[left + 1] == s[right]) || (s[left] == s[right - 1]) )
                    {
                        left++;
                        right--;
                    }
                    else
                        return false;
                }
            }
            return true;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter an input string:");
            var input = Console.ReadLine();

            Console.WriteLine($"\nValid Palindrome after removing a character: {ValidPalindrome(input)}");

            Console.ReadLine();
        }
    }
}




/*

680. Valid Palindrome II

Given a string s, return true if the s can be palindrome after deleting at most one character from it.

 

Example 1:

Input: s = "aba"
Output: true
Example 2:

Input: s = "abca"
Output: true
Explanation: You could delete the character 'c'.
Example 3:

Input: s = "abc"
Output: false



Constraints:

1 <= s.length <= 105
s consists of lowercase English letters.

*/
