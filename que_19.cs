using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_19
    {
        public static void Main(string[] args)
        {
            //Console.WriteLine("Name: Nimavat Disha");
            //Console.WriteLine("Enrollment No: 24SOECE11073");
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");

            int rows = 4; // Controls the height of the pyramid

            for (int i = 1; i <= rows; i++)
            {
                // 1. Loop to print spaces for alignment
                for (int space = 1; space <= rows - i; space++)
                {
                    Console.Write(" ");
                }

                // 2. Loop to print asterisks and internal spaces
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("* ");
                }

                Console.WriteLine(); // Moves to the next row
            }

            Console.ReadLine();
        }
    }
}
