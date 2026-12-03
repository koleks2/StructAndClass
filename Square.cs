using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class Square
    {
        public static void PrintSquare(int length, char symbol)
        {
            for (int i = 0; i < length; i++)
            {
                for (int j = 0; j < length; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
        }
    }
}