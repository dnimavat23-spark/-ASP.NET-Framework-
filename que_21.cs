using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_21
    {
        public static void Main(String[] args)
        {
        //    Console.WriteLine("Name: Nimavat Disha");
        //    Console.WriteLine("Enrollment No: 24SOECE11073");
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");

            int number, terms;
            int sum = 0;
            int current = 0;

            Console.WriteLine("Enter Input Terms: ");
            terms = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Number:");
            number = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < terms; i++)
            {
                current = current * 10 + number;
                Console.Write(current);
                sum += current;

                if (i < terms)
                    Console.Write(" + ");

            }
            Console.WriteLine("Sum is " + sum);
            Console.ReadLine();
        }  

    }
}
