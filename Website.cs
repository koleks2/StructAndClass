using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class Website
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Description { get; set; }
        public string Ip { get; set; }

        public void InputData()
        {
            Console.Write("Enter name: ");
            Name = Console.ReadLine();

            Console.Write("Enter path: ");
            Path = Console.ReadLine();

            Console.Write("Enter description: ");
            Description = Console.ReadLine();

            Console.Write("Enter IP: ");
            Ip = Console.ReadLine();
        }

        public void PrintData()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Path: " + Path);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("IP: " + Ip);
        }
    }
}