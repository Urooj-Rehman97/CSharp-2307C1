using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    //abstraction without abstract Keyword
    class employee
    {
        public int e_id;
        public string e_name;
        public double Grosspay;   //Basicpay + allowance(travelling/house rent/ mobile)

        public employee(int e_id, string e_name, double grosspay)
        {
            this.e_id = e_id;
            this.e_name = e_name;
            this.Grosspay = grosspay;
        }

        private void calculatesalary()
        {
            double netsalary;
            double taxdeduction = 0.1;
            if(this.Grosspay > 40000)
            {
                netsalary = Grosspay - (taxdeduction * Grosspay);
                Console.WriteLine("Your Salary is: "+netsalary);
            }
            else
            {
                Console.WriteLine("Your Salary is: "+Grosspay);
            }

        }

        public void showemployeedetails()
        {
            Console.WriteLine("Emp_Id: "+this.e_id);
            Console.WriteLine("Emp_Name: "+this.e_name);
            this.calculatesalary();
        }

    }

    //Abstract Class and Abstract Method

    abstract class person
    {
        public string name;

        public abstract void show();
       

    }
    class child: person
    {
       public override void show()
        {
            Console.WriteLine("Person's Name: "+this.name);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            employee person1 = new employee(121, "Abc", 50000);
            person1.showemployeedetails();
            Console.WriteLine("------ Abstract Class -------");
            child obj1 = new child();
            obj1.name = "Urooj Rehman";
            obj1.show();
            Console.ReadLine();
        }
    }
}

