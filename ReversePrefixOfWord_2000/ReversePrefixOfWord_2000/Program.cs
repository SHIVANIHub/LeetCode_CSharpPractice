using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReversePrefixOfWord_2000
{
    internal class Program
    {
        static string Reverse(string input)
        {
            char[] chars = input.ToCharArray();
            int left = 0;
            int right = chars.Length - 1;

            while (left < right) 
            { 
                var temp = chars[left];
                chars[left] = chars[right];
                chars[right] = temp;
                left++;
                right--;
            }
            return new String(chars);
        }

        static string ReversePrefix(string word, char ch)        //Input: word = "abcdefd", ch = "d"   Output: "dcbaefd"
        {
            //StringBuilder sb = new StringBuilder(word);

            /////return Reverse(word.Substring(0, word.IndexOf(ch)));

            var sub1 = Reverse(word.Substring(0, word.IndexOf(ch) + 1));
            Console.WriteLine($"Reverse of string: {Reverse(sub1)}");

            var sub2 = word.Substring(word.IndexOf(ch) + 1);     //, word.Length - 1);
            
            return sub1 + sub2;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter input string:");
            string input = Console.ReadLine();

            Console.WriteLine("\nEnter input character:");
            char ch = char.Parse(Console.ReadLine());

            var output = ReversePrefix(input, ch);
            Console.WriteLine($"\nThe output string: {output}");

            Console.ReadLine();
        }
    }
}
