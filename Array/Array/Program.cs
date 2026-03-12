using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Single dimensional Array
            int[] age = { 23, 45, 67, 28 };
            int[] codes = new int[] { 4567, 6789, 7869,2110};
            string[] name = new string[8] ;
            Console.WriteLine("Length of array age is: "+age.Length);
            name[0] = "Urooj Rehman";
            Console.WriteLine("Age at indexing 1: "+age[1]);

            // Accessing array using for Loop
            Console.WriteLine("\n\nAccessing array using for Loop");
            for(int i =0; i<age.Length; i++)
            {
                Console.WriteLine(age[i]);
            }
            //Accessing array using foreach Loop

            //foreach(DataType variablename in arrayname)
            Console.WriteLine("\n\nAccessing array using foreach Loop");
            foreach (int value in codes)
            {
                Console.WriteLine(value);
            }

            //Multi_dimensional Array

            int[ , ] num = { { 1, 2, 3 }, { 5, 6, 7 } };
            Console.WriteLine("Array Num: "+num[0,2]);
            //Accessing multidimensional array using foreach Loop
            foreach (int num1 in num)
            {
                Console.WriteLine(num1);
            }
            //int[] newage = age.Sort();

            // MultiDimesional Rectangular array
            Console.WriteLine("-------------- MultiDimensional Rectangular Array ------------");
            int[ , ] values = new int[3, 4]
                {
                { 22, 45, 78, 65},
                { 45, 79, 45, 67},
                { 85, 32, 40, 95}
            };

            //foreach(int a in values)
            //{
            //    Console.WriteLine(a);
            //}
            // Accessing Multi dimensional array using for loop

            Console.WriteLine("----- displaying Rectangular Array -----");

            for(int i =0; i<values.GetLength(0); i++)
            {
                for(int j=0; j<values.GetLength(1); j++)
                {
                    Console.Write(values[i, j]+" ");
                }
                Console.WriteLine();
            }

            // MultiDimesional Jagged array

            int[][] numbers = new int[3][];
               numbers[0] =new[] { 34,67,89,78};
               numbers[1] =new[] { 55,90,12};
               numbers[2] =new[] { 34,67,78,88,90};

            // Accessing Multi dimensional array using for loop

            Console.WriteLine("\n----- displaying Jagged Array -----");

            for (int k = 0; k < numbers.GetLength(0); k++)
            {
                for (int l = 0; l < numbers[k].Length; l++)
                {
                    Console.Write(numbers[k][l] + " ");
                }
                Console.WriteLine();
            }

            // Taking array Length from user
            Console.WriteLine("\nEnter Array Length: ");
            int n = int.Parse(Console.ReadLine());

            Console.ReadLine();
        }
    }
}
