using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    internal class Program
    {
        class person
        {
            private string name;
            private int age;

            public void setName(string name)
            {
                if (string.IsNullOrEmpty(name))
                {

                }
                else
                {
                    this.name = name;

                }
            }
            public void setAge(int age)
            { 
                if(age > 0) {

                    this.age = age;

                }
                else
                {

                }
            }

            public void getName()
            {
                if (string.IsNullOrEmpty(this.name))
                {
                    Console.WriteLine("Name is Required");
                }
                else
                {
                    Console.WriteLine("Your Name is: " + this.name);

                }
            }

            public void getAge()
            {
                if (this.age > 0)
                {
                    Console.WriteLine("Your Age is: " + this.age);
                }
                else
                {
                    Console.WriteLine("Age should not be negative or zero");
                }
            }

        }
        static void Main(string[] args)
        {
            person p = new person();
            p.setName("Abc");
            p.setAge(23);
            p.getName();
            p.getAge();

            Console.ReadLine();

        }
    }
}
