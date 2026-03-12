using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPs_Class_and_Object_
{
    internal class Program
    {

        class Employee
        {
            public int EmpId;
            public string EmpName;

            //Set Employee details
            public void setEmp(int EmpId, string EmpName )
            {
                this.EmpId = EmpId;
                this.EmpName = EmpName;
            }

            //Get employee id

            public int getEmpId()
            {
                return this.EmpId; 
            }

            //Get employee name

            public string getEmpName()
            {
                return this.EmpName;
            }





        }
        //NonStatic / Instance Methods
        public void show()
        {
            Console.WriteLine("---- Learning OOPs Concept in C# ------");
        }
        static void Main(string[] args)
        {

            //Program obj = new Program();
            //obj.show();

            //StudentClass
            //Student std = new Student();
            //std.display_info();

            //PlayerClass

            //Player first = new Player();
            //first.details();
            //Console.WriteLine("Enter your current Weight: ");
            //first.update_weight();
            //first.details();

            Employee emp1 = new Employee();
            emp1.setEmp(12, "Abc");
            Console.WriteLine("Your Emp Id is: "+emp1.getEmpId());
            Console.WriteLine("Your Name is: "+emp1.getEmpName());




            Console.ReadLine();


        }
    }
}
