using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class que_5
    {
        public static void Que_5()
        {
            int number, i, result;
            Console.WriteLine("Enter a number :");
            number = Convert.ToInt32(Console.ReadLine());

            i = 1;
            while (i<=10)
            {
                result = number * i;
                Console.WriteLine(number+ "x" +i+ "="+ result);
                i++;

                ;
            }

        }
    }
}
