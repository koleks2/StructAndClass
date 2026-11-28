using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass.User
{
    internal class User
    {
        private const string planet = "Earth";
        private static int nextId = 1;

        private readonly int id;
        private string username;
        private string email;
        private readonly DateTime registrationDate;
        private DateTime birthDate;

        public User ()
        {
            username = "";
            email = "";
            registrationDate = new System.DateTime();
            birthDate = new System.DateTime();
        }

        public User(string username, string email, DateTime registrationDate, DateTime birthDate, int id)
        {
            this.username = username;
            this.email = email;
            this.registrationDate = registrationDate;
            this.birthDate = birthDate;
            this.id = nextId++;
        }

        public static string GetPlanete()
        {
            return planet;
        }

        public void PrintUserInfo()
        {
            Console.WriteLine($"{id}. {username}\n{email}\n{registrationDate}\n{birthDate}\nPlanete: {planet}");
        }
    }
}
