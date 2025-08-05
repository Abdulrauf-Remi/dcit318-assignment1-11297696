using System;

class Program
{
    static void Main()
    {
        int grade;

        while (true)
        {
            Console.Write("Enter your grade (0 - 100): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out grade) && grade >= 0 && grade <= 100)
                break;

            Console.WriteLine("Invalid input, please enter a number between 0 and 100.");
        }

        if (grade >= 90)
            Console.WriteLine("You got an A.");
        else if (grade >= 80)
            Console.WriteLine("You got a B.");
        else if (grade >= 70)
            Console.WriteLine("You got a C.");
        else if (grade >= 60)
            Console.WriteLine("You got a D.");
        else
            Console.WriteLine("You got an F.");
    }
}
