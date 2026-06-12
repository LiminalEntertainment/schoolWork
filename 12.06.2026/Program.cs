using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12._06._2026
{
    internal class Program
    {
        static void Sum(int[,] matrix, int x, int y)
        {
            int m = 0;
            foreach (int i in matrix)
            {
                m += i;
            }
            Console.WriteLine($"sum: {m}");
        }

        static void Max(int x, int y, int[,] matrix)
        {
            int[] maxes = new int[y]; 
            int max = 0;
            for (int j = 0; j < y; j++)
            {
                for (int i = 0; i < x; i++)
                {
                    if (max < matrix[i, j])
                    {
                        max = matrix[i, j];
                    }
                }
                maxes[j] = max;
                max = 0;
            }
            foreach (int i in maxes)
            {
                Console.Write($"{i} ");
            }
        }

        static void DSum(int n, int[,] matrix2)
        {
            int dsum = 0;
            for (int i = 0; i < n; i++)
            {
                dsum += matrix2[i, i];
            }
            Console.WriteLine(dsum);
        }

        static void Evens(int n, int[,] matrix2)
        {
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (j > i)
                    {
                        Console.Write($"{matrix2[i, j]} ");
                        int num = matrix2[i, j];
                        if (num % 2 == 0)
                        {
                            count++;
                        }
                    }
                    else
                    {
                        Console.Write("  ");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine($"evens: {count}");
        }

        static void ColumnSwap(int n, int[,] matrix2)
        {
            for (int i = 0; i < n; i++)
            {
                int temp = matrix2[i, 0];
                matrix2[i, 0] = matrix2[i, n - 1];
                matrix2[i, n - 1] = temp;
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{matrix2[i, j]} ");
                }
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            Random rng = new Random();
            int x = int.Parse(Console.ReadLine());
            int y = int.Parse(Console.ReadLine());
            int[,] matrix = new int[x, y];

            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    matrix[i, j] = rng.Next(0, 10);
                }
            }

            for (int i = 0; i < x; i++)
            {
                int sum = 0;
                for (int j = 0; j < y; j++)
                {
                   sum += matrix[i, j];
                   Console.Write($"{matrix[i, j]} ");
                }
                Console.Write(sum);
                Console.WriteLine();
            }

            Max(x, y, matrix);
            Sum(matrix, x, y);

            int n = int.Parse(Console.ReadLine());
            int[,] matrix2 = new int[n, n];

            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    matrix2[i, j] = rng.Next(0, 10);
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{matrix2[i, j]} ");
                }
                Console.WriteLine();
            }

            DSum(n, matrix2);
            Evens(n, matrix2);
            ColumnSwap(n, matrix2);
        }
    }
}
