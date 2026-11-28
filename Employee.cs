using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class Employee
    {
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Position { get; set; }
        public string Duties { get; set; }

        public Employee()
        {
            FullName = "";
            BirthDate = DateTime.Now;
            Phone = "";
            Email = "";
            Position = "";
            Duties = "";
        }

        public Employee(string fullName, DateTime birthDate, string phone, string email, string position, string duties)
        {
            FullName = fullName;
            BirthDate = birthDate;
            Phone = phone;
            Email = email;
            Position = position;
            Duties = duties;
        }

        public void InputData()
        {
            Console.Write("Full name: ");
            FullName = Console.ReadLine();

            Console.Write("Birth date: ");
            BirthDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Phone: ");
            Phone = Console.ReadLine();

            Console.Write("Email: ");
            Email = Console.ReadLine();

            Console.Write("Position: ");
            Position = Console.ReadLine();

            Console.Write("Duties: ");
            Duties = Console.ReadLine();
        }

        public void PrintInfo()
        {
            Console.WriteLine(FullName);
            Console.WriteLine(BirthDate.ToShortDateString());
            Console.WriteLine(Phone);
            Console.WriteLine(Email);
            Console.WriteLine(Position);
            Console.WriteLine(Duties);
        }
    }
}