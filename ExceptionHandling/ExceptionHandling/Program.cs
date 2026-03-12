using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    internal class Program
    {
        static void Main(string[] args)

        {
            try
            {
                Console.WriteLine("Enter first Value: ");
                int num1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter second Value: ");
                int num2 = int.Parse(Console.ReadLine());
                int result = num1 / num2;
                Console.WriteLine("Division of Given Number is: " + result);
            }catch(DivideByZeroException ex)
            {
                Console.WriteLine("Denominator cannot be Zero!!");
                Console.WriteLine(ex.Message);
            }
    
            Console.WriteLine("Statement 1");
            Console.WriteLine("Statement 2");
            Console.WriteLine("Statement 3");
            Console.WriteLine("Statement 4");
            Console.ReadLine();

        }
    }
}
