using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPs_Class_and_Object_
{
    internal class Player
    {
        public string Name = "Player1";
        public int weight = 45;

        public void details()
        {
            Console.WriteLine("\n\n---- Player's Details ----");
            Console.WriteLine("Player Name: " + Name);
            Console.WriteLine("Weight is: "+weight);
        }

        public void update_weight()
        {
            int w = int.Parse(Console.ReadLine());
            weight = w;
        }
    }
}
