using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidParentheses_20
{
    internal class Program
    {
        public static bool IsValid(string s)
        {
            if (s.Length == 1)
            {
                return false;
            }

            if (s.StartsWith(")"))
                return false;
            else if (s.StartsWith("}"))
                return false;
            else if (s.StartsWith("]"))
                return false;
            else
            {
                char[] c = s.ToCharArray();
                Stack<char> stack = new Stack<char>();

                Dictionary<char, char> dict = new Dictionary<char, char>() {
                {'(', ')'},
                {'[', ']'},
                {'{', '}'}
            };

                for (int i = 0; i <= c.Length - 1; i++)
                {
                    /*if (dict.ContainsValue(c[i])) 
                    {
                        Console.WriteLine("Invalid");
                        return false;
                    }
                    else
                    {*/
                    if (dict.ContainsKey(c[i]))
                    {
                        stack.Push(c[i]);
                        Console.WriteLine($"Value of key {stack.Peek()}: {dict[c[i]]}");
                    }
                    else if (stack.Count >= 1 && c[i] == dict[stack.Peek()])
                    {
                        Console.WriteLine($"About to pop: {stack.Peek()}");
                        stack.Pop();
                    }
                    else
                    {
                        return false;
                    }
                    //}
                }

                if (stack.Count == 0)
                {
                    Console.WriteLine("\n\nIt has VALID PARENTHESES thus popped all the elements and the stack is empty now!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Invalid, so clearing the stack");
                    stack.Clear();
                    return false;
                }
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an input string:");
            var input = Console.ReadLine();

            bool output = IsValid(input);
            Console.WriteLine($"\n\nValid: {output}");

            Console.ReadLine();
        }
    }
}




/*
Given a string s containing just the characters '(', ')', '{', '}', '[' and ']', determine if the input string is valid.

An input string is valid if:

Open brackets must be closed by the same type of brackets.
Open brackets must be closed in the correct order.
Every close bracket has a corresponding open bracket of the same type.
 

Example 1:

Input: s = "()"

Output: true

Example 2:

Input: s = "()[]{}"

Output: true

Example 3:

Input: s = "(]"

Output: false

Example 4:

Input: s = "([])"

Output: true

*/