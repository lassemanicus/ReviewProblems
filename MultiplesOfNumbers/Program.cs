using System;

namespace MultiplesOfNumbers
{
    class Program
    {
        static void Main(string[] args)
        {
            decimal dividend=0;
            decimal divisor=0;
            
            Console.Write("Enter dividend: ");
            var dividendInput = Console.ReadLine();

            Console.Write("Enter divisor: ");
            var divisorInput = Console.ReadLine();

            if (!decimal.TryParse(dividendInput, out dividend) ||
                !decimal.TryParse(divisorInput, out divisor))
            {
                Console.WriteLine("One of the inputs is not a valid number.");
                return;
            }

            if (divisor == 0)
            {
                Console.WriteLine("Divisor must not be zero.");
                return;
            }
            
            var remainder = dividend % divisor;

            if (remainder == 0)
            {
                Console.WriteLine("Multiples");
            }
            else
            {
                Console.WriteLine("Not multiples");
            }
        }
    }
}