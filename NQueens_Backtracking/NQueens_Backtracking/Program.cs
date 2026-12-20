using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NQueens_Backtracking
{
    internal class Program
    {
        // Entry point to test the N-Queens solution
        public static void Main()
        {
            int n = 8; // You can change this to any N
            int[,] board = new int[n, n];
            NQueens(board, 0);

        }

        // Recursive function to place queens
        public static void NQueens(int[,] board, int row)
        {
            if (row == board.GetLength(0))
            {
                PrintBoard(board);
                return;
            }

            for (int col = 0; col < board.GetLength(1); col++)
            {
                if (IsSafe(board, row, col))
                {
                    board[row, col] = 1;
                    NQueens(board, row + 1);
                    board[row, col] = 0; // backtrack
                }
            }
        }

        // Check if it's safe to place a queen at board[row, col]
        public static bool IsSafe(int[,] board, int row, int col)
        {
            // Check vertically
            for (int r = row - 1; r >= 0; r--)
                if (board[r, col] == 1) return false;

            // Check positive diagonal (top-left)
            for (int r = row - 1, c = col - 1; r >= 0 && c >= 0; r--, c--)
                if (board[r, c] == 1) return false;

            // Check negative diagonal (top-right)
            for (int r = row - 1, c = col + 1; r >= 0 && c < board.GetLength(1); r--, c++)
                if (board[r, c] == 1) return false;

            return true;
        }

        // Print the board configuration
        public static void PrintBoard(int[,] board)
        {
            Console.WriteLine("\n----------------------------------------------------");
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    Console.Write(board[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

    }
}
