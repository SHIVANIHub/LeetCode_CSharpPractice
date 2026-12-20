using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalindromeOrNot
{
    internal class Program
    {
        static bool PalindromeString(string s)
        {
            char[] c = s.ToCharArray();
            int left = 0;
            int right = c.Length - 1;

            while (left < right)
            {
                if (c[left] == c[right])
                {
                    left++;
                    right--;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string:");
            var input = Console.ReadLine();

            var output = PalindromeString(input);
            Console.WriteLine($"\nIs {input} a palindrome: {output}");

            Console.ReadLine();
        }
    }
}

/*
 * Example#1:
Enter a string:
racecar

Is racecar a palindrome: True


Example#2:
Enter a string:
SHIVANI

Is SHIVANI a palindrome: False


Example#3:
Enter a string:
12321

Is 12321 a palindrome: True




*/
