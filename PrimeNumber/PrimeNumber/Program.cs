using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeNumber
{
    class Program
    {
        //Print all Prime Numbers from 1 to 100
        static bool IsPrime(int n)
        {
            if (n <= 1 || (n % 2 == 0 && n != 2))  //if n is 1 or ( n is even and n is not 2 ) then it means it is not prime
                return false;

            //if (n == 2)
            //    return true;

            for(int i = 3; i * i <= n; i += 2)  //now checking the divisibility with 3, if it is divisible then it is not prime
            {
                if (n % i == 0)
                    return false;
            }

            return true; // Return true if no divisors are found
        }
        static List<int> PrimeNumbers(int n)
        {
            List<int> li = new List<int>();

            for(int i = 2; i <= n; i++)
            {
                if (IsPrime(i))
                    li.Add(i);
            }

            return li;
        }
        static void Main(string[] args)
        {
            Console.Write("Enter the range: ");
            int n = int.Parse(Console.ReadLine());

            List<int> result = PrimeNumbers(n);

            Console.Write("\n\n[ ");
            foreach(int prime in result)
            {
                Console.Write($"{prime} ");
            }
            Console.Write("]");

            Console.ReadLine();
        }
    }
}
