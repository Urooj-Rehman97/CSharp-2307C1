using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic_Collections
{
    internal class Program

    {
        static void Main(string[] args)
        {
            //Generic Collections
            //LIST Collection
            List<int> list1 = new List<int>();
            list1.Add(23);
            list1.Add(98);
            list1.Add(22);
            list1.Add(34);

            Console.WriteLine("-------- List Collection --------");
            foreach (int item in list1)
            {
                Console.WriteLine(item);
            }

            list1.Sort();
            Console.WriteLine("------- Sorted List -------");
            foreach (int item in list1)
            {
                Console.WriteLine(item);
            }
            list1.Reverse();

            Console.WriteLine("------- Sorted List in descending Order-------");
            foreach (int item in list1)
            {
                Console.WriteLine(item);
            }

            list1.Remove(98);
            Console.WriteLine("------------------------");
            foreach (int item in list1)
            {
                Console.WriteLine(item);
            }

            list1.AddRange(list1);
            list1.Insert(1, 56);
            Console.WriteLine("------------------------");
            foreach (int item in list1)
            {
                Console.WriteLine(item);
            }

            //Dictionary Collections
            Dictionary<string, string> mydic = new Dictionary<string, string>();
            mydic.Add("Volume", "Sound");
            mydic.Add("Absence", "Unavailability");
            mydic.Add("Borrow", "to take something");

            Console.WriteLine("--------- Dictionary ------------");
            foreach (KeyValuePair<string, string> keys in mydic)
            {
                Console.WriteLine("Word: "+keys.Key+" -- Meaning: "+keys.Value);
            }

            Console.WriteLine("\n---------------------------------\n");

            foreach (var key in mydic.Keys)
            {
                Console.WriteLine("Word: "+key+" -- Meaning: " + mydic[key]);
            }

            Console.ReadLine();

        }
    }
}
