using System;

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Здесь массивы заданий 1-4
            int[] fib = new int[8];
            fib[0] = 0;
            fib[1] = 1;
            for (int i = 2; i < fib.Length; i++)
                fib[i] = fib[i - 1] + fib[i - 2];

            string[] months = {
                "January", "February", "March", "April",
                "May", "June", "July", "August",
                "September", "October", "November", "December"
            };

            int[,] matrix = new int[3, 3];
            for (int row = 0; row < 3; row++)
                for (int col = 0; col < 3; col++)
                    matrix[row, col] = (int)Math.Pow(col + 2, row + 1);

            double[][] jagged = new double[3][];
            jagged[0] = new double[] { 1, 2, 3, 4, 5 };
            jagged[1] = new double[] { Math.E, Math.PI };
            jagged[2] = new double[4];
            for (int i = 0; i < 4; i++)
                jagged[2][i] = Math.Log10(Math.Pow(10, i));

            // массивы для заданий 5 и 6.
            int[] array = { 1, 2, 3, 4, 5 };
            int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };

            Array.Copy(array, 0, array2, 2, 3);
            Console.WriteLine("array2 после копирвания: " + string.Join(", ", array2));

            string[] sample = { "", "" };
            Array.Resize(ref sample, sample.Length * 2);
            Console.WriteLine("array после копирвания: " + string.Join(", ", sample));
        }
    }
}