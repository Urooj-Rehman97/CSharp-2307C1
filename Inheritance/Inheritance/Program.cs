using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Program
    {
        class employee
        {
            public int EmpId;
            public string EmpName;
            public int EmpContactNo;
            public string EmpEmail;
             
            public void show()
            {
                Console.WriteLine("Parent Class!!");
            }

        }

        class visitingemployee : permanentemployee
        {
            public int visitingSalary;
            public int visitingHours;

            public void setname(string EmpName)
            {
                this.EmpName = EmpName;
                Console.WriteLine("Emp Name : "+this.EmpName);
            }

            public void show1()
            {
                Console.WriteLine("Visiting Employee!!");
            }
        }

        class permanentemployee : employee
        {
            public int permanentSalary;
            public int PermanentHours;

            public void show2()
            {
                Console.WriteLine("Permanent Employee");

            }
        }


        static void Main(string[] args)
        {
            permanentemployee abc = new permanentemployee();
            visitingemployee xyz = new visitingemployee();
            xyz.show();
            xyz.show2();
            xyz.setname("Urooj Rehman");
            Console.ReadLine();
            
            
        }
    }
}
