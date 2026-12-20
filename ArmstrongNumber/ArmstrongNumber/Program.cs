using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmstrongNumber
{
    class Program
    {
        static int Power(int baseNumber, int exponent)
        {
            int result = 1;  //start with 1 (since anyhing to the power of 0 is 1)
            for (int i = 0; i < Math.Abs(exponent); i++)
            {
                result *= baseNumber;
            }
            if (exponent < 0)  //handle negative exponents
                result = 1 / result;

            return result;
        }

        static bool ArmstrongNumber(int n)
        {
            int original = n;
            int sum = 0;
            int length = n.ToString().Length;

            while (n > 0)
            {
                int digit = n % 10;
                sum = sum + Power(digit, length);
                n = n / 10;
            }
            return (sum == original);
        }
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine($"\n\nIs {n} Armstrong Number ? {ArmstrongNumber(n)}");

            Console.ReadLine();
        }
    }
}
