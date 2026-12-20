using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fibonacci
{
    class Program
    {
        //The Fibonacci sequence is a series of numbers where each number is the sum of the two preceding ones, usually starting with 0 and 1.
        //The sequence typically looks like: 0, 1, 1, 2, 3, 5, 8, 13, 21,..........
        static int[] GenerateFibonacci(int n)
        {
            if (n <= 0) //Handles edge cases where n is 0.
                return new int[0]; 
            if (n == 1) ////Handles edge cases where n is 1.
                return new int[] { 0 };

            int[] fibo = new int[n]; //Initializes an array to store the Fibonacci numbers.

            //Sets the first two numbers in the series (0 and 1).
            fibo[0] = 0;
            fibo[1] = 1;

            //Uses a loop to calculate the rest of the Fibonacci numbers by summing the two preceding numbers.
            for (int i = 2; i < n; i++)
            {
                fibo[i] = fibo[i - 1] + fibo[i - 2];
            }
            return fibo;
        }
        static void Main(string[] args)
        {
            Console.Write("Enter range: ");
            int n = int.Parse(Console.ReadLine());

            int[] result = GenerateFibonacci(n);
            Console.Write($"\n\nFibonacci Series: [ ");
            foreach(int num in result)
                Console.Write($"{num} ");
            Console.Write("]");

            Console.ReadLine();
        }
    }
}


/*
 * 
 * But i received this as my output:

[ 0 1 1 2 3 5 8 13 21 34 55 89 144 233 377 610 987 1597 2584 4181 6765 10946 17711 28657 46368 75025 121393 196418 317811
514229 832040 1346269 2178309 3524578 5702887 9227465 14930352 24157817 39088169 63245986 102334155 165580141 267914296 
433494437 701408733 1134903170 1836311903 -1323752223 512559680 -811192543 -298632863 -1109825406 -1408458269 1776683621 
368225352 2144908973 -1781832971 363076002 -1418756969 -1055680967 1820529360 764848393 -1709589543 -944741150 1640636603 
695895453 -1958435240 -1262539787 1073992269 -188547518 885444751 696897233 1582341984 -2015728079 -433386095 1845853122 
1412467027 -1036647147 375819880 -660827267 -285007387 -945834654 -1230842041 2118290601 887448560 -1289228135 -401779575 
-1691007710 -2092787285 511172301 -1581614984 -1070442683 1642909629 572466946 -2079590721 -1507123775 708252800 -798870975 
-90618175 -889489150 ]


[Copilot]: 
It looks like you're encountering an issue with integer overflow. The Fibonacci numbers grow very large, and the int type in C# cannot handle numbers beyond a certain limit, which results in negative values due to overflow.

To handle large Fibonacci numbers, you can use the BigInteger type from the System.Numerics namespace.

BigInteger[] fibonacci = new BigInteger[N];

*/