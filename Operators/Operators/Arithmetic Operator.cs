using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Arithmetic Operators
            Console.WriteLine("\n\nArithmetic Operators");

            int num1 = 12;
            int num2 = 23;
            Console.WriteLine("The sum of num1 and num2 is: "+(num1 + num2));
           Console.WriteLine("The sub of num1 and num2 is: "+(num1 - num2));
            Console.WriteLine("The multiplication of num1 and num2 is: "+(num1 * num2));
            Console.WriteLine("The divison of num1 and num2 is: "+(num1 / num2));

            Console.WriteLine("Enter your name: ");
          string name = Console.ReadLine();
            Console.WriteLine("How many batches do you have? ");
            string batches = Console.ReadLine();
            Console.Write("You have assigned 2 more batches now the count of batches is:  " + (Convert.ToInt32(batches) + 2));
       int newvalue = Convert.ToInt32(batches) + 2;
          //tring Interpolation
            Console.WriteLine($"Hello {name} we are assigning you 2 more batches now the count of batches you have: {newvalue}");


            //Assignment Operators
            Console.WriteLine("\n\nAssignment Operators");
            int number = 10;
            Console.WriteLine($"The given number is: {number}");
            number += 5;
            Console.WriteLine($"Now variable number contains: {number}");
            number -= 4;
            Console.WriteLine($"Now variable number contains: {number}");
            number *= 2;
            Console.WriteLine($"Now variable number contains: {number}");
            number /= 3;
            Console.WriteLine($"Now variable number contains: {number}");

            // Comparison Operators
            Console.WriteLine("\n\nComparison Operators");

            Console.WriteLine("Enter First Value: ");
            string value1 = Console.ReadLine();
            Console.WriteLine("Enter Second Value: ");
            string value2 = Console.ReadLine();
            int newvalue1 = Convert.ToInt32(value1);
            int newvalue2 = Convert.ToInt32(value2);
            if(newvalue1 > newvalue2)
            {
                Console.WriteLine("value1 is greaterthan value2");
            }
            else if(newvalue1 < newvalue2)
            {
                Console.WriteLine("value1 is lessthan value2");

            }else if(newvalue1 == newvalue2)
            {
                Console.WriteLine("value1 is equal to value2");

            }

            // Logical Operators
            Console.WriteLine("\n\nLogical Operators");
            //AND Operator

            Console.WriteLine(false && true);

            //OR Operator
            Console.WriteLine(true || true);

            Console.WriteLine(!true);

            //Decision Making statement/ Conditional statement 
            // if
            //if else
            //if else if / multiple ifs
            // switch case

            int age = 23;
            switch (age)
            {
                case 10:
                case 11:
                case 12:
                case 13:
                case 14:
                case 15:

                    Console.WriteLine("You are too young");
                    break;

                case 18:
                    Console.WriteLine("You are eligible");
                    break;

                case 45:
                    Console.WriteLine("You are not eligible");
                    break;
                default:
                    Console.WriteLine("Sorry! you are too Old");
                    break;
            }
            





            Console.ReadLine();
        }
    };
}
