using System;
using System.Collections.Generic;
using System.Linq;

namespace MyApplication
{
    public class SingleNumber
    {
        public int Number { get; set; }
    };
    class Program
    {
        public static void Main(string[] args)
        {
            /*
            //using 'for' loop
            int[] num = { 2, 3, 4, 3, 5 };
            for (int i = 0; i < num.Length; i++)
            {
                //Console.WriteLine($"{num[i]},");
                bool isEqual = false;
                for (var j = 0; j < num.Length; j++)
                {
                    if (i!=j && num[i] == num[j])
                    {
                        isEqual = true;
                        break;
                    }
                }
                if (!isEqual)
                    Console.WriteLine($"{num[i]}");
            }
            //Console.WriteLine($"");
            */

            List<SingleNumber> nums = new List<SingleNumber>();

            string choice = null;
            do {
                Console.WriteLine($"Enter any number:");
                int input = int.Parse(Console.ReadLine());

                SingleNumber single = new SingleNumber() { Number = input };
                nums.Add(single);
                Console.WriteLine($"Number added to the list\n");

                Console.WriteLine($"Do you wish to continue to insert next number to the list? (Yes/No):");
                choice = Console.ReadLine();
            } while (choice == "Yes" || choice == "Y" || choice =="y" || choice == "yes");

            Console.Write("\n\nNumbers in the List: {");
            foreach (SingleNumber item in nums)
            {
                Console.Write($" {item.Number}");
            }
            Console.WriteLine("}");

            Console.Write("\n\nSingle Number in the List: ");
            SingleNumber result = nums.Single((x) => x.Number==);


            Console.ReadKey();
        }
    }
}
