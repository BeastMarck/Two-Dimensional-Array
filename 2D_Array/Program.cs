using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[,] elements = new string[3, 3]
            {
                {"Iron    ", "Copper  ", "Aluminum"},
                {"Hydrogen  " , "Oxygen    ", "Nitrogen  "},
                {"Boron    " ,"Silicon  ", "Germanium"}
            };

            Console.WriteLine("Examples of the Types of Elements");
            Console.WriteLine("|Metals  |Non-Metals|Metalloids");
            Console.WriteLine("|_____________________________");
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    Console.Write("|"+elements[c, r]);
                    
                }
                Console.WriteLine("");
            }
            Console.ReadKey();
        }
    }
}
