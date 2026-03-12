using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Loops
            while Loop

            Console.WriteLine("\n\nwhile Loop");
            int i = 0;
            while (i < 10)
            {
                Console.WriteLine(i + 1);
                i++;
            }


            //Do-While Loop
            Console.WriteLine("\n\nDo-While Loop");
            int j = 0;
            do
            {

                Console.WriteLine(j);
                j++;
                ;
            } while (j <= 10);

            //for loop
            Console.WriteLine("\n\nFor Loop");
            for (int m = 10; m >= 1; m--)
            {
                Console.WriteLine(m);
            }
            //Even Number/ Odd Number

            //Re-asigning input program
            string Confirm;
            do
            {

                Console.WriteLine("Enter any Number: ");
                string num = Console.ReadLine();
                int num1 = Convert.ToInt32(num);
                for (int n = 0; n <= num1; n++)
                {
                    if (n % 2 == 0)
                    {
                        Console.WriteLine(n);
                    }
                }

                Console.WriteLine("Do you want to Continue? yes/no");
                Confirm = Console.ReadLine().ToLower();
            } while (Confirm == "yes");
            Console.ReadLine();

            while (true)
            {
                Console.WriteLine("Enter any Number: ");
                string num = Console.ReadLine();
                int num1 = Convert.ToInt32(num);
                for (int n = 0; n <= num1; n++)
                {
                    if (n % 2 == 0)
                    {
                        Console.WriteLine(n);
                    }
                }

                Console.WriteLine("Do you want to Continue? yes/no");
                Confirm = Console.ReadLine().ToLower();
                if(Confirm == "yes")
                {
                    continue;
                }
                else
                {
                    break;
                }
            }

            //Continue and break statement

            for (int v = 0; v < 10; v++)
            {
                if (v == 3)
                {
                    Console.WriteLine("Three");
                    //continue;
                    break;
                }
                Console.WriteLine(v);
            }
            Console.ReadLine();

        }
        }
    }

