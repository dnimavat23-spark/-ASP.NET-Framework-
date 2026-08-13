using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_3
    {
        public static void Main(string[] args)
        {
            int number;
            //Console.WriteLine("Name : Nimavat Disha");
            //Console.WriteLine("Enrollment Number : 24SOECE11073");

            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");

            Console.WriteLine("Enter a number :");

            number = Convert.ToInt32(Console.ReadLine());

            if (number % 2 == 0)
            {
                Console.WriteLine("Number is Even");
            }
            else
            {
                Console.WriteLine("Number is Odd");
            }
        }
    }
}
