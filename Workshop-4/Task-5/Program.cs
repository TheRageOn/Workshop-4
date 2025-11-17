using System;

namespace WorkshopTask5
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- Part 1: DayType Enum ---
            Console.Write("Enter a day (e.g., Sunday): ");
            string inputDay = Console.ReadLine()?.Trim() ?? "";

            DayType dayType;

            if (string.Equals(inputDay, "Friday", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(inputDay, "Saturday", StringComparison.OrdinalIgnoreCase))
            {
                dayType = DayType.Weekend;
            }
            else
            {
                dayType = DayType.Weekday;
            }

            Console.WriteLine("It is: " + dayType);

            // --- Part 2: Book Record ---
            Book book1 = new Book("C# Basics", "Ram Karki", 500.0);

            // Create another object using 'with' expression
            Book book2 = book1 with { Title = "Advanced C#", Price = 750.0 };

            // Print first book
            Console.WriteLine("\nFirst Book Details:");
            Console.WriteLine($"Title: {book1.Title}, Author: {book1.Author}, Price: {book1.Price}");

            // Deconstruct second book into variables
            (string title, string author, double price) = book2;

            Console.WriteLine("\nSecond Book Details (Deconstructed):");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Price: {price}");

            Console.ReadLine();
        }
    }
}
