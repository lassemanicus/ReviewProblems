using System;

namespace DigitSumModulo
{
    class Program
    {
        static void Main(string[] args)
        {
            int number;
            
            Console.Write("Enter an integer: ");
            var input = Console.ReadLine();

            if (!int.TryParse(input, out number))
            {
                Console.WriteLine("Not a valid integer.");
                return;
            }
            
            number = Math.Abs(number);

            var sum = 0;

            while (number > 0)
            {
                var lastDigit = number % 10;
                sum += lastDigit;
                number /= 10;
            }

            Console.WriteLine($"Sum: {sum}");
        }
    }
}