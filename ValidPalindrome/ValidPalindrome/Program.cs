using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ValidPalindrome
{
    internal static class Program
    {
        /*
         * static void Main(string[] args)
        {
            var input = "A man, a plan1, a canal: Panama";  
            var output = input.Trim();
            output = Regex.Replace(input, @"[^a-zA-Z0-9]", "").ToLower();
            //output = output.ToLower();
            Console.WriteLine(output);

            Console.ReadLine();
        }
        */


        public static string IsPalindrome(string s)
        {
            var output = s.Trim();

            if (string.IsNullOrEmpty(output))
            {
                return output;
            }
            else if (output.Length == 1)
            {
                return output;
            }
            else {
                //output = Regex.Replace(s, @"[^a-zA-Z0-9]", "").ToLower();     //--------using RegularExpression
                          //Explanation of Regex.Replace()  ----> Replace(string input, string pattern, string replacement)

                //output = String.Concat(s.Where(char.IsLetterOrDigit)).ToLower();     //----------using LINQ

                output = String.Concat(Array.FindAll(s.ToCharArray(), char.IsLetterOrDigit)).ToLower();      //------using Array.FindAll()

                var left = 0;
                var right = output.Length - 1;

                while (left < right)
                {
                    if (output[left] == output[right])
                    {
                        //continue;
                        left++;
                        right--;
                    }
                    else
                    {
                        return "not palindrome";
                    }
                }

                return output;        // return new String(output);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a input string: ");
            var input = Console.ReadLine();

            var final = IsPalindrome(input);
            Console.WriteLine($"\nOutpt: '{final}'");
        }
    }
}


/*
Input: 
"A man, a plan, a canal: Panama"

Console Output:
amanaplanacanalpanama
*/