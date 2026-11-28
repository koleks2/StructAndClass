using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class Matrix
    {
        public int[,] Data { get; set; }

        public Matrix()
        {
            Data = new int[2, 2];
        }

        public Matrix(int rows, int cols)
        {
            Data = new int[rows, cols];
        }

        public Matrix(int[,] data)
        {
            Data = data;
        }

        public void InputData()
        {
            for (int i = 0; i < Data.GetLength(0); i++)
            {
                for (int j = 0; j < Data.GetLength(1); j++)
                {
                    Data[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }

        public void InputData(int[,] newData)
        {
            Data = newData;
        }

        public void PrintInfo()
        {
            for (int i = 0; i < Data.GetLength(0); i++)
            {
                for (int j = 0; j < Data.GetLength(1); j++)
                {
                    Console.Write(Data[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        public void PrintInfo(string title)
        {
            Console.WriteLine(title);
            PrintInfo();
        }

        public int GetMax()
        {
            int max = Data[0, 0];
            for (int i = 0; i < Data.GetLength(0); i++)
            {
                for (int j = 0; j < Data.GetLength(1); j++)
                {
                    if (Data[i, j] > max)
                        max = Data[i, j];
                }
            }
            return max;
        }

        public int GetMax(int row)
        {
            int max = Data[row, 0];
            for (int j = 1; j < Data.GetLength(1); j++)
            {
                if (Data[row, j] > max)
                    max = Data[row, j];
            }
            return max;
        }

        public int GetMin()
        {
            int min = Data[0, 0];
            for (int i = 0; i < Data.GetLength(0); i++)
            {
                for (int j = 0; j < Data.GetLength(1); j++)
                {
                    if (Data[i, j] < min)
                        min = Data[i, j];
                }
            }
            return min;
        }

        public int GetMin(int row)
        {
            int min = Data[row, 0];
            for (int j = 1; j < Data.GetLength(1); j++)
            {
                if (Data[row, j] < min)
                    min = Data[row, j];
            }
            return min;
        }
    }
}