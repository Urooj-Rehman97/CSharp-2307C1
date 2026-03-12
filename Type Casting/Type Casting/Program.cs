using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Type_Casting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TypeCasting
            // implicit typecasting
            // char to int to long to float to double

            int x = 'B';
            Console.WriteLine(x);

            //Explicit typecasting

            int num = (int) 34.7;
            Console.WriteLine(num);

            // Typecasting Method

            string str = "23";
            int num2 = Convert.ToInt32(str);
            Console.Write(num2);
            Console.ReadLine();

        }
    }
}
