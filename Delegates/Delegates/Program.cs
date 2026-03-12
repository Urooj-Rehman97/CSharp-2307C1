using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    public delegate void calculation(int x, int y);
    internal class Program
    {
        public static void addition(int a, int b)
        {
            int result = a + b;
            Console.WriteLine("Addition of given number is: " + result);
        }

        //Subtraction
        public static void subtraction(int a, int b)
        {
            int result = a - b;
            Console.WriteLine("Subtraction of given number is: " + result);
        }

        //Multiplication
        public static void multiplication(int a, int b)
        {
            int result = a * b;
            Console.WriteLine("Multiplication of given number is: " + result);
        }

        //Division
        public static void division(int a, int b)
        {
            int result = a / b;
            Console.WriteLine("Division of given number is: " + result);
        }
        static void Main(string[] args)
        {
            calculation obj = new calculation(addition);
            //calculation obj1 = new calculation(subtraction);
            //calculation obj2 = new calculation(multiplication);
            //calculation obj3 = new calculation(division);
            //obj.Invoke(20, 10);
            //obj(20, 10);
            //obj = subtraction;
            //obj(10, 30);

            //Multicast Delegates
            obj += subtraction;
            obj += multiplication;
            obj += division;
            obj(20, 10);

            

            Console.ReadLine();
        }
    }
}
