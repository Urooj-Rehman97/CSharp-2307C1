using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPs_Class_and_Object_
{
    internal class Student

    {
        public string Std_name ;
        public int Std_age ;
        public string batch_code;

        public void display_info()
        {
            Console.WriteLine("Enter Your Name: ");
            string Std_name = Console.ReadLine();
            Console.WriteLine("Enter Your Age");
            int Std_age = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter your Batch_Code: ");
            String batch_code = Console.ReadLine();
            Console.WriteLine("\n\n----- Student Details -----");
            Console.WriteLine("Student Name: "+Std_name);
            Console.WriteLine("Student Age: "+Std_age);
            Console.WriteLine("Batch_Code: "+batch_code);
        }
    }
}
