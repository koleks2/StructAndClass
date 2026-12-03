using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class Magazine
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public string Description { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public void InputData()
        {
            Console.Write("Enter name: ");
            Name = Console.ReadLine();

            Console.Write("Enter year: ");
            Year = int.Parse(Console.ReadLine());

            Console.Write("Enter description: ");
            Description = Console.ReadLine();

            Console.Write("Enter phone: ");
            Phone = Console.ReadLine();

            Console.Write("Enter email: ");
            Email = Console.ReadLine();
        }

        public void PrintData()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine($"Year: {Year}");
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Phone: " + Phone);
            Console.WriteLine("Email: " + Email);
        }
    }
}