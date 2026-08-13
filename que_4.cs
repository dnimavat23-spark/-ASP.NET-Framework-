using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_4
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");
            int number,i,fact = 1; // variable declaration
            Console.WriteLine("Enter number for Factorial:"); // user input
            number = Convert.ToInt32(Console.ReadLine()); // convert string to integer

            for (i=1;i<=number;i++) // loop for factorial calculation
            {
                fact=fact *i; // factorial calculation
            }
            Console.WriteLine("Factorial of" + number + " =" + fact); // output the result

        }

    }
}

