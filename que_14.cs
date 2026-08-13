using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_14
    {
        public static void Main(string[] args)
        {
            //Console.WriteLine("Name: Nimavat Disha");
            //Console.WriteLine("Enrollment No: 24SOECE11073");
            Console.WriteLine("Name: Upal Hirpara ");
            Console.WriteLine("Enrollment No : 24SOECE11061");

            string number;
            Console.WriteLine("Enter number");
            number = Console.ReadLine();

            foreach (char ch in number)
            {
                switch (ch)
                {
                    case '0':
                        Console.Write("Zero");
                        break;
                    case '1':
                        Console.Write("One");
                        break;
                    case '2':
                        Console.Write("Two");
                        break;
                    case '3':
                        Console.Write("Three");
                        break;
                    case '4':
                        Console.Write("Four");
                        break;
                    case '5':
                        Console.Write("Five");
                        break;
                    case '6':
                        Console.Write("Six");
                        break;
                    case '7':
                        Console.Write("Seven");
                        break;
                    case '8':
                        Console.Write("Eight");
                        break;
                    case '9':
                        Console.Write("Nine");
                        break;

                }
            }
        }
    }
}