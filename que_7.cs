using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_7
    {
        static void Main(string[] args)
        {

            //Console.WriteLine("Name: Nimavat Disha");
            //Console.WriteLine("Enrollment Number: 24SOECE11073");
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");
            int num1, res, i;

            Console.WriteLine("Enter a number");
            num1 = Convert.ToInt32(Console.ReadLine());


            i = 1; //Initialization



            //Check whether condition matches or not
            while (i <= 10)
            {
                res = num1 * i;
                Console.WriteLine("{0} x {1} = {2}", num1, i, res);


                i++; //Increment by one
            }
            Console.ReadLine();
        }
    }
}
