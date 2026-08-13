using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_15
    {
        public static void Main(string[] args)
        {
            //Console.WriteLine("Name: Nimavat Disha");
            //Console.WriteLine("Enrollment No: 24SOECE11073");
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");

            int number,result = 0,remainder,original;
            Console.WriteLine("Enter number: ");
            number = Convert.ToInt32(Console.ReadLine());

            original = number;
            while (number > 0)
            {
                remainder = number % 10;
                result = result + (remainder * remainder * remainder);
                number = number / 10;

            }
            if(original == result)
            {
                Console.WriteLine("Armstrong number");
            }
            else
            {
                Console.WriteLine("Not Armstrong number");
            }
            Console.ReadLine();
        }
    }
}
