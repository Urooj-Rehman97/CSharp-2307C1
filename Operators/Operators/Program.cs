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
            // Console.Write("You have assigned 2 more batches now the count of batches is:  " + (Convert.ToInt32(batches) + 2));
            int newvalue = Convert.ToInt32(batches) + 2;
            // String Interpolation
            Console.WriteLine($"Hello {name} we are assigning you 2 more batches now the count of batches you have: {newvalue}");


            Console.ReadLine();
        }
    };
}
