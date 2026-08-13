using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_22
    {
        public static void Main(String[] args)
        {
            //Console.WriteLine("Name: Nimavat Disha");
            //Console.WriteLine("Enrollment No: 24SOECE11073");
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");

            int rows = 5;
            for (int i = 1; i<= rows; i++)
            {
                for (int j = i; j <= rows; j++)
                {
                    Console.Write(" ");
                }
                for (int k = 1; k<= (2 * i) -1; k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            //Second half

            for (int i =rows -1; i >= 1; i--)
            {
                for (int j = 1; j <= rows-i; j++)   
                {
                    Console.Write(" ");
                }
                for (int k = 1; k <= (2 * i) - 1; k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}
