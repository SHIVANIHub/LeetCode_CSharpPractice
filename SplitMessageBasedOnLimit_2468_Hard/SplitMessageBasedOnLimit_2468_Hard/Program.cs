using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SplitMessageBasedOnLimit_2468_Hard
{
    internal class Program
    {
        //Input: message = "this is really a very awesome message", limit = 9
        public static string[] SplitMessage(string message, int limit)
        {
            int lengthOfOnePartIncludingSuffix = limit - 5;
            int charsInOnePart = lengthOfOnePartIncludingSuffix - 1;

            string[] str = new string[] {};

            StringBuilder sb = new StringBuilder();

            //char[] chars = message.ToCharArray();

            for (int i = 0; i < message.Length; i++) 
            {
                /*
                if (str.Length >= 10 && str.Length <= 99)
                    charsInOnePart--;
                else if(str.Length >= 100 && str.Length <= 999)
                    charsInOnePart=-2;
                else if (str.Length >= 1000 && str.Length <= 9999)
                    charsInOnePart = -3; */

                sb.Append(message.Substring(i, charsInOnePart));

                Console.WriteLine(str);
                i =+ (charsInOnePart-1);
            }

            for(int i = 0; i < sb.Length; i++)
            {
                Console.WriteLine(sb[i]);
            }

            return str;
        }
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter an input message:");
            //var message = Console.ReadLine();

            var message = "this is really a very awesome message";

            string[] result = SplitMessage(message, 9);

            Console.WriteLine($"\n\nThe ouput message: {result}");

            Console.ReadLine();
        }
    }
}
