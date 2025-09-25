using System;

namespace Assignment5._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SolveProblem1();
            SolveProblem2();

            Console.WriteLine("\nAll problems solved. Press any key to exit.");
            Console.ReadKey();
        }

        // Problem 1: Display digits using recursion
        static void SolveProblem1()
        {
            Console.WriteLine("=== Problem 1: Display Digits Using Recursion ===");
            Console.Write("Input any number: ");
            int num = int.Parse(Console.ReadLine() ?? "0");

            Console.Write($"The digits in the number {num} are: ");
            PrintDigits(num);
            Console.WriteLine("\n");
        }

        static void PrintDigits(int num)
        {
            if (num == 0) return;
            PrintDigits(num / 10);
            Console.Write(num % 10 + " ");
        }

        // Problem 2: Sum of right diagonal of a matrix
        static void SolveProblem2()
        {
            Console.WriteLine("=== Problem 2: Sum of Right Diagonal of Matrix ===");
            Console.Write("Input the size of the square matrix: ");
            int size = int.Parse(Console.ReadLine() ?? "0");

            int[,] matrix = new int[size, size];

            Console.WriteLine("Input elements in the matrix:");
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write($"element - [{i}],[{j}] : ");
                    matrix[i, j] = int.Parse(Console.ReadLine() ?? "0");
                }
            }

            Console.WriteLine("\nThe matrix is:");
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }

            int sum = 0;
            for (int i = 0; i < size; i++)
            {
                sum += matrix[i, size - 1 - i]; // right diagonal element
            }

            Console.WriteLine($"\nAddition of the right diagonal elements is: {sum}\n");
        }
    }
}
