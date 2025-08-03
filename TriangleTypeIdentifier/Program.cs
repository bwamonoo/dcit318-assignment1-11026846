using System;

namespace TriangleTypeIdentifier
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n--- TRIANGLE TYPE IDENTIFIER ---");
            double a, b, c;
            while (true)
            {
                Console.Write("Enter first side length: ");
                if (!double.TryParse(Console.ReadLine(), out a) || a <= 0)
                {
                    Console.WriteLine("Invalid input! Must be positive number.");
                    continue;
                }

                Console.Write("Enter second side length: ");
                if (!double.TryParse(Console.ReadLine(), out b) || b <= 0)
                {
                    Console.WriteLine("Invalid input! Must be positive number.");
                    continue;
                }

                Console.Write("Enter third side length: ");
                if (!double.TryParse(Console.ReadLine(), out c) || c <= 0)
                {
                    Console.WriteLine("Invalid input! Must be positive number.");
                    continue;
                }

                if (a + b > c && a + c > b && b + c > a)
                    break;
                Console.WriteLine("Invalid triangle! Sum of any two sides must be greater than the third.");
            }

            if (a == b && b == c)
                Console.WriteLine("Triangle Type: Equilateral\n");
            else if (a == b || a == c || b == c)
                Console.WriteLine("Triangle Type: Isosceles\n");
            else
                Console.WriteLine("Triangle Type: Scalene\n");
        }
    }
}