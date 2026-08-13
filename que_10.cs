using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_10
    {
        public static void Main(string[] args)
        {
            //Console.WriteLine("Name: Nimavat Disha");
            //Console.WriteLine("Enrollment No: 24SOECE11073");
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");
            string number;
            Console.WriteLine("Enter a number :");
            number = Console.ReadLine();

            if (number.Length>=5)
            {
                string result = number.Substring(0,number.Length-5) + "xxxxx";
                Console.WriteLine(result);

            }
            Console.ReadLine();

        }
    }
}
