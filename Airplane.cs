using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class Airplane
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public int Year { get; set; }
        public string Type { get; set; }

        public Airplane()
        {
            Name = "";
            Manufacturer = "";
            Year = 0;
            Type = "";
        }

        public Airplane(string name, string manufacturer)
        {
            Name = name;
            Manufacturer = manufacturer;
            Year = 2020;
            Type = "Passenger";
        }

        public Airplane(string name, string manufacturer, int year, string type)
        {
            Name = name;
            Manufacturer = manufacturer;
            Year = year;
            Type = type;
        }

        public void InputData()
        {
            Console.Write("Name: ");
            Name = Console.ReadLine();

            Console.Write("Manufacturer: ");
            Manufacturer = Console.ReadLine();

            Console.Write("Year: ");
            Year = int.Parse(Console.ReadLine());

            Console.Write("Type: ");
            Type = Console.ReadLine();
        }

        public void InputData(string name, string manufacturer, int year, string type)
        {
            Name = name;
            Manufacturer = manufacturer;
            Year = year;
            Type = type;
        }

        public void PrintInfo()
        {
            Console.WriteLine(Name + " " + Manufacturer + " " + Year + " " + Type);
        }

        public void PrintInfo(string label)
        {
            Console.WriteLine(label + ": " + Name + " " + Manufacturer + " " + Year + " " + Type);
        }
    }
}