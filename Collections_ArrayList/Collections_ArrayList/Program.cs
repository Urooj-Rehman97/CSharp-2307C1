using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_ArrayList
{
    internal class Program
    {
        static void Main(string[] args)
        {
             ArrayList MyList = new ArrayList(2);

            //Console.WriteLine(MyList.Capacity);
            MyList.Add(101);
            MyList.Add("Abc");
            MyList.Add("Faculty");

            foreach(object a in MyList)
            {
                Console.WriteLine(a);
            }

            //Console.WriteLine(MyList[1]);

            MyList.Insert(2, 40000);

            Console.WriteLine("----------------------------------");

            foreach (object a in MyList)
            {
                Console.WriteLine(a);
            }

            //MyList.Remove(40000);
            MyList.RemoveAt(2);

            Console.WriteLine("----------------------------------");

            foreach (object a in MyList)
            {
                Console.WriteLine(a);

            }



            //HashTable

            Hashtable ht = new Hashtable();
            ht.Add("Id", 121);
            ht.Add("Name", "Urooj Rehman");
            ht.Add("Designation", "Faculty Member");

            Hashtable ht2 = new Hashtable()
            {
                {"RollNo", 1234 },
                {"StdName", "Abc" },
                {"BatchCode", "2307C1" }
            };

            Console.WriteLine("------- HashTable --------");
            foreach(object key in ht.Keys)
            {
                Console.WriteLine(key +": "+ht[key]);
            }

            Console.WriteLine("----------------------------------");

            Console.WriteLine(ht.Contains("Name"));
            Console.WriteLine(ht.Contains("Names"));
            Console.WriteLine(ht.ContainsValue("Abc"));

            Console.ReadLine();


        }
    }
}
