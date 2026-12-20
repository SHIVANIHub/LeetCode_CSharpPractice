using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearDigits3174
{
    internal class Program
    {
        /* Approach1 -- using Stack & HashSet
        public string ClearDigits(string s)
        {
            //StringBuilder sb = new StringBuilder(s);
            //var c = s.ToCharArray();
            Stack<char> stack = new Stack<char>();
            //ArrayList al = new ArrayList();
            HashSet<char> set = new HashSet<char>() {'0', '1', '2', '3', '4', '5', '6', '7', '8', '9'};   

            /*
            foreach (var item in s)
            {
                al.Add(item);
                Console.WriteLine(item);
            }
            

            foreach(var obj in al)                                                                    //for (int i = 0; i < al.Count; i++) 
            {
                if (stack.Count == 0 || ((char)obj - '0') >= 97)                                 //(stack.Count == 0 || !al.Contains((int)c[i]))      
                { 
                    stack.Push((char)obj); 
                    Console.WriteLine($"Pushed: {stack.Peek()}");
                }    
                else if (stack.Count >= 1 && (int)obj <= 9)                              //(stack.Count >= 1 && al.Contains(c[i]))
                {
                    stack.Pop();
                    Console.WriteLine($"Popped: {stack.Pop()}");
                }
            }
            */

            /* this worked line#44 to line#57
            for(int i  = 0; i < s.Length; i++)
            {
                Console.WriteLine($"{s[i].GetType()}");
                if (!set.Contains(s[i]))
                    stack.Push(s[i]);
                else if (stack.Count >= 1 && set.Contains(s[i]))
                    stack.Pop();
            }

            if (stack.Count == 0)
                return "";
            else
                return new string(stack.Reverse().ToArray()); 
        }
        */


        //Approach2: using StringBuilder() ----- easiest solution
        public string ClearDigits(string s)
        {
            StringBuilder sb = new StringBuilder();

            foreach (var ch in s)
            {
                if (char.IsLetter(ch))
                    sb.Append(ch);
                else
                    sb.Length--;                //if it is a digit, you will do "Length--" on "sb" i.e., you are deleting before letter
            }

            return sb.ToString();
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter input string:");
            var input = Console.ReadLine();

            var obj = new Program();
            Console.WriteLine($"\nThe output string: {obj.ClearDigits(input)}");

            Console.ReadLine();
        }
    }
}





/*
 * 
 * You are given a string s.

Your task is to remove all digits by doing this operation repeatedly:

Delete the first digit and the closest non-digit character to its left.
Return the resulting string after removing all digits.

 

Example 1:

Input: s = "abc"

Output: "abc"

Explanation:

There is no digit in the string.



Example 2:

Input: s = "cb34"

Output: ""

Explanation:

First, we apply the operation on s[2], and s becomes "c4".

Then we apply the operation on s[1], and s becomes "".



Example 3:

Enter input string:
cb89mn4g78b2s

The output string: s

------------------------


Constraints:

1 <= s.length <= 100
s consists only of lowercase English letters and digits.
The input is generated such that it is possible to delete all digits.

*/