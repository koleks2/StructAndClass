using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class Vector
    {
        public double[] Arr { get; set; }

        public Vector()
        {
            Arr = new double[0];
        }

        public Vector(double[] arr)
        {
            Arr = arr;
        }

        public Vector Add(Vector other)
        {
            int len = Math.Max(Arr.Length, other.Arr.Length);
            double[] res = new double[len];
            for (int i = 0; i < len; i++)
            {
                double a = i < Arr.Length ? Arr[i] : 0;
                double b = i < other.Arr.Length ? other.Arr.Length > i ? other.Arr[i] : 0 : 0;
                res[i] = a + b;
            }
            return new Vector(res);
        }

        public Vector Subtract(Vector other)
        {
            int len = Math.Max(Arr.Length, other.Arr.Length);
            double[] res = new double[len];
            for (int i = 0; i < len; i++)
            {
                double a = i < Arr.Length ? Arr[i] : 0;
                double b = i < other.Arr.Length ? other.Arr[i] : 0;
                res[i] = a - b;
            }
            return new Vector(res);
        }

        public double DotProduct(Vector other)
        {
            int len = Math.Min(Arr.Length, other.Arr.Length);
            double sum = 0;
            for (int i = 0; i < len; i++)
            {
                sum += Arr[i] * other.Arr[i];
            }
            return sum;
        }

        public double[,] Add(double[,] a, double[,] b)
        {
            int r = Math.Max(a.GetLength(0), b.GetLength(0));
            int c = Math.Max(a.GetLength(1), b.GetLength(1));
            double[,] res = new double[r, c];
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    double va = (i < a.GetLength(0) && j < a.GetLength(1)) ? a[i, j] : 0;
                    double vb = (i < b.GetLength(0) && j < b.GetLength(1)) ? b[i, j] : 0;
                    res[i, j] = va + vb;
                }
            }
            return res;
        }

        public double[,] Subtract(double[,] a, double[,] b)
        {
            int r = Math.Max(a.GetLength(0), b.GetLength(0));
            int c = Math.Max(a.GetLength(1), b.GetLength(1));
            double[,] res = new double[r, c];
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    double va = (i < a.GetLength(0) && j < a.GetLength(1)) ? a[i, j] : 0;
                    double vb = (i < b.GetLength(0) && j < b.GetLength(1)) ? b[i, j] : 0;
                    res[i, j] = va - vb;
                }
            }
            return res;
        }

        public double DotProduct(double[,] a, double[,] b)
        {
            int r = Math.Min(a.GetLength(0), b.GetLength(0));
            int c = Math.Min(a.GetLength(1), b.GetLength(1));
            double sum = 0;
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    sum += a[i, j] * b[i, j];
                }
            }
            return sum;
        }

        public void Print()
        {
            Console.WriteLine(string.Join(", ", Arr));
        }
    }
}