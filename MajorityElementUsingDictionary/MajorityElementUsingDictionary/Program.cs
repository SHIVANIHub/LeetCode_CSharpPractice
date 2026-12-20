using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MajorityElementUsingDictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 8, 8, 7, 7, 7, 8, 2, 8, 8 };
            Dictionary<int, int> dictionary = new Dictionary<int, int>();

            for (int i = 0; i < arr.Length; i++) {
                if( dictionary.ContainsKey(arr[i]))
                {
                    dictionary[arr[i]]++;
                    continue;
                }
                dictionary.Add(arr[i], 1);
            }

            foreach(var entry in dictionary)
            {
                //Console.WriteLine($"{entry.Key} : {entry.Value}");
                if(entry.Value > arr.Length/2)
                {
                    Console.WriteLine($"{entry.Key}");
                }
            }

            /*
                8 : 4
                7 : 3
                2 : 1
            */


            Console.ReadKey();
        }
    }
}
