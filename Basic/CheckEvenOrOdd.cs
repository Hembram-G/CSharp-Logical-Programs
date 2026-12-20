using System;
using System.Collections.Generic;
using System.Text;

namespace Basic
{
    internal class CheckEvenOrOdd
    {
        static void Main()
        {
            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            if (num % 2 == 0)
            {
                Console.WriteLine(num + " is an Even number");
            }
            else
            {
                Console.WriteLine(num + " is an Odd number");
            }
        }
    }
}
