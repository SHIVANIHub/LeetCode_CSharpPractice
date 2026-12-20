using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReverseString
{
    internal class Program
    {
        /*public static string ReverseString(string s)
        {
            char[] c = s.ToCharArray();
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
        }*/

        public static string ReverseString(string s)
        {
            var str1 = s.Trim();
            int left = 0, right = str1.Length - 1;
            while (left < right) 
            {
                var temp = str1[left];
                str1[left] = str1[right];     //will throw error Compile Error CS0200 - Property or indexer 'property' cannot be assigned to -- it is read only
                str1[right] = temp;           //meaning that in the pre-defined class a propery is declared as "read-only" ---->
                                              //it makes sure that the property is only assigned once, if you try to re-initialize it will throw compile-time error ---------
                                              //thus we go for the above approach of converting string to char array and perform operations on char Array rather than on String directly
                                              //coz String is immutable (cant be modified once created) and thus String is a sealed class in C#

                left++;
                right--;
            }
            return str1;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string:");
            var input = Console.ReadLine();

            var output = ReverseString(input);
            Console.WriteLine($"\nThe reversed string: {output}");

            Console.ReadLine();
        }
    }
}


/*
 * Example:
 * 
 * Enter a string:
SHIVANI

The reversed string: INAVIHS

*/
