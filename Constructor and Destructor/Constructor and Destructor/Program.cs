using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor_and_Destructor
{
    internal class Program
    {
        class myclass
        {
            public int Id;
            public string Name;

            //Default Constructor
            //public myclass()
            //{
            //    Console.WriteLine("---- Construtor Invokes!! ----");
            //}

            //Parameterized Constructor

            public myclass(int Id, String Name)
            {
                this.Id = Id;
                this.Name = Name;
            }

            public void getdata()
            {
                Console.WriteLine("Emp Id is: "+this.Id);
                Console.WriteLine("Emp Id is: "+this.Name);
            }

            ~myclass()
            {
                Console.WriteLine("Destructor Invokes!!");
            }
           
            
        }
        static void Main(string[] args)
        {
            myclass abc = new myclass(121, "abc");
            abc.getdata();
            Console.WriteLine("------- * -------");
            myclass xyz = new myclass(122, "xyz");
            xyz.getdata();
      

        }
    }
}
