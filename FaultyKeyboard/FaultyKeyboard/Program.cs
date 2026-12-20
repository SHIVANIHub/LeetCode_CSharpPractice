using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FaultyKeyboard
{
    internal class Program
    {
        public static string Reverse(string str)
        {
            char[] c = str.ToCharArray();
            int left = 0;
            int right = c.Length - 1;

            while (left < right)
            {
                var temp = c[left];
                c[left] = c[right];
                c[right] = temp;

                left++;
                right--;
            }
            return new String(c);
        }
        static void Main(string[] args)
        {
            //var input = "shivaniivani";  //// "navnavsh"  
            //var input = "nter";   ////"nter"

            Console.WriteLine("Enter input string:");
            var input = Console.ReadLine();

            var output = "";

            for (int i = 0; i < input.Length; i++) 
            {
                if (input[i] == 'i') 
                {
                    output = Reverse(output);
                }
                else
                {
                    output += input[i];
                }
            }
            Console.WriteLine($"\nOutput string: {output}");
            Console.ReadKey();
        }
    }
}


/*
Enter input string:
binivarileroi

Output string: orelnbvar
*/