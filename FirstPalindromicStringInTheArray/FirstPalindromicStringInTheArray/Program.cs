using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstPalindromicStringInTheArray
{
    internal static class Program
    {
        /*By using Dictionary
        public static bool Palindrome(string s)
        {
            var left = 0;
            var right = s.Length - 1;

            while (left < right) 
            {
                if (s[left] == s[right])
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
        public static string FirstPalindromeString(string[] words)
        {
            //words = ["abc","car","ada","racecar","cool"]    -----------> ada
            Dictionary<string, bool> dict = new Dictionary<string, bool>();

            for (int i = 0; i < words.Length; i++)
            {
                if (Palindrome(words[i]) == true)
                {
                    dict.Add(words[i], true);
                    break;
                }
                else
                {
                    dict.Add(words[i], false);
                    continue;
                }
            }

            foreach(var item in dict)
            {
                if(item.Value == true)
                {
                    return item.Key;
                }
            }
            return "";

        }
        */
        //-----------------


        //By using optimised and easy code:
        public static string FirstPalindrome(string[] words)
        {
            foreach (var word in words)
            {
                var left = 0;
                var right = word.Length - 1;

                while (left < right)
                {
                    if (word[left] == word[right])
                    {
                        left++;
                        right--;
                    }
                    else
                    {
                        break;
                    }
                }

                if (left >= right)
                    return word;
            }
            return "";
        }
        static void Main(string[] args)
        {
            //Console.WriteLine("Input: enter array of strings:");
            //var arr = Console.ReadLine();

            string[] input = { "abc", "car", "ada", "racecar", "cool" };        //Output: ada
            var output = FirstPalindrome(input);

            Console.WriteLine($"The first palindromic string in the array: {output}");

            Console.ReadLine();
        }
    }
}


/*
 * 
 * Output:
 * The first palindromic string in the array: ada
 */
