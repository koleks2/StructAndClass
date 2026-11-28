using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass.Tasks
{
    internal class ArrayAndMathTasks
    {
        public static long GetRangeProduct(int start, int end)
        {
            if (start > end)
            {
                int temp = start;
                start = end;
                end = temp;
            }

            long product = 1;
            for (int i = start; i <= end; i++)
            {
                product *= i;
            }

            return product;
        }

        public static bool IsPrime(int number)
        {
            if (number < 2)
                return false;

            for (int i = 2; i * i <= number; i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        public static bool IsFibonacci(int number)
        {
            if (number < 0)
                return false;

            int a = 0;
            int b = 1;

            while (a < number)
            {
                int next = a + b;
                a = b;
                b = next;
            }

            return a == number;
        }

        public static bool IsFibonacciPrime(int number)
        {
            return IsFibonacci(number) && IsPrime(number);
        }

        public static void SortArray(int[] array, bool ascending)
        {
            if (array == null || array.Length < 2)
                return;

            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    bool needSwap = ascending
                        ? array[j] > array[j + 1]
                        : array[j] < array[j + 1];

                    if (needSwap)
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
        }

        public static void PrintArray(int[] array)
        {
            Console.WriteLine(string.Join(", ", array));
        }
    }
}