using System;

namespace DigitSumForeach
{
    class Program
    {
        static void Main(string[] args)
        {
            var sum = 0;
            
            Console.Write("Enter an integer: ");
            var input = Console.ReadLine() ?? "";
            
            foreach (var c in input)
            {
                if (char.IsDigit(c))
                {
                    var digit = c - '0';
                    sum += digit;
                }
            }

            Console.WriteLine($"Sum of digits: {sum}");
        }
    }
}