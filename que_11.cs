using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_11
    {
        public static void Main(string[] args)
        {
            //Console.WriteLine("Name: Nimavat Disha");
            //Console.WriteLine("Enrollment No: 24SOECE11073");
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");


            string name;
            char gender;

            Console.WriteLine("Enter a name :");
            name = Console.ReadLine();

            Console.WriteLine("Enter Gender M/F");
            gender = Convert.ToChar(Console.ReadLine());

            if(gender =='M' || gender =='m')
            {
                Console.WriteLine("MR." + name);
            }
            else if (gender == 'F' || gender == 'f')
            {
                Console.WriteLine("MS." + name);
            }
            else
            {
                Console.WriteLine("Invalid Gender");
            }
        Console.ReadLine();
        }
    }
}
