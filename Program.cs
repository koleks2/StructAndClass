//using System;
//using System.Runtime.ExceptionServices;
//using StructAndClass.User;

//namespace StructAndClass
//{
//    internal class Program
//    {
//        static void ChangeValue(Person p)
//        {
//            p.name = "John Doe";
//            //p = new Person("John Doe", 15);
//        }

//        static void ChangeValueType(ref int value)
//        {
//            value = 12;
//        }

//        static void ChangeRefValue(ref Person p)
//        {
//            p = new Person("John Doe", 15);
//        }

//        static void InitNumber(out int number)
//        {
//            number = 10;
//        }

//        static void InitPerson(out Person p)
//        {
//            p = new Person("Stean Stepanovych", 23);
//        }

//        static void PrintNumbers(bool reverse, params int[] numbers)
//        {
//            int[] arr = reverse ? numbers.Reverse().ToArray() : numbers;
//            foreach (int i in numbers)
//            {
//                Console.WriteLine(i);
//            }

//            static void Main(string[] args)
//            {



//                //int? number = null;
//                //DateTime? dt = null;

//                //PrintNumbers(true, 2, 5, 8, 123, 2347, 228, 12346, 12);
//                //PrintNumbers(false, 2, 5, 8, 123, 2347, 228, 12346, 12);

//                //int num;

//                //InitNumber(out num);
//                //Console.WriteLine(num);

//                //int value = 10;

//                //ChangeValueType(ref value);
//                //Console.WriteLine(value);

//                //Person p = new Person("Anton Antnoiych", 23);

//                //ChangeRefValue(ref p);

//                //Console.WriteLine(p.name);
//                //Console.WriteLine(p.age);

//                //ChangeValue(p);

//                //Console.WriteLine(p.name);

//                //User.User user = new User.User();

//                //user.PrintUserInfo();

//                //User.User.GetPlanete();
//            }
//        }
//    }
//}