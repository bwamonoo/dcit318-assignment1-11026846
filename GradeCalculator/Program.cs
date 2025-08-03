using System;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n--- GRADE CALCULATOR ---");
            double grade;
            while (true)
            {
                Console.Write("Enter numerical grade (0-100): ");
                if (double.TryParse(Console.ReadLine(), out grade) && grade >= 0 && grade <= 100)
                    break;
                Console.WriteLine("Invalid input! Please enter a number between 0 and 100.");
            }

            char letter;
            if (grade >= 90)
                letter = 'A';
            else if (grade >= 80)
                letter = 'B';
            else if (grade >= 70)
                letter = 'C';
            else if (grade >= 60)
                letter = 'D';
            else
                letter = 'F';

            Console.WriteLine($"Letter Grade: {letter}\n");
        }
    }
}