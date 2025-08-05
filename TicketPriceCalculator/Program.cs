using System;

class Program
{
    static void Main()
    {
        int age;
        const decimal regularPrice = 10.0m;
        const decimal discountedPrice = 7.0m;

        Console.WriteLine("=== Movie Theater Ticket Price Calculator ===");
        Console.WriteLine();

        while (true)
        {
            Console.Write("Enter your age: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out age) && age >= 0 && age <= 120)
                break;

            Console.WriteLine("Invalid input, please enter a valid age between 0 and 120.");
        }

        decimal ticketPrice;

        if (age >= 65 || age <= 12)
        {
            ticketPrice = discountedPrice;
            Console.WriteLine($"You qualify for the discounted price!");
        }
        else
        {
            ticketPrice = regularPrice;
        }

        Console.WriteLine($"Your ticket price is: GHC{ticketPrice:F2}");
        Console.WriteLine();
        Console.WriteLine("Thank you for choosing our theater!");
    }
} 