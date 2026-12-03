using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class HomeWork
    {
        static void Main(string[] args)
        {
            // task 1
            /*
            Square.PrintSquare(4, '#');
            */

            // task 2
            /*
            Console.WriteLine(Palindrome.IsPalindrome(1221));
            Console.WriteLine(Palindrome.IsPalindrome(7854));
            */

            // task 3
            /*
            int[] res = ArrayFilter.FilterArray(
                new int[] { 1, 2, 6, -1, 88, 7, 6 },
                new int[] { 6, 88, 7 }
            );
            Console.WriteLine(string.Join(" ", res));
            */

            // task 4
            /*
            Website site = new Website();
            site.Name = "Site";
            site.Path = "https://Kakoy-toTamsite.com";
            site.Description = "Test";
            site.Ip = "127.0.0.2";
            site.PrintData();
            */

            // task 5
            /*
            Magazine mag = new Magazine();
            mag.Name = "Mag";
            mag.Year = 2020;
            mag.Description = "News";
            mag.Phone = "12345";
            mag.Email = "mag@mail.com";
            mag.PrintData();
            */

            // task 6
            /*
            Store store = new Store();
            store.Name = "Shop";
            store.Address = "Main st";
            store.Description = "Food";
            store.Phone = "54321";
            store.Email = "shop@mail.com";
            store.PrintData();
            */

            // task 7
            Reservoir r = new Reservoir(100, "Steel", false);
            r.Fill(120);
            r.Empty(30);
            r.Empty();
        }
    }
}
