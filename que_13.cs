using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_13
    {
        public static void Main(string[] args)
        {
            //Console.WriteLine("Name: Nimavat Disha");
            //Console.WriteLine("Enrollment No: 24SOECE11073");
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");

            int n1 = 0, n2 = 1,n3;
            Console.Write(n1 + " " + n2 + "");

            for (int i=2; i<=10;i++)
            {
                n3 = n1 + n2;
                Console.Write(n3 +  " ");

                n1 = n2;
                n2 = n3;
            }
            Console.ReadLine();
            
        }
    }
}
