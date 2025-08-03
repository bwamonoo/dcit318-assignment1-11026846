using System;

namespace TicketPriceCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n--- TICKET PRICE CALCULATOR ---");
            int age;
            while (true)
            {
                Console.Write("Enter your age: ");
                if (int.TryParse(Console.ReadLine(), out age) && age > 0)
                    break;
                Console.WriteLine("Invalid input! Please enter a positive integer.");
            }

            decimal price = (age <= 12 || age >= 65) ? 7.00m : 10.00m;
            Console.WriteLine($"Ticket Price: GHC{price:N2}\n");
        }
    }
}