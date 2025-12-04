using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace A_program_for_calculating_the_arithmetic_mean_of_two_numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Hello, this A_program_for_calculating_the_arithmetic_mean_of_two_numbers :)))");
            
            Console.WriteLine("enter your first number:");

            string str = Console.ReadLine();

            int a = Convert.ToInt32(str);

            Console.WriteLine("enter your second number:");

            string str_2 = Console.ReadLine();

            int b = Convert.ToInt32(str_2);

            int c = 2;

            int result = ((a +  b) / c);

            Console.WriteLine("the_arithmetic_mean_of_your_two_numbers are: " + result);


            Console.WriteLine("Press Enter to close this window ;)))");
        }
    }
}
