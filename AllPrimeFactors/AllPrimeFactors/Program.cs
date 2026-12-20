using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllPrimeFactors
{
    class Program
    {
        static List<int> PrimeFactors(int n)
        {
            List<int> nums = new List<int>();
            //12
            for (int i = 2; i * i <= n; i++)
            {
                while (n % i == 0)
                {
                    nums.Add(i);
                    n = n / i;
                }
            }

            if (n > 1)
                nums.Add(n);

            return nums;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int n = int.Parse(Console.ReadLine());

            List<int> factors = PrimeFactors(n);

            Console.WriteLine($"\nAll prime factors of {n} are: "); 
            foreach(var item in factors)
                Console.Write($"{item} ");

            Console.ReadLine();
        }
    }
}
