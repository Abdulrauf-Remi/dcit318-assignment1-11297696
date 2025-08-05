using System;

class Program
{
    static void Main()
    {
        double side1, side2, side3;

        Console.WriteLine("=== Triangle Type Identifier ===");
        Console.WriteLine();

        // Get first side
        while (true)
        {
            Console.Write("Enter the length of the first side: ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out side1) && side1 > 0)
                break;

            Console.WriteLine("Invalid input, please enter a positive number.");
        }

        // Get second side
        while (true)
        {
            Console.Write("Enter the length of the second side: ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out side2) && side2 > 0)
                break;

            Console.WriteLine("Invalid input, please enter a positive number.");
        }

        // Get third side
        while (true)
        {
            Console.Write("Enter the length of the third side: ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out side3) && side3 > 0)
                break;

            Console.WriteLine("Invalid input, please enter a positive number.");
        }

        // Check if it's a valid triangle (sum of any two sides must be greater than the third side)
        if (side1 + side2 <= side3 || side1 + side3 <= side2 || side2 + side3 <= side1)
        {
            Console.WriteLine("Error: These side lengths cannot form a valid triangle.");
            Console.WriteLine("The sum of any two sides must be greater than the third side.");
            return;
        }

        // Determine triangle type
        string triangleType;

        if (side1 == side2 && side2 == side3)
        {
            triangleType = "Equilateral";
        }
        else if (side1 == side2 || side1 == side3 || side2 == side3)
        {
            triangleType = "Isosceles";
        }
        else
        {
            triangleType = "Scalene";
        }

        Console.WriteLine();
        Console.WriteLine($"Side lengths: {side1}, {side2}, {side3}");
        Console.WriteLine($"Triangle type: {triangleType}");
        Console.WriteLine();
        Console.WriteLine("Triangle types:");
        Console.WriteLine("- Equilateral: All three sides are equal");
        Console.WriteLine("- Isosceles: Two sides are equal");
        Console.WriteLine("- Scalene: No sides are equal");
    }
} 