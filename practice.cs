//using StructAndClass.Tasks;
//using System;

//namespace StructAndClass
//{
//    internal class practice
//    {
//        static void Main(string[] args)
//        {
//            // task 1-2-3
//            /*
//            Console.WriteLine(ArrayAndMathTasks.GetRangeProduct(1, 5));
//            Console.WriteLine(ArrayAndMathTasks.IsFibonacciPrime(5));

//            int[] nums = { 4, 1, 9, 2 };
//            ArrayAndMathTasks.SortArray(nums, true);
//            ArrayAndMathTasks.PrintArray(nums);
//            */

//            // task 4
//            /*
//            City city = new City("Kyiv", "Ukraine", 3000000, "044", new string[] { "Center", "Podil" });
//            city.Name = "Odesa";
//            Console.WriteLine(city.Name);
//            city.PrintInfo();
//            */
//            // task 5
//            /*
//            Employee emp = new Employee("Alex", new DateTime(2000, 1, 1), "12345", "a@test.com", "Dev", "Code");
//            emp.Position = "Senior Dev";
//            Console.WriteLine(emp.Position);
//            emp.PrintInfo();
//            */
//            // task 6
//            /*
//            Airplane plane = new Airplane("Boeing 737", "Boeing", 2018, "Passenger");
//            plane.Year = 2022;
//            Console.WriteLine(plane.Year);
//            plane.PrintInfo();
//            */
//            // task 7
//            /*
//            int[,] mData = { { 3, 8 }, { 1, 6 } };
//            Matrix matrix = new Matrix(mData);
//            matrix.PrintInfo();
//            Console.WriteLine(matrix.GetMax());
//            Console.WriteLine(matrix.GetMin());
//            */
//            // task 8
//            Vector v1 = new Vector(new double[] { 1, 2, 3 });
//            Vector v2 = new Vector(new double[] { 4, 5 });
//            v1.Add(v2).Print();
//            v1.Subtract(v2).Print();
//            Console.WriteLine(v1.DotProduct(v2));

//            double[,] a2 = { { 1, 2 }, { 3, 4 } };
//            double[,] b2 = { { 5, 6 }, { 7, 8 } };
//            double[,] sum2 = v1.Add(a2, b2);
//            Console.WriteLine(sum2[0, 0] + " " + sum2[0, 1]);
//            Console.WriteLine(sum2[1, 0] + " " + sum2[1, 1]);
//            Console.WriteLine(v1.DotProduct(a2, b2));
//        }
//    }
//}