using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_6
    {
        public static void Main(string[] args)
        {

            //Console.WriteLine("Name: Nimavat Disha");
            // Console.WriteLine("Enrollment Number: 24SOECE11073"); 

            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");
            int a, b, c, result;
            Console.WriteLine("Enter number 1: ");

            // missing statement1
            string str =Console.ReadLine();
            a = Convert.ToInt32(str);

            Console.WriteLine("Enter number 2: ");
            string str2 = Console.ReadLine();
            b = Convert.ToInt32(str2);

            Console.WriteLine("Enter number 3: ");
            string str3 = Console.ReadLine();
            c = Convert.ToInt32(str3);


            result = a + b + c;

            Console.WriteLine("Addition of " + a + b + c + " = " + result);
        }

        public static int Summation(int x,int y,int z)
        {
            int res; 
            res = x + y + z;
            return res;
        }
    }
}


