using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods_and_Functions
{
    internal class Program
    {
        //Basic Function
        static void message()
        {
            Console.WriteLine("Welcome to Our C# Program");
        }

        //Function Without Parameter
        static void add()
        {
            Console.WriteLine("\n---------- Functions Without Parameter--------------");
            int num1 = 10;
            int num2 = 30;
            int result = num1 + num2;
            Console.WriteLine("First Value is: " + num1);
            Console.WriteLine("Second Value is: " + num2);
            Console.WriteLine("Result: " + result);
        }

        //Function With Parameter

        //static void calculation(int val1, int val2)       //simple parameterized
        //{
        //    Console.WriteLine("-------- Function With Parameter -------------");
        //    Console.WriteLine("First Value is: " + val1);
        //    Console.WriteLine("Second Value is: " + val2);
        //    int sub = val1 - val2;
        //    Console.WriteLine($"Difference of given values is : {sub}");
        //}


        static void calculation(int val1=20, int val2 = 12)       //optional parameter
        {
            Console.WriteLine("\n-------- Function With Parameter -------------");
            Console.WriteLine("First Value is: " + val1);
            Console.WriteLine("Second Value is: " + val2);
            int sub = val1 - val2;
            Console.WriteLine($"Difference of given values is : {sub}");
        }

        static void show_info(String name, int age)
        {
            Console.WriteLine("\n-------- Function With defined Parameter -------------");

            //Console.WriteLine("Enter your Name: ");
            //string n = Console.ReadLine();
            //Console.WriteLine("Enter your age: ");
            //int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Your Name is : " + name);
            Console.WriteLine("Your Age is: " + age);
        }

        //Function With Returntype

        static int mul(int n1, int n2)
        {
            Console.WriteLine("\n-------- Function With ReturnType -------------");

            Console.WriteLine("First number is: "+n1);
            Console.WriteLine("Second number is: "+n2);
            int mul = n1 * n2;
            return mul;
        }

        static void Main(string[] args)
        {
            message();
            add();
            add();
            calculation();
            calculation(35, 10);
            Console.WriteLine("Enter your Name: ");
            string n = Console.ReadLine();
            Console.WriteLine("Enter your age: ");
            int a = int.Parse(Console.ReadLine());
            show_info(age: a, name: n);   //Defined Parameter
            int m = mul(10, 4);
            Console.WriteLine($"Product of given numbers is: {m}");
            Console.ReadLine();
        }
    }
}
