using System;

namespace StructAndClass.User
{
    internal struct Date
    {
        public int day;
        public int month;
        public int year;

        public void PrintDate()
        {
            Console.WriteLine($"{day}.{month}.{year}.");
        }
    }
}