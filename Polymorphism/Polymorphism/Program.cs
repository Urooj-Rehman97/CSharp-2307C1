using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Program
    {

        //static polymorphism (Compiled time Polymorphism)
        //Operator Overloading
        class member
        {
            public string name;

          

            public void getname()
            {
                Console.WriteLine(this.name);
            }

            public static member operator +(member obj1, member obj2)
            {
                member obj3 = new member();

                obj3.name = obj1.name + obj2.name;
                return obj3;

            }
        }

        //method overloading

        public static void add()
        {
            int a = 12;
            int b = 23;
            int c = a + b;
            Console.WriteLine(c);
        } 

        public static void add(int x, int y)
        {
            int z = x + y;
            Console.WriteLine(z);
        }
        //Dynamic Polymorphism (Runtime Polymorphism)
        //Method overriding

        class parent
        {
            public virtual void  show()
            {
                Console.WriteLine("This is PARENT method");
            }
        }

        class child : parent
        {
            public override void show()
            {
                Console.WriteLine("This is CHILD method");
            }
        }

        //method overriding end
        static void Main(string[] args)
        {

            member obj1 = new member();
            obj1.name = "Urooj";
            obj1.getname();

            member obj2 = new member();
            obj2.name = " Rehman";
            obj2.getname();

            member obj3 = new member();
            obj3 = obj1 +obj2;
            obj3.getname();

            add();
            add();
            add(23, 6);

            child c = new child();
            parent c1 = new child();
            c.show();
            c1.show();
            Console.ReadLine();






        }
    }
}
