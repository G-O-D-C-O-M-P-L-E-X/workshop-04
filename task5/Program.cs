﻿using System;

class Program
{
    static void Main(string[] args)
    {
       
        Console.Write("Enter a day: ");
        string dayInput = Console.ReadLine().Trim().ToLower();

        DayType dayType;

        if (dayInput == "friday" || dayInput == "saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }

        Console.WriteLine($"It is: {dayType}");

        Book book1 = new Book("C# Basics", "Shyam", 999);

        // Create second object using with-expression
        Book book2 = book1 with { title = "Advanced C#", price = 1499};

        // Print first object
        Console.WriteLine("\n--- Book 1 Details ---");
        Console.WriteLine($"Title: {book1.title}");
        Console.WriteLine($"Author: {book1.author}");
        Console.WriteLine($"Price: {book1.price}");

        // Deconstruct book2
        var (title, author, price) = book2;

        Console.WriteLine("\n--- Book 2 (Deconstructed) ---");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");
    }
}