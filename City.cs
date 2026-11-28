using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class City
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public int Population { get; set; }
        public string PhoneCode { get; set; }
        public string[] Districts { get; set; }

        public City()
        {
            Name = "";
            Country = "";
            Population = 0;
            PhoneCode = "";
            Districts = new string[0];
        }

        public City(string name, string country, int population, string phoneCode, string[] districts)
        {
            Name = name;
            Country = country;
            Population = population;
            PhoneCode = phoneCode;
            Districts = districts;
        }

        public void InputData()
        {
            Console.Write("City: ");
            Name = Console.ReadLine();

            Console.Write("Country: ");
            Country = Console.ReadLine();

            Console.Write("Population: ");
            Population = int.Parse(Console.ReadLine());

            Console.Write("Phone code: ");
            PhoneCode = Console.ReadLine();

            Console.Write("Districts: ");
            Districts = Console.ReadLine().Split(',');
        }

        public void PrintInfo()
        {
            Console.WriteLine(Name);
            Console.WriteLine(Country);
            Console.WriteLine(Population);
            Console.WriteLine(PhoneCode);
            Console.WriteLine(string.Join(", ", Districts));
        }
    }
}