using System;

namespace PatternProblems
{
    internal class Program
    {
        static void Pattern1(int n)
        {
            
            //*****
            //*****
            //*****
            //*****
            //*****
            
            for(int i=0; i<n; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write("*");

                Console.WriteLine();
            }
        }

        static void Pattern2(int n)
        {
            //*                                        // i = 0 -> 1
            //* *                                      // i = 1 -> 2
            //* * *                                    // i = 2 -> 3
            //* * * *                                  // i = 3 -> 4
            //* * * * *                                // i = 4 -> 5

            for(int i=0; i<n; i++)
            {
                for(int j=0; j<i+1; j++)
                    Console.Write("*");

                Console.WriteLine("");    //or line#25 also does same;
            }
           
        }

        static void Pattern3(int n)
        {
            //1
            //1 2
            //1 2 3
            //1 2 3 4
            //1 2 3 4 5

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < i + 1; j++)
                    Console.Write($"{j+1} ");
                Console.WriteLine();
            }
        }

        static void Pattern4(int n)
        {
            //1                               ->i = 0
            //2 2                             ->i = 1
            //3 3 3                           ->i = 2
            //4 4 4 4                         ->i = 3
            //5 5 5 5 5                       ->i = 4

            for(int i=0; i<n; i++)
            {
                for(int j=0; j<i+1; j++)
                    Console.Write($"{i+1} ");
                Console.WriteLine();
            }
        }

        static void Pattern5(int n)
        {
            //* * * * *                               i = 5-> 5
            //* * * *                                 i = 2-> 4
            //* * *                                   i = 3-> 3
            //* *                                     i = 4-> 2
            //*                                       i = 5-> 1

            for(int i=0; i < n; i++)
            {
                for(int j=0; j<n-i; j++)
                    Console.Write("* ");
                Console.WriteLine();
            }
        }

        static void Pattern6(int n)
        {
            //1 2 3 4 5
            //1 2 3 4
            //1 2 3
            //1 2
            //1

            for(int i=0; i<n; i++)
            {
                for(int j=0; j<n-i; j++)
                    Console.Write($"{j+1} ");
                Console.WriteLine();
            }
        }

        static void Pattern7(int n)
        {
            /////////// Pyramid
            //    *
            //   ***
            //  *****
            // *******
            //*********

            //i   spaces    stars
            //-------------------
            //0     4        1
            //1     3        3
            //2     2        5
            //3     1        7
            //4     0        9

            //spaces = n - i - 1
            //stars = 2 * i + 1

            for (int i=0; i<n; i++)
            {
                for(int j=0; j<n-i-1; j++)
                    Console.Write(" "); 
                for(int j=0; j<2*i+1; j++)
                    Console.Write("*");

                Console.WriteLine();
            }
        }

        static void Pattern8(int n)
        {


            //    // **   **
            //    //*  * *  *
            //    //*   *   *
            //    // *     *
            //    //  *   *
            //    //   * *
            //    //    *

            // Did this on 14th Feb 2025
            //    // **   **
            //    //**** ****
            //    //*********
            //    // *******
            //    //  *****
            //    //   ***
            //    //    *

            

            for (int i = 0; i < 1; i++)
            {
                for(int j = 0; j < 1; j++)
                    Console.Write(" ");
                for (int j = 1; j < 3; j++)
                    Console.Write("*");
                for (int j = 3; j < 6; j++)
                    Console.Write(" ");
                for (int j = 6; j < 8; j++)
                    Console.Write("*");
            }
            Console.WriteLine();
            for (int i = 0; i < 1; i++)
            {
                for (int j = 0; j < 4; j++)
                    Console.Write("*");
                for (int j = 4; j < 5; j++)
                    Console.Write(" ");
                for (int j = 5; j < 9; j++)
                    Console.Write("*");
            }
            Console.WriteLine();

            //    //i     spaces      stars
            //    //-----------------------
            //    //0         0           9
            //    //1         1           7
            //    //2         2           5
            //    //3         3           3
            //    //4         4           1

            //spaces = n - (n - i)
            //stars = 2 * n - (2 * i  + 1)

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n - (n - i); j++)
                    Console.Write(" ");
                for (int j = 0; j < 2 * n - (2 * i + 1); j++)
                    Console.Write("*");

                Console.WriteLine();
            }
        }

        static void Pattern9(int n)
        {
            //*                         i = 0  -> 1
            //* *                       i = 1  -> 2
            //* * *                      i = 2  -> 3
            //* * * *                     i = 3  -> 4
            //* * * * *                    i = 4  -> 5
            //* * * *                     i = 5  -> 4
            //* * *                      i = 6  -> 3
            //* *                       i = 7  -> 2
            //*                         i = 8  -> 1

            //i < n->i + 1 columns
            //i >= n-> 2 * n - 1 - i

            for(int i = 0; i < 2 * n - 1; i++)
            {
                int stars = i + 1;

                if (i >= n)
                    stars = 2 * n - 1 - i;

                for( int j = 0; j < stars; j++ )
                    Console.Write("* ");

                Console.WriteLine();
            }
        }

        static void Pattern10(int n)
        {
            //* * * * *
            //*       *
            //*       *
            //*       *
            //* * * * *

            for(int i = 0; i < n; i++)
            {
                for(int j = 0; j < n; j++)
                {
                    if( i == 0 ||  j == 0 || i == n - 1 || j == n - 1)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
        }


        static void Main(string[] args)
        {
            Console.WriteLine("Enter pattern number:");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("\n\nOutput Pattern:\n");

            //Pattern1(n);
            //Pattern2(n);
            //Pattern3(n);
            //Pattern4(n);
            //Pattern5(n);
            //Pattern6(n);
            //Pattern7(n);
            //Pattern8(n);
            //Pattern9(n);
            Pattern10(n);

            Console.ReadLine();
        }
    }
}
