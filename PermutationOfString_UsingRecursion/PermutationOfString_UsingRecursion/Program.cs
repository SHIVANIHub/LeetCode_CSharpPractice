using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PermutationOfString_UsingRecursion
{
    internal class Program
    {
        //Global list to store all permutations
        static List<string> result = new List<string>();

        static void Permutations(string question, string answer)
        {
            //Base Condition
            if (string.IsNullOrEmpty(question)) 
            {
                result.Add(answer);
                return;
            }

            for (int i = 0; i < question.Length; i++)
            { 
                char ch = question[i];
                string newQuestion = question.Substring(0, i) + question.Substring(i + 1);
                Permutations(newQuestion, answer + ch);   //Recursive call
            }
        }
        static void Main(string[] args)
        {
            Permutations("abcdefgh", "");   //n! ==> 8! = 40320 permutations
            
            foreach(var item in result)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine(result.Count);

            Console.ReadLine();
        }
    }
}
